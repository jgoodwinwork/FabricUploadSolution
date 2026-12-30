#region using directives
using System;
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
using OneStreamWorkspacesApi;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class ServiceFactory : IWsAssemblyServiceFactory
    {
        public IWsAssemblyServiceBase CreateWsAssemblyServiceInstance(SessionInfo si, BRGlobals brGlobals,
            DashboardWorkspace workspace, WsAssemblyServiceType wsAssemblyServiceType, string itemName)
        {
            try
            {
                return wsAssemblyServiceType switch
                {
                    WsAssemblyServiceType.Component => new ComponentService(),
                    WsAssemblyServiceType.Dashboard => new DashboardService(),                    
                    WsAssemblyServiceType.DataManagementStep => new DMStepService(),
                    WsAssemblyServiceType.DataSet => new DataSetService(),
                    WsAssemblyServiceType.DynamicGrid => new DynamicGridService(),
                    WsAssemblyServiceType.XFBRString => new XFBRService(),                        
                    _ => throw new NotSupportedException(
                                $"Unsupported service type: {wsAssemblyServiceType}")
                };                
                
            }
            catch (Exception ex)
            {
                throw new XFException(si, ex);
            }
        }
    }
}
