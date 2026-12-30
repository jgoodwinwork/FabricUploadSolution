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

            if (brGlobals == null && workspace == null && args?.DataMgmtArgs == null) return;

            switch (args.DataMgmtArgs.CurrentStep.Step.Name)
            {
                case SolutionSettings.DMStepFileUpload:
                    new Automation(si, args).FileUpload();
                    break;

                case SolutionSettings.DMStepDataExport:
                    new Automation(si, args).DataExport();
                    break;

                default:
                    throw new NotImplementedException("Data Management Step not implemented: " + args.DataMgmtArgs.CurrentStep.Step.Name);
            }

        }
    }
}
