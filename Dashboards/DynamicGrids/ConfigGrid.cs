#region using directives
using Newtonsoft.Json;
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
using OneStreamWorkspacesApi.V800;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using static OneStream.Shared.Wcf.BREventOperationType.DataQuality;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class ConfigGrid : IWsasDynamicGridV800
	{
		// integration configuration grid
		
        public XFDynamicGridGetDataResult GetDynamicGridData(SessionInfo si, BRGlobals brGlobals, DashboardWorkspace workspace, DashboardDynamicGridArgs args)
        {
            try
            {

                // settings type
                SettingsType settingType = HelperMethods.ParseEnum<SettingsType>(args.CustomSubstVars.XFGetValue(SolutionSettings.SettingsType));


                // integration key name only currently required for integration settings
                string integrationKeyName = settingType switch
                {
                    SettingsType.Config => HelperMethods.GetParameterName(SolutionSettings.ParamIntegrationKeyName),
                    _ => string.Empty
                };

                // key value parameter, only currently for global settings
                string valueParam = settingType switch
                {
                    SettingsType.Debug => HelperMethods.GetParameterName(SolutionSettings.ParamFlag),
                    _ => string.Empty
                };

                // get instance, config is treated differently than debug and global which are fixed instance numbers
                string activeInstance = settingType switch
                {
                    SettingsType.Config => args.CustomSubstVars.XFGetValue(HelperMethods.GetParameterName(SolutionSettings.ParamInstances)),
                    SettingsType.Debug => SolutionSettings.DebugInstance,
                    SettingsType.Global => SolutionSettings.GlobalInstance,
                    _ => throw new ArgumentOutOfRangeException(nameof(settingType))
                };

                if (settingType == SettingsType.Config && (!int.TryParse(activeInstance, out _)))
                    throw new ArgumentException($"Instance '{activeInstance}' is invalid. It must be a non‑empty numeric value.");


                // configuration data param
                string configDataParam = HelperMethods.GetParameterName(SolutionSettings.ParamConfigData);

                // read json config data
                string configData = HelperMethods.GetParameter(si, workspace.WorkspaceID, configDataParam);


                // get datatable by instance number and return to XFDataTable
                XFDataTable dt = new XFDataTable(si, IntegrationConfig.GetDataTableByInstance(configData, int.Parse(activeInstance)), null, -1);

                // build column definitions
                List<XFDynamicGridColumnDefinition> columnDefinitions = new();
                columnDefinitions.Add(new XFDynamicGridColumnDefinition { ColumnName = "Instance", IsVisible = TriStateBool.FalseValue, DefaultValue = activeInstance });
                columnDefinitions.Add(new XFDynamicGridColumnDefinition { ColumnName = "KeyName", Description = "Name", AllowUpdates = TriStateBool.FalseValue, ParameterName = integrationKeyName });
                columnDefinitions.Add(new XFDynamicGridColumnDefinition { ColumnName = "KeyValue", Description = "Value", BackgroundColor = XFColors.OSLighterGray, ParameterName = valueParam });

                return new XFDynamicGridGetDataResult(dt, columnDefinitions, DataAccessLevel.AllAccess); // return grid result

            }
            catch (Exception ex)
            {
                throw new XFException(si, ex);
            }
        }


        public XFDynamicGridSaveDataResult SaveDynamicGridData(SessionInfo si, BRGlobals brGlobals, DashboardWorkspace workspace, DashboardDynamicGridArgs args)
        {
            try
            {

                // Save configuration data as JSON in dashboard parameter

                // configuration data param
                string configDataParam = HelperMethods.GetParameterName(SolutionSettings.ParamConfigData);

                // read json config data
                string jsonConfigData = HelperMethods.GetParameter(si, workspace.WorkspaceID, configDataParam);

                // convert json to list of integration config data class
                var configData = JsonConvert.DeserializeObject<List<IntegrationConfig>>(jsonConfigData);

                // save result
                XFDynamicGridSaveDataResult saveGrid = new();

                // get changed rows
                List<XFEditedDataRow> editRowList = args.SaveDataArgs.EditedDataRows;

                // loop through rows
                foreach (XFEditedDataRow row in editRowList)
                {

                    // validate row
                    if (!GridValidation.RowValidated(si, row, saveGrid)) return saveGrid;

                    // get stored configuration info for current row
                    IntegrationConfig currRowConfig = configData.FirstOrDefault(
                        config => config.Instance == Convert.ToInt32(row.ModifiedDataRow?.Items[nameof(IntegrationConfig.Instance)]) &&
                        config.KeyName == (string)row.ModifiedDataRow?.Items[nameof(IntegrationConfig.KeyName)]);

                    // check whether insert update or delete
                    switch (row.InsertUpdateOrDelete)
                    {
                        case DbInsUpdateDelType.Update:

                            // update

                            // update config with info from current row
                            if (currRowConfig != null)
                            {
                                currRowConfig.KeyValue = (string)row.ModifiedDataRow?.Items[nameof(IntegrationConfig.KeyValue)];
                                currRowConfig.Description = (string)row.ModifiedDataRow?.Items[nameof(IntegrationConfig.Description)];
                            }

                            break;

                        case DbInsUpdateDelType.Insert:

                            // insert

                            // get key name and value
                            string keyName = (string)row.ModifiedDataRow?.Items[nameof(IntegrationConfig.KeyName)];
                            string keyValue = (string)row.ModifiedDataRow?.Items[nameof(IntegrationConfig.KeyValue)];

                            if (string.IsNullOrWhiteSpace(keyName) || string.IsNullOrWhiteSpace(keyValue))
                            {
                                GridValidation.SetGridErrorMessage(saveGrid, "Name or Value cannot be empty");
                                return saveGrid;
                            }

                            if (currRowConfig != null)
                            {
                                GridValidation.SetGridErrorMessage(saveGrid, $"{currRowConfig.KeyName} already exists");
                                return saveGrid;
                            }

                            var intConfig = new IntegrationConfig(
                                Convert.ToInt32(row.ModifiedDataRow?.Items[nameof(IntegrationConfig.Instance)]),
                                keyName,
                                keyValue,
                                (string)row.ModifiedDataRow?.Items[nameof(IntegrationConfig.Description)]);

                            // insert into existing configuration before next instance number
                            configData.Insert(configData.FindIndex(i => i.Instance > intConfig.Instance)
                                is int i && i >= 0 ? i : configData.Count, intConfig);

                            break;

                        case DbInsUpdateDelType.Delete:

                            // delete

                            // get config to be deleted from original data row
                            currRowConfig = configData.FirstOrDefault(
                                            config => config.Instance == Convert.ToInt32(row.OriginalDataRow.Items[nameof(IntegrationConfig.Instance)]) &&
                                             config.KeyName == (string)row.OriginalDataRow.Items[nameof(IntegrationConfig.KeyName)]);

                            // remove confguration
                            if (currRowConfig != null) { configData.Remove(currRowConfig); }

                            break;

                        //break;
                        default:
                            break;

                    }

                }

                // convert configuration list back to json
                string updatedConfig = JsonConvert.SerializeObject(configData);

                // update parameter
                HelperMethods.SetParameter(si, workspace.WorkspaceID, configDataParam, updatedConfig);

                // deserialize back to datatable and store in save data
                saveGrid.DataTable = new XFDataTable(si, JsonConvert.DeserializeObject<DataTable>(updatedConfig), null, -1);

                saveGrid.SaveDataTaskResult.ShowMessageBox = true;
                saveGrid.SaveDataTaskResult.Message = "Configuration Saved";
                return saveGrid;

            }
            catch (Exception ex)
            {
                throw new XFException(si, ex);
            }
        }
	}
}
