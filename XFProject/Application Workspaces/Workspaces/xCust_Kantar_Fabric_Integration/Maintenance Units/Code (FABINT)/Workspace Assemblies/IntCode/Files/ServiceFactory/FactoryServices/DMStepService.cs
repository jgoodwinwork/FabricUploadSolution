#region using directives
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
using OneStreamWorkspacesApi.V800;
using System;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
	public class DMStepService : IWsasDataManagementStepV800
	{
        public void ProcessDataManagementStep(SessionInfo si, BRGlobals brGlobals, DashboardWorkspace workspace, ExtenderArgs args)
        {
            try
            {
                if (brGlobals == null && workspace == null && args?.DataMgmtArgs == null) return;

                #region upload file to fabric
                if (args.DataMgmtArgs.CurrentStep.Step.Name.XFEqualsIgnoreCase("UploadFileToFabric"))
                {
                    // create instance of class to manage processes and execute workflow process
                    new Automation(si, args).UploadFileToFabric();
                }
                #endregion

            }
            catch (Exception ex)
            {
                throw new XFException(si, ex);
            }
        }
	}
}
