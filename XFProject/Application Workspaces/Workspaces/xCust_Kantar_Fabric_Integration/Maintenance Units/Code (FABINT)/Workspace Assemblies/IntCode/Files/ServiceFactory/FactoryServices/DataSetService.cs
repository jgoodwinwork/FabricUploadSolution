#region using directives
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
using OneStreamWorkspacesApi.V800;
using System;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class DataSetService : IWsasDataSetV800
    {
        public object GetDataSet(SessionInfo si, BRGlobals brGlobals, DashboardWorkspace workspace, DashboardDataSetArgs args)
        {
            try
            {
                if (brGlobals == null && workspace == null && args == null) return null;

                return args.DataSetName switch
                {
                    "GetNavigationMenu" => new NavigationMenuAdapter(si).GetMenu(args, workspace),
                    "ListOneLakeFiles" => new Automation(si, workspace.WorkspaceID).ListOneLakeFiles(),
                    _ => throw new NotImplementedException($"Function name '{args.DataSetName}' is not assigned to a Data Set method.")
                };

            }
            catch (Exception ex)
            {
                throw new XFException(si, ex);
            }
        }
    }
}
