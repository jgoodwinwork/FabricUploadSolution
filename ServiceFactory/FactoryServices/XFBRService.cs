#region using directives
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
using OneStreamWorkspacesApi.V800;
using System;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class XFBRService : IWsasXFBRStringV800
    {
        public string GetXFBRString(SessionInfo si, BRGlobals brGlobals, DashboardWorkspace workspace, DashboardStringFunctionArgs args)
        {
            try
            {
                if (brGlobals == null || workspace == null || args == null) return null;

                return args.FunctionName switch
                {
                    "GetOneLakeFolder" => new XFBRController(si).GetOneLakeFolder(workspace.WorkspaceID),
                    "GetExportSettings" => new XFBRController(si).GetExportSettings(workspace.WorkspaceID),
                    "GetSelectedTime" => new XFBRController(si).GetSelectedTime(args),
                    _ => throw new NotImplementedException($"Function name '{args.FunctionName}' is not being managed.")
                };

            }
            catch (Exception ex)
            {
                throw new XFException(si, ex);
            }
        }
    }
}