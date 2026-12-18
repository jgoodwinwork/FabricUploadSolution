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
    public class DashboardService : IWsasDashboardV800
    {
        public XFLoadDashboardTaskResult ProcessLoadDashboardTask(SessionInfo si, BRGlobals brGlobals, DashboardWorkspace workspace, DashboardExtenderArgs args)
        {
            try
            {
                if (brGlobals == null || workspace == null || args?.LoadDashboardTaskInfo == null) return null;

                if (args.LoadDashboardTaskInfo.Reason != LoadDashboardReasonType.Initialize
                    || args.LoadDashboardTaskInfo.Action != LoadDashboardActionType.BeforeFirstGetParameters) return null;

                return args.FunctionName switch
                {
                    "OnloadAdministration" => OnloadAdministration(si, workspace, args),
                    _ => throw new NotImplementedException($"Function name '{args.FunctionName}' is not assigned to a dashboard onload.")
                };


            }
            catch (Exception ex)
            {
                throw new XFException(si, ex);
            }
        }

        #region onload of administration dashboard
        private XFLoadDashboardTaskResult OnloadAdministration(SessionInfo si, DashboardWorkspace workspace, DashboardExtenderArgs args)
        {

            // main content page parameter
            string contentPage = HelperMethods.GetParameterName(SolutionSettings.ParamMainContent);
            
            // navigation menu parameter
            string navMenuParam = HelperMethods.GetParameterName(SolutionSettings.ParamNavMenuItems);

            // active instance 
            string activeInstance = HelperMethods.GetParameter(si, workspace.WorkspaceID, HelperMethods.GetParameterName(SolutionSettings.ParamActiveInstance));

            // get default page from navigation parameter
            string defaultPage = HelperMethods.GetParameterDefaultValue(si, navMenuParam, workspace.WorkspaceID);

            var loadDashboardTaskResult = new XFLoadDashboardTaskResult();
            loadDashboardTaskResult.ChangeCustomSubstVarsInDashboard = true;
            loadDashboardTaskResult.ModifiedCustomSubstVars.Add(contentPage, defaultPage);  // default content page

            // set selected memu page to be the same as the default content page
            loadDashboardTaskResult.ModifiedCustomSubstVars.Add(SolutionSettings.ParamNavMenuBound, defaultPage);

            // add settings type based on the default content page
            var pageSplit = defaultPage.Split('_');

            if (pageSplit.Length >= 2)
                loadDashboardTaskResult.ModifiedCustomSubstVars.Add(SolutionSettings.SettingsType, HelperMethods.ParseEnum<SettingsType>(pageSplit[1]).ToString());

            // add active instance
            if (!string.IsNullOrEmpty(activeInstance))
                loadDashboardTaskResult.ModifiedCustomSubstVars.Add(HelperMethods.GetParameterName(SolutionSettings.ParamInstances), activeInstance);

            return loadDashboardTaskResult;

        }
        #endregion

    }
}
