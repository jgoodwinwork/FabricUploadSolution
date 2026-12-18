#region using directives
using Microsoft.CSharp;
using OneStream.Finance.Database;
using OneStream.Finance.Engine;
using OneStream.Shared.Common;
using OneStream.Shared.Database;
using OneStream.Shared.Engine;
using OneStream.Shared.Wcf;
using OneStream.Stage.Database;
using OneStream.Stage.Engine;
using OneStreamWorkspacesApi;
using OneStreamWorkspacesApi.V800;
using Renci.SshNet.Messages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Linq;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class GridValidation
    {

        // validate key value in row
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

            if (ConfigConstants.SecretKeys.Contains(keyName))
            {
                if (!HelperMethods.SecretExists(si, keyValue))
                {
                    SetGridErrorMessage(gridResult, $"Secret: '{keyValue}' was not found. Validate Secrets in CAT");
                    return false;
                }
            }

            return true;
        }

        // return grid result error message
        public static void SetGridErrorMessage(XFDynamicGridSaveDataResult gridResult, string errorMessage)
        {

            gridResult.SaveDataTaskResult.IsOK = false;
            gridResult.DataTable = new XFDataTable();
            gridResult.SaveDataTaskResult.ShowMessageBox = true;
            gridResult.SaveDataTaskResult.Message = errorMessage;

        }
    }
}
