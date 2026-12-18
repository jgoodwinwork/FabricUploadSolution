#region using directives
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
using System;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class ComponentController
    {

        #region fields/properties
        private readonly SessionInfo si;
        #endregion

        #region contructor
        public ComponentController(SessionInfo si)
        {
            this.si = si;
        }
        #endregion

        #region change main page parameter in dashboard
        public XFSelectionChangedTaskResult ChangeAdminPage(DashboardWorkspace workspace, DashboardExtenderArgs args)
        {

            // main content page parameter
            string contentPage = HelperMethods.GetParameterName(SolutionSettings.ParamMainContent); 

            var selectionChangedTaskResult = new XFSelectionChangedTaskResult();
            selectionChangedTaskResult.ChangeCustomSubstVarsInDashboard = true;

            // set content page
            selectionChangedTaskResult.ModifiedCustomSubstVars[contentPage] = args.SelectionChangedTaskInfo.CustomSubstVars.XFGetValue(SolutionSettings.ParamNavMenuBound);
            return selectionChangedTaskResult;

        }
        #endregion

        #region set active instance parameter
        public XFSelectionChangedTaskResult SetActiveInstance(DashboardWorkspace workspace, DashboardExtenderArgs args)
        {
            // active instance parameter
            string activeInstanceParam = HelperMethods.GetParameterName(SolutionSettings.ParamActiveInstance);

            // instances parameter
            string instancesParam = HelperMethods.GetParameterName(SolutionSettings.ParamInstances);

            // get active instance
            string activeInstance = HelperMethods.GetParameter(si, workspace.WorkspaceID, activeInstanceParam);

            // get selected instance to update to
            string selectedInstance = args.SelectionChangedTaskInfo.CustomSubstVars.XFGetValue(instancesParam);

            if (activeInstance == selectedInstance) return HelperMethods.CreateChangedTaskResult(isOk: false, stopRefresh: true, "Selected instance is same as active instance");

            // update parameter to set active instance
            HelperMethods.SetParameter(si, workspace.WorkspaceID, activeInstanceParam, selectedInstance);

            return HelperMethods.CreateChangedTaskResult(isOk: true, stopRefresh: false, "Active instance has been updated");

        }
        #endregion
    }
}
