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
using OneStreamWorkspacesApi;
using OneStreamWorkspacesApi.V800;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
	public class ConfigConstants
	{
        // Constants relating to API 

        // constant values will be used in dynamic grid
        // and when referencing them

        public const string OAuthTokenUrl = "OAUTH_TOKEN_URL";
        public const string OAuthClientId = "OAUTH_CLIENT_ID";
        public const string OAuthClientSecret = "OAUTH_CLIENT_SECRET";
        public const string OAuthScope = "OAUTH_SCOPE";
        public const string OAuthGrantType = "OAUTH_GRANT_TYPE";
        public const string DataUrl = "DATA_URL";

        #region API required keys
        // required keys which will be used in validation
        public static readonly string[] ApiRequiredKeys =
        {
	        OAuthTokenUrl,
	        OAuthClientId,
	        OAuthClientSecret,
	        OAuthScope,
	        OAuthGrantType,
	        DataUrl
    	};
        #endregion

        #region secret keys in key vault
        public static readonly string[] SecretKeys =
        {
            OAuthClientSecret
        };
        #endregion


        // debug file upload
        public const string DebugFileUpload = "DEBUG_PROCESS_FILE_UPLOAD";
    }
}
