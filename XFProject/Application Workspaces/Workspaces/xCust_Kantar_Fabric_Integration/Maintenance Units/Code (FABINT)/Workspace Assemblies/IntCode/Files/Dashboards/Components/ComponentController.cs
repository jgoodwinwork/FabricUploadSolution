#region using directives
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class ComponentController
    {

        #region fields/properties
        private readonly SessionInfo si;
        #endregion

        #region constructor
        public ComponentController(SessionInfo si)
        {
            this.si = si;
        }
        #endregion

        #region change main page parameter in dashboard
        public XFSelectionChangedTaskResult ChangeAdminPage(DashboardWorkspace workspace, DashboardExtenderArgs args)
        {

            // main content page parameter
            string contentPage = HelperMethods.GetParameterNameWithCode(SolutionSettings.ParamMainContent);

            var selectionChangedTaskResult = new XFSelectionChangedTaskResult();
            selectionChangedTaskResult.ChangeCustomSubstVarsInDashboard = true;

            // set content page
            selectionChangedTaskResult.ModifiedCustomSubstVars[contentPage] = args.SelectionChangedTaskInfo.CustomSubstVars.XFGetValue(SolutionSettings.ParamNavMenuBound);
            return selectionChangedTaskResult;

        }
        #endregion
    }
}
