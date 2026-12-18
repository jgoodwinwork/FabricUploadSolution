#region using directives
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.CSharp;
using OneStream.Finance.Database;
using OneStream.Finance.Engine;
using OneStream.Shared.Common;
using OneStream.Shared.Database;
using OneStream.Shared.Engine;
using OneStream.Shared.Wcf;
using OneStream.Stage.Database;
using OneStream.Stage.Engine;
using OneStream.Data.DataFrame;
using OneStream.Data.DataFrame.Abstractions;
using OneStreamWorkspacesApi;
using OneStreamWorkspacesApi.V800;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
	public class DynamicGridService : IWsasDynamicGridV800
	{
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
	}
}
