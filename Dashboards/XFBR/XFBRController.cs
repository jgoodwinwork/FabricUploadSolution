#region using directives
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
using System;
using System.Collections.Generic;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class XFBRController
    {

        #region fields/properties
        private readonly SessionInfo si;
        #endregion

        #region constructor
        public XFBRController(SessionInfo si)
        {
            this.si = si;
        }
        #endregion

        #region get OneLake folder
        public string GetOneLakeFolder(Guid workspaceId)
        {
            // connection settings are held in the file upload instance
            Dictionary<string, string> config = IntegrationConfig.GetConfigurationByInstance(
                si, workspaceId, (int)ProcessType.FileUpload, new[] { ConfigConstants.DataUrl });

            // path is workspace/lakehouse/folder, only show the folder
            string url = config[ConfigConstants.DataUrl];
            string[] pathParts = new Uri(url).AbsolutePath.Trim('/').Split('/', 3);

            return pathParts.Length == 3 ? Uri.UnescapeDataString(pathParts[2]) : url;
        }
        #endregion

        #region get data extract settings
        public string GetExportSettings(Guid workspaceId)
        {
            // FDX settings are held in the data export instance
            // not validated, a missing setting is shown as blank so the page still opens
            Dictionary<string, string> config = IntegrationConfig.GetConfigurationByInstance(
                si, workspaceId, (int)ProcessType.DataExport);

            return string.Format(SolutionSettings.ExportSettingsLabel,
                config.XFGetValue(ConfigConstants.FdxCube, string.Empty), config.XFGetValue(ConfigConstants.FdxEntityFilter, string.Empty),
                config.XFGetValue(ConfigConstants.FdxConsMember, string.Empty), config.XFGetValue(ConfigConstants.FdxViewMember, string.Empty));
        }
        #endregion

        #region get selected time filter
        public string GetSelectedTime(DashboardStringFunctionArgs args)
        {
            string timeFilter = args.CustomSubstVars.XFGetValue(
                HelperMethods.GetParameterNameWithCode(SolutionSettings.ParamExportTimeFilter), string.Empty);

            // empty or only the prefix, nothing selected
            return string.IsNullOrWhiteSpace(timeFilter) || timeFilter.Trim().XFEqualsIgnoreCase("T#")
                ? SolutionSettings.ExportNoTimeLabel : timeFilter;
        }
        #endregion

    }
}