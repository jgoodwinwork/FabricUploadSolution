#region using directives
using System;
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
using OneStreamWorkspacesApi.V800;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
	public class ComponentService : IWsasComponentV800
	{
        public XFSelectionChangedTaskResult ProcessComponentSelectionChanged(SessionInfo si, BRGlobals brGlobals, DashboardWorkspace workspace, DashboardExtenderArgs args)
        {
            try
            {
                if (brGlobals == null || workspace == null || args?.SelectionChangedTaskInfo == null) return null;

                return args.FunctionName switch
                {
                    "ChangeAdminPage" => new ComponentController(si).ChangeAdminPage(workspace, args),
                    "SetActiveInstance" => new ComponentController(si).SetActiveInstance(workspace, args),
                    _ => throw new NotImplementedException($"Function name '{args.FunctionName}' is not assigned to a dashboard component.")
                };

 

            }
            catch (Exception ex)
            {
				throw new XFException(si, ex);
            }
        }
	}
}
