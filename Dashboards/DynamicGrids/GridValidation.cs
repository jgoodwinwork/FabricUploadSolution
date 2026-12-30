#region using directives
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
using System;
using System.Linq;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class GridValidation
    {

        #region validate grid row
        // validate key and values in row
        // if does not pass validation, update grid result and return false
        public static bool RowValidated(SessionInfo si, XFEditedDataRow row, XFDynamicGridSaveDataResult gridResult)
        {

            // key name
            string keyName = row.ModifiedDataRow?.Items[nameof(IntegrationConfig.KeyName)].ToString();

            // key value
            string keyValue = row.ModifiedDataRow?.Items[nameof(IntegrationConfig.KeyValue)].ToString();

            // check key is not null or empty
            if (string.IsNullOrWhiteSpace(keyName))
            {
                SetGridErrorMessage(gridResult, "Key name cannot be empty");
                return false;
            }

            // check if empty value for key
            if (string.IsNullOrWhiteSpace(keyValue))
            {
                SetGridErrorMessage(gridResult, $"Value for key: '{keyName}' cannot be empty");
                return false;
            }

            // true or false settings
            if (ConfigConstants.BooleanKeys.Contains(keyName, StringComparer.OrdinalIgnoreCase))
            {
                // same parse as run time, so a saved value never silently falls back to the default
                if (!bool.TryParse(keyValue, out _))
                {
                    SetGridErrorMessage(gridResult, $"Value for key: '{keyName}' must be True or False");
                    return false;
                }
            }

            // validate secret exists
            if (ConfigConstants.SecretKeys.Contains(keyName))
            {
                if (!HelperMethods.SecretExists(si, keyValue))
                {
                    SetGridErrorMessage(gridResult, $"Secret: '{keyValue}' was not found. Validate Secrets in CAT");
                    return false;
                }
            }

            // validate cube
            if (keyName.Equals(ConfigConstants.FdxCube, StringComparison.OrdinalIgnoreCase))
            {
                if (BRApi.Finance.Cubes.GetCubeInfo(si, keyValue) == null)
                {
                    SetGridErrorMessage(gridResult, $"Cube: '{keyValue}' was not found.");
                    return false;
                }
            }

            // validate consolidation member
            if (keyName.Equals(ConfigConstants.FdxConsMember, StringComparison.OrdinalIgnoreCase))
            {
                if (BRApi.Finance.Members.GetMember(si, (int)DimTypeId.Consolidation, keyValue) == null)
                {
                    SetGridErrorMessage(gridResult, $"Consolidation member: '{keyValue}' was not found.");
                    return false;
                }
            }

            // validate view member
            if (keyName.Equals(ConfigConstants.FdxViewMember, StringComparison.OrdinalIgnoreCase))
            {
                if (BRApi.Finance.Members.GetMember(si, (int)DimTypeId.View, keyValue) == null)
                {
                    SetGridErrorMessage(gridResult, $"View member: '{keyValue}' was not found.");
                    return false;
                }
            }

            return true;
        }
        #endregion

        #region grid result error message
        // return grid result error message
        public static void SetGridErrorMessage(XFDynamicGridSaveDataResult gridResult, string errorMessage)
        {
            gridResult.SaveDataTaskResult.IsOK = false;
            gridResult.DataTable = new XFDataTable();
            gridResult.SaveDataTaskResult.ShowMessageBox = true;
            gridResult.SaveDataTaskResult.Message = errorMessage;
        }
        #endregion
    }
}
