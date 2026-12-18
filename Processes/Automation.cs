#region using directives 
using OneStream.Data.DataFrame;
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
using System;
using System.Data;
using System.IO;

// Reference HelperMethods
using Helper = Workspace.__WsNamespacePrefix.__WsAssemblyName.HelperMethods;
// Reference LogMesaages
using LogMsg = Workspace.__WsNamespacePrefix.__WsAssemblyName.LogMessages; 
// Reference SolutionSettings
using Settings = Workspace.__WsNamespacePrefix.__WsAssemblyName.SolutionSettings; 
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
	public class Automation
	{
        #region Properties/Fields
        private readonly SessionInfo si;
        private readonly ExtenderArgs args;
        #endregion

        #region Constructors
        public Automation(SessionInfo si, ExtenderArgs args = null)
        {
            this.si = si;
            this.args = args;
        }
        #endregion

        #region upload file to fabric
        public void UploadFileToFabric()
        {
            // process to upload a file from OneStream to Fabric OneLake
            // POC upload file from file share
            // filename will be passed in
            // for the POC the file will be in the groups administrators folder

            Guid workspaceId = args.DataMgmtArgs.CurrentStep.Step.WorkspaceID;

            // get debug/global settings
            var settings = IntegrationConfig.GetDebugAndGlobalSettings(si, workspaceId);

            // initialize logger, whether to debug will be set in configuration setting grid
            var logger = new SimpleLogger(si,
                HelperMethods.GetValueFromDictionaryOrBool(settings, ConfigConstants.DebugFileUpload),
                "Fabric File Upload", true);

            try
            {
                // get parameter from solution settings
                string configDataParam = Helper.GetParameterName(Settings.ParamConfigData);
                string activeInstanceParam = Helper.GetParameterName(Settings.ParamActiveInstance);
                string configInstances = Helper.GetParameterName(Settings.ParamInstances);

                logger.RuleName = GetType().Name; // update rule name	

                logger.AppendToLoggerWithDM(LogMsg.ProcessStarted, args, 0m);

                // validate parameters
                logger.AppendToLogger(LogMsg.ValidateParams);

                // get instance name
                string instanceName = args.NameValuePairs.XFGetValue("Instance", string.Empty);

                int instanceNumber;

                // if instance name is passed in then get instance number from name
                if (!string.IsNullOrWhiteSpace(instanceName))
                {
                    // get instance value
                    instanceNumber = IntegrationConfig.GetInstanceNumberFromName(si, workspaceId, instanceName);

                }
                else
                {
                    // get active instance
                    instanceNumber = int.Parse(Helper.GetParameter(si, workspaceId, activeInstanceParam));
                    instanceName = IntegrationConfig.GetInstanceNameFromNumber(si, workspaceId, instanceNumber);
                }

                logger.AppendToLogger(string.Format(LogMsg.Instance, instanceName));

                // check process type
                string process = args.NameValuePairs.XFGetValue("Type", string.Empty);

                // parameter not passed in, throw error
                if (string.IsNullOrEmpty(process)) throw new ArgumentException(string.Format(LogMsg.ParameterMissing, "Type"));

                // settings type
                ProcessType processType = Helper.ParseEnum<ProcessType>(process);

                // filename
                string filename = args.NameValuePairs.XFGetValue("Filename", string.Empty);

                // if process type is dataexport then call method to run the export process
                if (processType == ProcessType.DataExport)
                    filename = DataExportToParquet(logger);

                // parameter not passed in, throw error
                if (string.IsNullOrEmpty(filename)) throw new ArgumentException(string.Format(LogMsg.ParameterMissing, "Filename"));

                string fullFilePath = Path.Combine(Helper.GetGroupsAdminFolder(si),filename);

                if (!System.IO.File.Exists(fullFilePath)) throw new FileNotFoundException(string.Format(LogMsg.FileNotFound, filename));

                logger.AppendToLogger(string.Format(LogMsg.FileToUpload, filename));

                logger.AppendToLogger(LogMsg.GetApiConfig);

                // get config info
                var configInfo = IntegrationConfig.GetConfigurationByInstance(si, workspaceId, instanceNumber);

                // validate required keys exist in configuration
                Helper.ValidateKeysExist(ConfigConstants.ApiRequiredKeys, configInfo);

                logger.AppendToLogger(string.Format(LogMsg.GetSecret, "OAuth2", configInfo[ConfigConstants.OAuthClientSecret]));

                // retrieve client secret from key vault
                string apiSecret = HelperMethods.GetSecret(si, configInfo[ConfigConstants.OAuthClientSecret]);

                logger.AppendToLogger(LogMsg.SecretRetrieved);

                // intialize REST client
                var rc = new RestClient(SolutionSettings.ApiMaxRetries, SolutionSettings.ApiWaitTime, SolutionSettings.ApiTimeout, logger);

                // get and store OAuth access token
                rc.GetAccessToken(configInfo[ConfigConstants.OAuthTokenUrl], 
                    configInfo[ConfigConstants.OAuthClientId], apiSecret,
                    configInfo[ConfigConstants.OAuthGrantType], configInfo[ConfigConstants.OAuthScope]);

                logger.AppendToLogger(string.Format(LogMsg.UploadingFile, filename));

                var fabricUrl = configInfo[ConfigConstants.DataUrl] + filename;

                logger.AppendToLogger($"Fabric URL: {fabricUrl}");

                // upload file
                rc.UploadFileStream(fullFilePath, fabricUrl);

                // delete data export file depending on type
                if (processType == ProcessType.DataExport)
                    System.IO.File.Delete(fullFilePath);

                logger.AppendToLogger(LogMsg.ProcessComplete);

            }
            catch (Exception ex)
            {
                logger.LogType = (int)SimpleLogger.LogLevels.Fatal; // Set logger as fatal

                // add exception to log
                logger.AppendToLogger($"{ex.Message}{Environment.NewLine}{logger.ProcessName} process failed");

                throw;
            }
            finally
            {
                logger.WriteToLog(); // Write to log if debug or fatal
            }

        }
        #endregion

        #region execute data export and produce parquet file
        public string DataExportToParquet(SimpleLogger logger)
        {
            // Execute FDX, convert to dataframe and write out parquet to file share
            // POC will be fixed values for FDX
            
            // filename with timestamp
            string filename = Settings.ExportFilePrefix + DateTime.UtcNow.ToString(Settings.ExportFileTimestamp) + Settings.ExportFileType;

            // full path of file in groups admin folder
            string fullFilePath = Path.Combine(Helper.GetGroupsAdminFolder(si), filename);

            // get scenario type // POC single scenario
            ScenarioType scenType = Helper.GetScenarioType(si, Settings.FdxScenarioFilter.Replace("S#",string.Empty));

            // log out FDX information
            logger.AppendToLoggerWithDM(String.Format(LogMsg.LogFdxDetails, Settings.FdxCubeName, 
                Settings.FdxEntityFilter, Settings.FdxConsName, Settings.FdxScenarioFilter, 
                Settings.FdxTimeFilter, Settings.FdxViewName, Settings.FdxFilter),args,0.1m);

            // execute FDX Data Unit
            DataTable dt = BRApi.Import.Data.FdxExecuteDataUnit(si, Settings.FdxCubeName, Settings.FdxEntityFilter, Settings.FdxConsName,
            scenType.Id, Settings.FdxScenarioFilter, Settings.FdxTimeFilter, Settings.FdxViewName, Settings.FdxRemoveNoData,
            Settings.FdxFilter, Settings.FdxParallelCount, false);

            // check if data returned
            if (dt == null || dt.Rows.Count == 0)
            {
                throw new Exception(LogMsg.LogFdxNoData); // no results throw error
            }

            logger.AppendToLogger(string.Format(LogMsg.LogFdxDataRows, dt.Rows.Count)); // log number of rows

            // convert DataTable to DataFrame
            DataFrame dFrame = new(dt, false);

            // remove datatable
            dt.Clear();
            dt = null;

            // write out to DataFrame to parquet file
            logger.AppendToLoggerWithDM(LogMsg.CreateExportFile,args,0.5m);

            // get parquet stream from DataFrame
            using var parquetStream = dFrame.GetParquetStreamAsync().GetAwaiter().GetResult();

            // write stream to file
            using var fileStream = System.IO.File.Create(fullFilePath);
            parquetStream.CopyTo(fileStream);

            return filename;
        }

        #endregion

    }
}
