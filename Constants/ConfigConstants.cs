namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class ConfigConstants
    {
        // configuration constants relating to dynamic grid

        // constant values will be used in dynamic grid
        // and when referencing them

        // OAuth and OneLake connection
        public const string OAuthTokenUrl = "OAUTH_TOKEN_URL";
        public const string OAuthClientId = "OAUTH_CLIENT_ID";
        public const string OAuthClientSecret = "OAUTH_CLIENT_SECRET";
        public const string OAuthScope = "OAUTH_SCOPE";
        public const string OAuthGrantType = "OAUTH_GRANT_TYPE";
        public const string DataUrl = "DATA_URL";

        #region required API keys
        public static readonly string[] ApiRequiredKeys =
        {
            OAuthTokenUrl, OAuthClientId, OAuthClientSecret,
            OAuthScope, OAuthGrantType, DataUrl
        };
        #endregion

        #region secret keys in key vault
        public static readonly string[] SecretKeys =
        {
            OAuthClientSecret
        };
        #endregion

        // debug process in grid
        public const string DebugFileUpload = "DEBUG_PROCESS_FILE_UPLOAD";
        public const string DebugDataExport = "DEBUG_PROCESS_DATA_EXPORT";

        // data extract (FDX)
        public const string FdxCube = "FDX_CUBE";
        public const string FdxEntityFilter = "FDX_ENTITY_FILTER";
        public const string FdxConsMember = "FDX_CONS_MEMBER";
        public const string FdxViewMember = "FDX_VIEW_MEMBER";
        public const string FdxDataFilter = "FDX_DATA_FILTER";

        #region required data extract keys
        public static readonly string[] FdxRequiredKeys =
        {
            FdxCube, FdxEntityFilter, FdxConsMember,
            FdxViewMember, FdxDataFilter
        };
        #endregion

        #region keys that will be true/false in the configuration grid
        public static readonly string[] BooleanKeys =
        {
            DebugFileUpload, DebugDataExport
        };
        #endregion

    }
}
