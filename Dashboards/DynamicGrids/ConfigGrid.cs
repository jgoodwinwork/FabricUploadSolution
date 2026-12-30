#region using directives
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
using OneStreamWorkspacesApi.V800;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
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

                // get instance being edited
                int activeInstance = GetActiveInstance(args);

                // configuration data param
                string configDataParam = HelperMethods.GetParameterNameWithCode(SolutionSettings.ParamConfigData);

                // read json config data
                string configData = HelperMethods.GetParameter(si, workspace.WorkspaceID, configDataParam);

                // get datatable by instance number and return to XFDataTable
                XFDataTable dt = new XFDataTable(si, IntegrationConfig.GetDataTableByInstance(configData, activeInstance), null, -1);

                // build column definitions
                // instance hidden, default puts new rows on the instance being edited
                // key name not editable once added, delete and add again instead
                List<XFDynamicGridColumnDefinition> columnDefinitions = new();
                columnDefinitions.Add(new XFDynamicGridColumnDefinition { ColumnName = nameof(IntegrationConfig.Instance), IsVisible = TriStateBool.FalseValue, DefaultValue = activeInstance.ToString(CultureInfo.InvariantCulture) });
                columnDefinitions.Add(new XFDynamicGridColumnDefinition { ColumnName = nameof(IntegrationConfig.KeyName), Description = "Name", AllowUpdates = TriStateBool.FalseValue });
                columnDefinitions.Add(new XFDynamicGridColumnDefinition { ColumnName = nameof(IntegrationConfig.KeyValue), Description = "Value", BackgroundColor = XFColors.OSLighterGray });
                columnDefinitions.Add(new XFDynamicGridColumnDefinition { ColumnName = nameof(IntegrationConfig.Description), Description = "Description", IsMultilineText = TriStateBool.TrueValue });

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

                // get instance being edited
                int activeInstance = GetActiveInstance(args);

                // configuration data param
                string configDataParam = HelperMethods.GetParameterNameWithCode(SolutionSettings.ParamConfigData);

                // read json config data
                string jsonConfigData = HelperMethods.GetParameter(si, workspace.WorkspaceID, configDataParam);

                // convert json to list of integration config (all instances, all written back)
                var configData = IntegrationConfig.FromJson(jsonConfigData);

                // save result
                XFDynamicGridSaveDataResult saveGrid = new();

                // get changed rows
                List<XFEditedDataRow> editRowList = args.SaveDataArgs.EditedDataRows;

                // loop through rows
                foreach (XFEditedDataRow row in editRowList)
                {

                    // validate row, deletes have no modified values to validate
                    if (row.InsertUpdateOrDelete != DbInsUpdateDelType.Delete
                        && !GridValidation.RowValidated(si, row, saveGrid)) return saveGrid;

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

                            // duplicate row
                            if (currRowConfig != null)
                            {
                                GridValidation.SetGridErrorMessage(saveGrid, $"{currRowConfig.KeyName} already exists");
                                return saveGrid;
                            }

                            var intConfig = new IntegrationConfig(
                                Convert.ToInt32(row.ModifiedDataRow?.Items[nameof(IntegrationConfig.Instance)]),
                                (string)row.ModifiedDataRow?.Items[nameof(IntegrationConfig.KeyName)],
                                (string)row.ModifiedDataRow?.Items[nameof(IntegrationConfig.KeyValue)],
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

                            // remove configuration
                            if (currRowConfig != null) { configData.Remove(currRowConfig); }

                            break;

                        default:
                            break;

                    }

                }

                // convert configuration list back to json
                string updatedConfig = JsonSerializer.Serialize(configData);

                // update parameter
                HelperMethods.SetParameter(si, workspace.WorkspaceID, configDataParam, updatedConfig);

                // return only the instance being edited to the grid
                saveGrid.DataTable = new XFDataTable(si, configData.Where(c => c.Instance == activeInstance).ToDataTable(), null, -1);

                saveGrid.SaveDataTaskResult.ShowMessageBox = true;
                saveGrid.SaveDataTaskResult.Message = "Configuration Saved";
                return saveGrid;

            }
            catch (Exception ex)
            {
                throw new XFException(si, ex);
            }
        }

        #region get active instance
        // instance from dashboard parameter, default to first instance
        private static int GetActiveInstance(DashboardDynamicGridArgs args)
        {
            string value = args.CustomSubstVars.XFGetValue(HelperMethods.GetParameterNameWithCode(SolutionSettings.ParamInstances), "1");

            if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int instance))
                throw new ArgumentException($"Instance '{value}' is invalid. It must be a numeric value.");

            return instance;
        }
        #endregion
    }
}
