using OneStream.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    // setting variables for the solution
    public class SolutionSettings
    {

        // Solution Code
        public const string SolutionCode = "FABINT";

        // Solution workspace namespace
        public const string WorkspaceNamespace = "Fabric";


        // ------------------------------------ POC2 (Option 3) ---------------------------------------

        // filename prefix
        public const string ExportFilePrefix = "DataExportPOC_";

        // timestamp for file
        public const string ExportFileTimestamp = "yyyyMMdd_HHmmss";

        // file type
        public const string ExportFileType = ".parquet";

        // ---------------------------------------- FDX -----------------------------------------------

        // FDX values will be fixed for POC2

        public const string FdxCubeName = "GROUP"; // Cube
        public const string FdxEntityFilter = "E#KLWWT.Base"; // Entity filter
        public const string FdxConsName = "USD"; // Consolidation member
        public const string FdxViewName = "Periodic"; // View member
        public const string FdxScenarioFilter = "S#ACTUAL_CY_BUDRate"; // Scenario filter
        public const string FdxTimeFilter = "T#2026.Base";

        public const string FdxFilter = "Amount <> 0 AND UD5 Not In ('TXM_UnMatched','TXM_Matched')";

        public const bool FdxRemoveNoData = true; // remove no data should be set to true
        public const int FdxParallelCount = 8; // number of parallel threads

        // ------------------------------------  REST API ---------------------------------------------

        // number of retries if request fails
        public const int ApiMaxRetries = 5;

        // delay in seconds between each retry of failure
        public const int ApiWaitTime = 1;

        // http timeout in minutes
        public const int ApiTimeout = 10;

        // list of http status codes which should be included in a retry attempt
        public static readonly int[] RetryCodes = { 408, 429, 500, 502, 503, 504 };

        // ----------------------------- Navigation Menu --------------------------------------

        // width of navigation main menu
        public static readonly int NavMainMenuWidth = 150;

        // height of navigation main menu
        public static readonly int NavMainMenuHeight = 28;

        // width of navigation child menu
        public static readonly int NavChildMenuWidth = 165;


        // -------------------------- Components/Parameters ------------------------------------------

        // global config settings instance
        public const string GlobalInstance = "9999";

        // debug/process config settings instance
        public const string DebugInstance = "8888";

        // administration menu name
        public const string MenuTitleNameAdmin = "Manage";

        // flag parameter yes/no true/false (in dynamic grid)
        public const string ParamFlag = "ParamFlag";

        // settings type => config, debug, global
        public const string SettingsType = "SettingsType";

        // will be suffixed with _ + solution code

        // config dynamic grid
        public const string DynamicGridConfig = "dg_ConfigSettings";

        // active configuration instance
        public const string ParamActiveInstance = "IntegrationActiveInstance";

        // configuration instances
        public const string ParamInstances = "IntegrationInstance";

        // configuration date
        public const string ParamConfigData = "IntegrationConfigData";

        // key name parameter in dynamic grid
        public const string ParamIntegrationKeyName = "IntegrationKeyName";

        // navigation menu items
        public const string ParamNavMenuItems = "NavigationMenuItems";

        // navigation menu bound parameter
        public const string ParamNavMenuBound = "Navigation_MenuSelection";

        // main content page
        public const string ParamMainContent = "MainContentPage";

    }
}
