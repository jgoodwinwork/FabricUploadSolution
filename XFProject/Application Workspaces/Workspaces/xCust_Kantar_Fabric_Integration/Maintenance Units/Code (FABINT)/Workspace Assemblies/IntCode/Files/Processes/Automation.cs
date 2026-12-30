#region using directives
using OneStream.Data.DataFrame;
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
// reference LogMessages
using LogMsg = Workspace.__WsNamespacePrefix.__WsAssemblyName.LogMessages;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class Automation
    {
        // Manage different processes

        #region Properties/Fields
        private readonly SessionInfo si;
        private readonly ExtenderArgs args;
        private readonly Guid workspaceId;
        #endregion

        #region Constructors
        // dashboard - workspace supplied by the calling service
        public Automation(SessionInfo si, Guid workspaceId)
        {
            this.si = si;
            this.workspaceId = workspaceId;
        }

        // data management step - workspace taken from the step
        public Automation(SessionInfo si, ExtenderArgs args)
        {
            this.si = si;
            this.args = args;
            this.workspaceId = args.DataMgmtArgs.CurrentStep.Step.WorkspaceID;
        }
        #endregion

        #region File Upload Process
        public void FileUpload()
        {
            // upload a file from the groups administrators folder to Fabric OneLake
            // filename will be passed in

            // initialize logger (debug set from configuration) - true = include timestamp
            var logger = new SimpleLogger(si, false, SolutionSettings.ProcessLogFileUpload, true);

            try
            {
                logger.RuleName = GetType().Name; // Update rule name

                // get connection settings and set debug
                Dictionary<string, string> config = GetApiConfig(logger, ConfigConstants.DebugFileUpload);

                logger.AppendToLoggerWithDM(LogMsg.ProcessStarted, args, 0m);

                // validate parameters
                logger.AppendToLogger(LogMsg.ValidateParams);

                string filename = args.NameValuePairs.XFGetValue("Filename", string.Empty);
                if (string.IsNullOrWhiteSpace(filename)) throw new ArgumentException(string.Format(LogMsg.ParameterMissing, "Filename"));

                // full path of file in groups admin folder
                string fullFilePath = Path.Combine(HelperMethods.GetGroupsAdminFolder(si), filename);

                if (!System.IO.File.Exists(fullFilePath)) throw new FileNotFoundException(string.Format(LogMsg.FileNotFound, filename));

                logger.AppendToLogger(string.Format(LogMsg.FileToUpload, filename));

                // get access token and check folder
                RestClient client = ConnectToFabric(logger, config);

                // upload file
                using (var fileStream = System.IO.File.OpenRead(fullFilePath))
                {
                    UploadToFabric(logger, config, client, fileStream, filename);
                }

                logger.AppendToLogger(LogMsg.ProcessComplete);

            }
            catch (Exception ex)
            {
                LogFailure(logger, ex); // set logger as fatal and add exception

                throw new XFException(si, ex);
            }
            finally
            {
                logger.WriteToLog(); // Write to log if debug or fatal
            }

        }
        #endregion

        #region Data Export Process
        public void DataExport()
        {
            // execute FDX, convert to parquet and upload to Fabric OneLake
            // scenario and time will be passed in, other FDX settings are from configuration
            // parquet is written to a file before the upload unless Memory=True is passed in

            // initialize logger (debug set from configuration) - true = include timestamp
            var logger = new SimpleLogger(si, false, SolutionSettings.ProcessLogDataExport, true);

            try
            {
                logger.RuleName = GetType().Name; // Update rule name

                // get connection settings and set debug
                Dictionary<string, string> config = GetApiConfig(logger, ConfigConstants.DebugDataExport);

                logger.AppendToLoggerWithDM(LogMsg.ProcessStarted, args, 0m);

                // validate parameters
                logger.AppendToLogger(LogMsg.ValidateParams);

                // scenario and time without the dimension prefix, used for the file name
                string scenario = GetMemberParameter("Scenario", "S#");
                string time = GetMemberParameter("Time", "T#");

                // keep in memory or use a file (default)
                bool.TryParse(args.NameValuePairs.XFGetValue("Memory", string.Empty), out bool useMemory);
                logger.AppendToLogger(string.Format(LogMsg.ExportRoute, useMemory ? "memory" : "file"));

                // get FDX settings
                logger.AppendToLogger(LogMsg.GetFdxConfig);

                Dictionary<string, string> fdxConfig = IntegrationConfig.GetConfigurationByInstance(si,
                    workspaceId, (int)ProcessType.DataExport, ConfigConstants.FdxRequiredKeys);

                // get access token and check folder before running FDX
                RestClient client = ConnectToFabric(logger, config);

                // name of file to create in OneLake
                string filename = GetExportFileName(scenario, time);

                // execute FDX and get results as parquet
                using MemoryStream parquetStream = GetParquetStream(logger, fdxConfig, scenario);

                if (useMemory)
                {
                    // upload from memory
                    UploadToFabric(logger, config, client, parquetStream, filename);
                }
                else
                {
                    // full path of file in groups admin folder
                    string fullFilePath = Path.Combine(HelperMethods.GetGroupsAdminFolder(si), filename);

                    try
                    {
                        logger.AppendToLogger(string.Format(LogMsg.CreateExportFile, filename));

                        // write stream to file
                        using (var fileStream = System.IO.File.Create(fullFilePath))
                        {
                            parquetStream.Position = 0;
                            parquetStream.CopyTo(fileStream);
                        }

                        // release memory before upload
                        parquetStream.Dispose();

                        // upload file
                        using (var fileStream = System.IO.File.OpenRead(fullFilePath))
                        {
                            UploadToFabric(logger, config, client, fileStream, filename);
                        }
                    }
                    finally
                    {
                        // always delete file, including when the upload fails
                        System.IO.File.Delete(fullFilePath);
                    }
                }

                logger.AppendToLogger(LogMsg.ProcessComplete);

            }
            catch (Exception ex)
            {
                LogFailure(logger, ex); // set logger as fatal and add exception

                throw new XFException(si, ex);
            }
            finally
            {
                logger.WriteToLog(); // Write to log if debug or fatal
            }

        }
        #endregion

        #region List OneLake Files
        public DataTable ListOneLakeFiles()
        {
            // list files in the OneLake upload folder, listing only - files are not opened

            // initialize logger (debug set from configuration) - true = include timestamp
            var logger = new SimpleLogger(si, false, SolutionSettings.ProcessLogListFiles, true);

            try
            {
                logger.RuleName = GetType().Name; // Update rule name

                logger.AppendToLogger(LogMsg.ProcessStarted);

                // get connection settings and set debug
                Dictionary<string, string> config = GetApiConfig(logger, ConfigConstants.DebugFileUpload);

                // get access token and check folder
                RestClient client = ConnectToFabric(logger, config);

                logger.AppendToLogger(string.Format(LogMsg.ListingFolder, config[ConfigConstants.DataUrl]));

                // build table for the dashboard grid
                DataTable dt = GetFilesTable(client.ListFolder(config[ConfigConstants.DataUrl]));

                logger.AppendToLogger(string.Format(LogMsg.FilesFound, dt.Rows.Count));

                logger.AppendToLogger(LogMsg.ProcessComplete);

                return dt;
            }
            catch (Exception ex)
            {
                LogFailure(logger, ex); // set logger as fatal and add exception

                throw new XFException(si, ex);
            }
            finally
            {
                logger.WriteToLog(); // Write to log if debug or fatal
            }

        }
        #endregion

        #region get table of files from OneLake JSON
        private static DataTable GetFilesTable(List<string> pages)
        {
            var dt = new DataTable("OneLakeFiles");
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Size (KB)", typeof(decimal));
            dt.Columns.Add("Last Modified (UTC)", typeof(DateTime));

            foreach (string page in pages)
            {
                using var doc = JsonDocument.Parse(page);

                foreach (JsonElement path in doc.RootElement.GetProperty("paths").EnumerateArray())
                {
                    // skip folders, only returned for a folder
                    if (path.TryGetProperty("isDirectory", out var isDirectory) && bool.Parse(isDirectory.ToString())) continue;

                    // name includes the folder
                    string name = Path.GetFileName(path.GetProperty("name").GetString());

                    long size = long.Parse(path.GetProperty("contentLength").ToString(), CultureInfo.InvariantCulture);
                    DateTimeOffset modified = DateTimeOffset.Parse(path.GetProperty("lastModified").GetString(), CultureInfo.InvariantCulture);

                    // size in kilobytes, 1 decimal place
                    dt.Rows.Add(name, Math.Round(size / 1024m, 1), modified.ToUniversalTime().DateTime);
                }
            }

            return dt;
        }
        #endregion

        #region get connection settings and set debug
        private Dictionary<string, string> GetApiConfig(SimpleLogger logger, string debugKey)
        {
            logger.AppendToLogger(LogMsg.GetApiConfig);

            // connection and debug settings are held in the file upload instance
            Dictionary<string, string> config = IntegrationConfig.GetConfigurationByInstance(si,
                workspaceId, (int)ProcessType.FileUpload, ConfigConstants.ApiRequiredKeys);

            // set debug from configuration
            logger.SetDebug(HelperMethods.GetBoolOrDefault(config, debugKey));

            return config;
        }
        #endregion

        #region get member parameter without dimension prefix
        private string GetMemberParameter(string name, string prefix)
        {
            // prefix is optional when passed in
            string value = args.NameValuePairs.XFGetValue(name, string.Empty)
                .Replace(prefix, string.Empty, StringComparison.OrdinalIgnoreCase).Trim();

            // empty or only the prefix
            if (string.IsNullOrEmpty(value)) throw new ArgumentException(string.Format(LogMsg.ParameterMissing, name));

            return value;
        }
        #endregion

        #region get name of data export file
        private static string GetExportFileName(string scenario, string time)
        {
            // same run time for both dates
            DateTime runTime = DateTime.UtcNow;

            string filename = string.Format(SolutionSettings.ExportFileName, runTime.ToString(SolutionSettings.ExportFileDate),
                scenario, time, runTime.ToString(SolutionSettings.ExportFileTimestamp));

            // replace characters which are not safe in a file name or url
            return Regex.Replace(filename, "[^A-Za-z0-9._-]", "_");
        }
        #endregion

        #region execute FDX and return parquet stream
        private MemoryStream GetParquetStream(SimpleLogger logger, Dictionary<string, string> fdxConfig, string scenario)
        {
            // FDX settings from configuration
            string cube = fdxConfig[ConfigConstants.FdxCube];
            string entityFilter = fdxConfig[ConfigConstants.FdxEntityFilter];
            string consMember = fdxConfig[ConfigConstants.FdxConsMember];
            string viewMember = fdxConfig[ConfigConstants.FdxViewMember];
            string dataFilter = fdxConfig[ConfigConstants.FdxDataFilter];

            // scenario is a single member
            string scenarioFilter = $"S#{scenario}";

            // time filter is used as passed in, prefix added if it was not included
            string timeFilter = args.NameValuePairs.XFGetValue("Time", string.Empty).Trim();
            if (!timeFilter.StartsWith("T#", StringComparison.OrdinalIgnoreCase)) timeFilter = $"T#{timeFilter}";

            // get scenario type
            ScenarioType scenType = HelperMethods.GetScenarioType(si, scenario);

            // log out FDX information
            logger.AppendToLoggerWithDM(string.Format(LogMsg.LogFdxDetails, cube, entityFilter, consMember,
                scenarioFilter, timeFilter, viewMember, dataFilter), args, 10m);

            // execute FDX Data Unit
            DataTable dt = BRApi.Import.Data.FdxExecuteDataUnit(si, cube, entityFilter, consMember,
                scenType.Id, scenarioFilter, timeFilter, viewMember, SolutionSettings.FdxRemoveNoData,
                dataFilter, SolutionSettings.FdxParallelCount, false);

            // check if data returned
            if (dt == null || dt.Rows.Count == 0) throw new Exception(LogMsg.LogFdxNoData);

            logger.AppendToLogger(string.Format(LogMsg.LogFdxDataRows, dt.Rows.Count)); // log number of rows

            // convert DataTable to DataFrame
            DataFrame dFrame = new(dt, false);

            // remove datatable
            dt.Clear();
            dt = null;

            logger.AppendToLoggerWithDM(LogMsg.ConvertToParquet, args, 50m);

            // get parquet stream from DataFrame
            return dFrame.GetParquetStreamAsync().GetAwaiter().GetResult();
        }
        #endregion

        #region get access token and check folder
        private RestClient ConnectToFabric(SimpleLogger logger, Dictionary<string, string> config)
        {
            logger.AppendToLogger(string.Format(LogMsg.GetSecret, "OAuth2", config[ConfigConstants.OAuthClientSecret]));

            // retrieve client secret from key vault
            string apiSecret = HelperMethods.GetSecret(si, config[ConfigConstants.OAuthClientSecret]);

            logger.AppendToLogger(LogMsg.SecretRetrieved);

            // initialize REST client
            var client = new RestClient(SolutionSettings.ApiMaxRetries, SolutionSettings.ApiWaitTime, SolutionSettings.ApiTimeout, logger);

            // get and store OAuth access token
            client.GetAccessToken(config[ConfigConstants.OAuthTokenUrl],
                config[ConfigConstants.OAuthClientId], apiSecret,
                config[ConfigConstants.OAuthGrantType], config[ConfigConstants.OAuthScope]);

            // folder must exist, it would be created by the upload
            client.CheckFolderExists(config[ConfigConstants.DataUrl]);

            return client;
        }
        #endregion

        #region upload stream to fabric
        private void UploadToFabric(SimpleLogger logger, Dictionary<string, string> config, RestClient client, Stream stream, string filename)
        {
            logger.AppendToLoggerWithDM(string.Format(LogMsg.UploadingFile, filename), args, 80m);

            string fabricUrl = $"{config[ConfigConstants.DataUrl].TrimEnd('/')}/{filename}";
            logger.AppendToLogger(string.Format(LogMsg.FabricUrl, fabricUrl));

            // upload file
            client.UploadStream(stream, fabricUrl);

            logger.AppendToLogger(LogMsg.FileUploaded);
        }
        #endregion

        #region log failure
        private static void LogFailure(SimpleLogger logger, Exception ex)
        {
            // add response body to log if returned
            if (ex is RestClientException restEx && !string.IsNullOrWhiteSpace(restEx.ResponseBody))
                logger.AppendToLogger(string.Format(LogMsg.ResponseBody, restEx.ResponseBody));

            logger.LogFatal(ex);
        }
        #endregion

    }
}
