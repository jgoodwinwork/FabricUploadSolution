#region using directives
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
using OneStreamWorkspacesApi.V800;
using System;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class DynamicGridService : IWsasDynamicGridV800
    {
        #region Get Dynamic Grid Data
        public XFDynamicGridGetDataResult GetDynamicGridData(SessionInfo si, BRGlobals brGlobals, DashboardWorkspace workspace, DashboardDynamicGridArgs args)
        {
            try
            {
                if (brGlobals == null || workspace == null || args == null) return null;

                return args.Component.Name switch
                {
                    // get configuration dynamic grid
                    $"{SolutionSettings.DynamicGridConfig}_{SolutionSettings.SolutionCode}" => new ConfigGrid().GetDynamicGridData(si, brGlobals, workspace, args),
                    _ => throw new NotImplementedException($"Grid not found name [{args.Component.Name}] is not assigned to a method.")
                };                

            }
            catch (Exception ex)
            {
                throw new XFException(si, ex);
            }
        }
        #endregion

        #region Save Dynamic Grid Data
        public XFDynamicGridSaveDataResult SaveDynamicGridData(SessionInfo si, BRGlobals brGlobals, DashboardWorkspace workspace, DashboardDynamicGridArgs args)
        {
            try
            {

                if (brGlobals == null || workspace == null || args == null) return null;

                return args.Component.Name switch
                {
                    // configuration grid save
                    $"{SolutionSettings.DynamicGridConfig}_{SolutionSettings.SolutionCode}" => new ConfigGrid().SaveDynamicGridData(si, brGlobals, workspace, args),
                    _ => throw new NotImplementedException($"Grid not found name [{args.Component.Name}] is not assigned to a method.")
                };


            }
            catch (Exception ex)
            {
                throw new XFException(si, ex);
            }
        }
        #endregion
    }
}
