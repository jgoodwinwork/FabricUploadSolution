#region using directives
using Newtonsoft.Json;
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
	public class HelperMethods
	{

        // member helpers

        #region Get Scenario Type
        public static ScenarioType GetScenarioType(SessionInfo si, string scenarioMember)
        {
            // get scenario member id
            int scenarioId = BRApi.Finance.Members.GetMemberId(si, (int)DimTypeId.Scenario, scenarioMember);

            // minus 1 member not found
            if (scenarioId == -1)
            {
                throw new ArgumentException($"Scenario member '{scenarioMember}' not found");
            }

            return BRApi.Finance.Scenario.GetScenarioType(si, scenarioId);
        }
        #endregion

        // security

        #region get secret from key vault (CAT)
        public static string GetSecret(SessionInfo si, string secretName)
		{
		
	    	string secretValue = string.Empty; // store secret
	
		    try
		    {
		
		        // Get Secret
		        secretValue = BRApi.Utilities.GetSecretValue(si, secretName);
		    }
		
		    catch (Exception ex)
		    {
		
		        throw new Exception($"There was a problem retrieving '{secretName}' from CAT (key vault). Check secret exists in CAT. Error: {Environment.NewLine}{ex.GetBaseException().Message}");
		
		    }
		
		    return secretValue;	// return secret value	
		}
        #endregion

        #region does secret exist in key vault (CAT)
        public static bool SecretExists(SessionInfo si, string secretName)
        {
            try
            {
                // get Secret
                BRApi.Utilities.GetSecretValue(si, secretName);
            }

            catch
            {
                return false; // error getting secret, return false

            }

            return true;
        }
        #endregion

        // JSON

        #region check if string is valid JSON
        public static bool IsValidJson(string json)
		{
			// read string and check if valid json
			// valid = true, invalid =false
			
		    try
		    {
		        using var sr = new StringReader(json);
		        using var reader = new JsonTextReader(sr);
		        while (reader.Read()) { }
		        return true;
		    }
		    catch (JsonReaderException)
		    {
		        return false;
		    }
		}		
		#endregion
		
		// general
		
		#region get dictionary from string with name value pairs
		public static Dictionary<string, string> GetDictionaryFromNameValuePair(string nvpString)
		{
		    // Convert name value string to name value format builder
		    var nvpb = new NameValueFormatBuilder(nvpString);
		
		    return nvpb.NameValuePairs; // return dictionary
		}
        #endregion

        #region check if value in a name value pair matches value
		public static bool DoesValueMatchNameInNameValuePair(string nvpString, string name, string value)
		{
            // Convert name value string to name value format builder
            var nvpb = new NameValueFormatBuilder(nvpString);

			// check that value matches the name and return result
			return nvpb.NameValuePairs.TryGetValue(name, out var storedValue) && storedValue == value;
        }
        #endregion

        #region get value from dictionary or return true or false
        public static bool GetValueFromDictionaryOrBool(IDictionary<string, string> dict,
            string key, bool defaultValue = false)
        {
			// try to get a value from a dictionary
			// if not found return false or pass in optional bool to set default value

            return dict.TryGetValue(key, out var value)
                && bool.TryParse(value, out var parsed) ? parsed : defaultValue;
        }
        #endregion

        #region parse enum from string
        public static TEnum ParseEnum<TEnum>(string value, bool failNotFound = true) where TEnum : struct, Enum
        {
            if (Enum.TryParse<TEnum>(value, ignoreCase: true, out var result))
                return result;

            if (failNotFound)
            {
                throw new ArgumentException($"'{value}' is not a valid value for enum {typeof(TEnum).Name}");
            }

            return default;
        }
        #endregion

        // dictionary
        #region get missing keys in a dictionary comparing to a ienumerable string
        public static string GetMissingKeys(IEnumerable<string> requiredKeys, IDictionary<string, string> dict)
        {
            // get a list of missing keys
            var missing = requiredKeys.Where(k => !dict.ContainsKey(k)).ToList();

            // return comma separated list of keys
            return string.Join(", ", missing);
        }

        public static void ValidateKeysExist(IEnumerable<string> requiredKeys, IDictionary<string, string> dict)
        {
            // get missing keys as comma separated string
            var missing = GetMissingKeys(requiredKeys, dict);

            // if missing keys, throw exception
            if (!string.IsNullOrEmpty(missing))
                throw new ArgumentException($"Configuration is missing keys: {missing}");
        }
        #endregion

        // directory and files

        #region get groups admin folder
        public static string GetGroupsAdminFolder(SessionInfo si)
        {
            // file share root
            string fileShareRoot = BRApi.FileSystem.GetFileShareFolder(si, FileShareFolderTypes.FileShareRoot, null);

            // groups folder
            string groupsFolder = FileShareFolderHelper.GetGroupsFolderForApp(si, true, fileShareRoot, si.AppName);

            // return full path to administrators folder
            return Path.Combine(groupsFolder, "Administrators");
        }
        #endregion

        // dashboard

        #region create XFSelectionChangedTaskResult with Message and is Ok

        // create XFSelectionChangedTaskResult
        // if isOk = false then add Message
        public static XFSelectionChangedTaskResult CreateChangedTaskResult(bool isOk, bool stopRefresh, string msg)
		{
		    var selectionChangedTaskResult = new XFSelectionChangedTaskResult();
		
		    if (!isOk) // Failure
		    {
		        selectionChangedTaskResult.IsOK = false;

				if (stopRefresh)
				{
					// cancel any refresh
					selectionChangedTaskResult.ChangeSelectionChangedUIActionInDashboard = true;
					selectionChangedTaskResult.ModifiedSelectionChangedUIActionInfo.SelectionChangedUIActionType =
						XFSelectionChangedUIActionType.NoAction;
				}
		    }
		
		    if (!string.IsNullOrEmpty(msg)) // If message has been supplied, set to show
		    {
		        selectionChangedTaskResult.ShowMessageBox = true;
		        selectionChangedTaskResult.Message = msg;
		    }
		
		    return selectionChangedTaskResult;
		}
        #endregion

        #region get dashboard parameter value
        public static string GetParameter(SessionInfo si, Guid workspaceId, string parameter)
        {
            string paramValue = BRApi.Dashboards.Parameters.GetLiteralParameterValue(si, false, workspaceId, parameter);

            if (string.IsNullOrEmpty(paramValue) || paramValue.XFEqualsIgnoreCase("Unknown"))
                throw new ArgumentException($"Parameter '{parameter}' does not exist or does not contain data");

            return paramValue;
        }
        #endregion

        #region update database parameter value
        public static void SetParameter(SessionInfo si, Guid workspaceId, string parameter, string newValue)
        {
            BRApi.Dashboards.Parameters.SetLiteralParameterValue(si, false, workspaceId, parameter, newValue);
        }
        #endregion

        #region get dashboard parameter display item from value
        public static string GetParamterDisplayItemFromValue(SessionInfo si, string parameter, string item, Guid workspaceId = default)
        {
            DashboardParamDisplayInfo displayInfo = BRApi.Dashboards.Parameters.GetParameterDisplayInfo(si, false, null, workspaceId, parameter);

            if (displayInfo == null) throw new ArgumentException($"Parameter '{parameter}' was not found");

            // return value if found or null
            return displayInfo.ComboBoxItemsForBoundList.FirstOrDefault(nvp => nvp.Value == item)?.Name;

        }
        #endregion

        #region get dashboard parameter value item from display item
        public static string GetParamterValueFromDisplayItem(SessionInfo si, string parameter, string item, Guid workspaceId = default)
        {
            DashboardParamDisplayInfo displayInfo = BRApi.Dashboards.Parameters.GetParameterDisplayInfo(si, false, null, workspaceId, parameter);

            if (displayInfo == null) throw new ArgumentException($"Parameter '{parameter}' was not found");

            // return value if found or null
            return displayInfo.ComboBoxItemsForBoundList.FirstOrDefault(nvp => nvp.Name == item)?.Value;

        }
        #endregion

        #region get dashboard parameter default value
        public static string GetParameterDefaultValue(SessionInfo si, string parameter, Guid workspaceId = default)
        {
            DashboardParamDisplayInfo displayInfo = BRApi.Dashboards.Parameters.GetParameterDisplayInfo(si, false, null, workspaceId, parameter);

            if (displayInfo == null) throw new ArgumentException($"Parameter '{parameter}' was not found");

            // return default value
            return displayInfo.DefaultValueAfterSubstitution;


        }
		#endregion


		#region get parameter name
		public static string GetParameterName(string setting)
        {
			// suffixed solution code to parameter
            return $"{setting}_{SolutionSettings.SolutionCode}";
        }
        #endregion

	}
}
