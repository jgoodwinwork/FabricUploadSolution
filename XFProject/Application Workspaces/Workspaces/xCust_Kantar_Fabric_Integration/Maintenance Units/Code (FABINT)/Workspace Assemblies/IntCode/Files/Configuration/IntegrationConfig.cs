#region using directives
using Microsoft.CSharp;
//using System.Text.Json;
using Newtonsoft.Json;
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
	// integration configuration setting 
	// used for JSON serializing in dynamic grid
	public record IntegrationConfig
	{
		public int Instance { get; set; }
		public string KeyName { get; set; }
		public string KeyValue { get; set; }
		public string Description { get; set; }

		// constructor
		public IntegrationConfig(int instance, string keyName, string keyValue, string description)
		{
			Instance = instance;
			KeyName = keyName;
			KeyValue = keyValue;
			Description = description;
		}

        #region convert json to list of integration config
        public static List<IntegrationConfig> FromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new ArgumentException("JSON input cannot be null or empty.", nameof(json));

            try
            {
                var configs = JsonConvert.DeserializeObject<List<IntegrationConfig>>(json);

                if (configs is null)
                    throw new JsonException("Deserialized list is null.");

                return configs;
            }
            catch (JsonException ex)
            {
                throw new JsonException("Invalid JSON or structure for List<IntegrationConfig>.", ex);
            }
        }
        #endregion

        #region convert json to list of integration config by instance number
        public static List<IntegrationConfig> GetByInstance(string json, int instance)
        {
            // convert json string in list of IntegrationConfig
            var configs = FromJson(json); // throws if JSON is invalid

            // return list where passed in instance matches
            return configs.Where(c => c.Instance == instance).ToList();
        }
        #endregion

        #region convert json to DataTable by instance number
        public static DataTable GetDataTableByInstance(string json, int instance)
        {
            // First filter the JSON using your existing method
            var filtered = GetByInstance(json, instance);

            // Convert filtered list back to JSON
            string filteredJson = JsonConvert.SerializeObject(filtered);

            // Convert JSON => DataTable
            return JsonConvert.DeserializeObject<DataTable>(filteredJson);
        }
        #endregion

        #region convert json to Dictionary by instance number

        // pass in session info instance, workspace id, parameter name
        public static Dictionary<string, string> GetKeyValueDictionaryByInstance(SessionInfo si, int instance, Guid workspaceId, string parameter)
        {
            // Get parameter with json and convert to KeyName and KeyValue to dictionary
            return GetKeyValueDictionaryByInstance(HelperMethods.GetParameter(si, workspaceId, parameter),instance);
        }

        // pass in JSON and instance
        public static Dictionary<string, string> GetKeyValueDictionaryByInstance(string json, int instance)
        {
            // Get only the configs for the given instance
            var configs = GetByInstance(json, instance);

            // Convert to dictionary: KeyName → KeyValue
            return configs.Where(c => !string.IsNullOrWhiteSpace(c.KeyName)).ToDictionary(c => c.KeyName, c => c.KeyValue);
        }

        #endregion


        #region get configuration from instance number
        public static Dictionary<string, string> GetConfigurationByInstance(SessionInfo si, Guid workspaceId, int instance)
        {
            return GetKeyValueDictionaryByInstance(si, instance, workspaceId, HelperMethods.GetParameterName(SolutionSettings.ParamConfigData));
        }
        #endregion

        #region get instance name from number
        public static string GetInstanceNameFromNumber(SessionInfo si, Guid workspaceId, int instance)
        {

            return HelperMethods.GetParamterDisplayItemFromValue(si,
                HelperMethods.GetParameterName(SolutionSettings.ParamInstances),
                instance.ToString(), workspaceId);

        }
        #endregion

        #region get instance number from name
        public static int GetInstanceNumberFromName(SessionInfo si, Guid workspaceId, string instanceName)
        {
            // get instances parameter value based on name
            var value = HelperMethods.GetParamterValueFromDisplayItem(
                si,
                HelperMethods.GetParameterName(SolutionSettings.ParamInstances),
                instanceName,
                workspaceId);

            if (!int.TryParse(value, out int instanceNumber))
            {
                throw new ArgumentException($"Instance '{instanceName}' must map to a valid integer.");
            }

            return instanceNumber;
        }
        #endregion

        #region get debug settings
        public static Dictionary<string, string> GetDebugSettings(SessionInfo si, Guid workspaceId)
        {
            return GetConfigurationByInstance(si, workspaceId, int.Parse(SolutionSettings.DebugInstance));
        }
        #endregion

        #region get global settings
        public static Dictionary<string, string> GetGlobalSettings(SessionInfo si, Guid workspaceId)
        {
            return GetConfigurationByInstance(si, workspaceId, int.Parse(SolutionSettings.GlobalInstance));
        }
        #endregion

        #region get debug and global setting
        public static Dictionary<string, string> GetDebugAndGlobalSettings(SessionInfo si, Guid workspaceId)
        {
            // get debug settings
            var debugSettings = GetDebugSettings(si, workspaceId);

            // get global settings
            var globalSettings = GetGlobalSettings(si, workspaceId);

            // combine debug and global settings
            return globalSettings.Concat(debugSettings)
                                .GroupBy(kv => kv.Key)
                                .ToDictionary(g => g.Key, g => g.First().Value);
        }
        #endregion

    }
}
