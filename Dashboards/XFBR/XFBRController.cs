#region using directives
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class XFBRController
    {

        #region fields/properties
        private readonly SessionInfo si;
        #endregion

        #region contructor
        public XFBRController(SessionInfo si)
        {
            this.si = si;
        }
        #endregion

        #region get active instance name
        public string GetActiveInstanceName(DashboardWorkspace workspace)
        {

            // active instance parameter
            string activeInstanceParam = HelperMethods.GetParameterName(SolutionSettings.ParamActiveInstance);

            // get active instance
            string activeInstance = HelperMethods.GetParameter(si, workspace.WorkspaceID, activeInstanceParam);

            // get instance display name from active instance 
            return IntegrationConfig.GetInstanceNameFromNumber(si, workspace.WorkspaceID, int.Parse(activeInstance));

        }
        #endregion

    }
}
