namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    // setting variables for the solution
    public class SolutionSettings
    {

        // ------------------------------------  REST API ---------------------------------------------

        // number of retries if request fails
        public const int ApiMaxRetries = 5;

        // delay in seconds between each retry of failure
        public const int ApiWaitTime = 1;

        // http timeout in minutes
        public const int ApiTimeout = 10;

        // list of http status codes which should be included in a retry attempt
        public static readonly int[] RetryCodes = { 408, 429, 500, 502, 503, 504 };

        // ----------------------------------  Data Extract (FDX) ---------------------------------------

        // remove no data should be set to true
        public const bool FdxRemoveNoData = true;

        // number of parallel threads
        public const int FdxParallelCount = 8;

        // name of extract file (date, scenario, time, timestamp)
        public const string ExportFileName = "onestream2-d-{0}-facts_{1}_{2}-{3}.parquet";

        // date for file
        public const string ExportFileDate = "yyyyMMdd";

        // timestamp for file
        public const string ExportFileTimestamp = "yyyyMMdd_HHmmss";

        // ----------------------------- Navigation Menu --------------------------------------

        // width of navigation main menu
        public static readonly int NavMainMenuWidth = 150;

        // height of navigation main menu
        public static readonly int NavMainMenuHeight = 28;

        // width of navigation child menu
        public static readonly int NavChildMenuWidth = 165;

        // -------------------------------  Data Management ---------------------------------------------

        // step name for file upload process
        public const string DMStepFileUpload = "UploadFileToFabric";

        // step name for data extract process
        public const string DMStepDataExport = "ExportAndUploadToFabric";

        // ----------------------------------  Logging --------------------------------------------------

        // process name for file upload
        public const string ProcessLogFileUpload = "Fabric File Upload";

        // process name for data extract
        public const string ProcessLogDataExport = "Fabric Data Extract";

        // -------------------------- Components/Parameters ------------------------------------------

        // Solution Code
        public const string SolutionCode = "FABINT"; // suffixed to parameters

        // workspace namespace prefix, used to reference parameters where workspace is not known
        public const string WorkspaceNamespace = "Fabric";

        // will be suffixed with _ + solution code

        // configuration data
        public const string ParamConfigData = "IntegrationConfigData";

        // configuration instances
        public const string ParamInstances = "IntegrationInstance";

        // config dynamic grid
        public const string DynamicGridConfig = "dg_ConfigSettings";

        // navigation menu items
        public const string ParamNavMenuItems = "NavigationMenuItems";

        // main content page
        public const string ParamMainContent = "MainContentPage";

        // administration menu name
        public const string MenuTitleNameAdmin = "Manage";

        // navigation menu bound parameter (not suffixed)
        public const string ParamNavMenuBound = "Navigation_MenuSelection";

        // ------------------------ To be removed (used by older classes) ------------------------------

        public const string GlobalInstance = "9999";
        public const string DebugInstance = "8888";
        public const string ParamFlag = "ParamFlag";
        public const string SettingsType = "SettingsType";
        public const string ParamActiveInstance = "IntegrationActiveInstance";
        public const string ParamIntegrationKeyName = "IntegrationKeyName";

        public const string ExportFilePrefix = "DataExportPOC_";
        public const string ExportFileType = ".parquet";

        public const string FdxCubeName = "GROUP";
        public const string FdxEntityFilter = "E#KLWWT.Base";
        public const string FdxConsName = "USD";
        public const string FdxViewName = "Periodic";
        public const string FdxScenarioFilter = "S#ACTUAL_CY_BUDRate";
        public const string FdxTimeFilter = "T#2026M1";
        public const string FdxFilter = "Amount <> 0 AND UD5 Not In ('TXM_UnMatched','TXM_Matched')";

    }
}
