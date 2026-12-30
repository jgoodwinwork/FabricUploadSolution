#region using directives
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
using OneStreamWorkspacesApi.V800;
using System;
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
            string contentPage = HelperMethods.GetParameterNameWithCode(SolutionSettings.ParamMainContent);

            // navigation menu parameter
            string navMenuParam = HelperMethods.GetParameterNameWithCode(SolutionSettings.ParamNavMenuItems);

            // get default page from navigation parameter
            string defaultPage = HelperMethods.GetParameterDefaultValue(si, navMenuParam, workspace.WorkspaceID);

            var loadDashboardTaskResult = new XFLoadDashboardTaskResult();
            loadDashboardTaskResult.ChangeCustomSubstVarsInDashboard = true;
            loadDashboardTaskResult.ModifiedCustomSubstVars.Add(contentPage, defaultPage);  // default content page

            // set selected menu page to be the same as the default content page
            loadDashboardTaskResult.ModifiedCustomSubstVars.Add(SolutionSettings.ParamNavMenuBound, defaultPage);

            // set scenario and time filter back to their default values
            string scenarioParam = HelperMethods.GetParameterNameWithCode(SolutionSettings.ParamExportScenario);
            string timeParam = HelperMethods.GetParameterNameWithCode(SolutionSettings.ParamExportTimeFilter);

            loadDashboardTaskResult.ModifiedCustomSubstVars.Add(scenarioParam, HelperMethods.GetParameterDefaultValue(si, scenarioParam, workspace.WorkspaceID));
            loadDashboardTaskResult.ModifiedCustomSubstVars.Add(timeParam, HelperMethods.GetParameterDefaultValue(si, timeParam, workspace.WorkspaceID));

            return loadDashboardTaskResult;

        }
        #endregion

    }
}