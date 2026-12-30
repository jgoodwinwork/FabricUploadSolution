// server compile does not enable nullable reference types, switch on for '?' annotations
#nullable enable

#region using directives
using System.Text.Json;
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    // configuration row held in the config dashboard parameter as a json array
    // instance number is on every row, so one parameter holds all instances
    public record IntegrationConfig
    {
        // configuration instance
        public int Instance { get; set; }

        // setting name (from ConfigConstants)
        public string KeyName { get; set; }

        // setting value, always text
        public string KeyValue { get; set; }

        // grid description, not used at run time
        public string? Description { get; set; }

        // constructor
        public IntegrationConfig(int instance, string keyName, string keyValue, string? description)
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
                var configs = JsonSerializer.Deserialize<List<IntegrationConfig>>(json);

                if (configs is null)
                    throw new JsonException("Deserialized list is null.");

                return configs;
            }
            catch (JsonException ex)
            {
                // invalid json affects every instance, point at the remedy
                throw new JsonException("Invalid JSON in configuration dashboard parameter." +
                    Environment.NewLine + "Consider restoring from backup." +
                    Environment.NewLine + $"Error: {ex.Message}");
            }
        }
        #endregion

        #region convert json to list of integration config by instance number
        public static List<IntegrationConfig> GetByInstance(string json, int instance)
        {
            var configs = FromJson(json); // throws if the JSON is invalid

            return configs.Where(c => c.Instance == instance).ToList();
        }
        #endregion

        #region convert json to DataTable by instance number
        // used to bind the configuration grid
        public static DataTable GetDataTableByInstance(string json, int instance)
        {
            List<IntegrationConfig> filtered = GetByInstance(json, instance);

            return filtered.ToDataTable();
        }
        #endregion

        #region convert json to Dictionary by instance number
        public static Dictionary<string, string> GetKeyValueDictionaryByInstance(
            SessionInfo si, int instance, Guid workspaceId, string parameter)
        {
            return GetKeyValueDictionaryByInstance(
                HelperMethods.GetParameter(si, workspaceId, parameter), instance);
        }

        public static Dictionary<string, string> GetKeyValueDictionaryByInstance(string json, int instance)
        {
            var configs = GetByInstance(json, instance);

            // skip rows with no key name, an empty grid row should not break the config
            return configs.Where(c => !string.IsNullOrWhiteSpace(c.KeyName))
                          .ToDictionary(c => c.KeyName, c => c.KeyValue);
        }
        #endregion

        #region get configuration from instance number
        // parameter name is suffixed with the solution code
        public static Dictionary<string, string> GetConfigurationByInstance(
            SessionInfo si, Guid workspaceId, int instance)
        {
            return GetKeyValueDictionaryByInstance(si, instance, workspaceId,
                HelperMethods.GetParameterNameWithCode(SolutionSettings.ParamConfigData));
        }
        #endregion

        #region get configuration from instance number with validate keys
        // pass null validate keys to skip the check
        public static Dictionary<string, string> GetConfigurationByInstance(
            SessionInfo si, Guid workspaceId, int instance, string[]? validateKeys = null)
        {
            var configInfo = GetConfigurationByInstance(si, workspaceId, instance);

            if (validateKeys != null)
                HelperMethods.ValidateKeysExist(validateKeys, configInfo);

            return configInfo;
        }
        #endregion

    }
}
