#region using directives
using OneStream.Shared.Common;
using System;
using System.Collections.Generic;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class XFBRController
    {

        #region fields/properties
        private readonly SessionInfo si;
        #endregion

        #region constructor
        public XFBRController(SessionInfo si)
        {
            this.si = si;
        }
        #endregion

        #region get OneLake folder
        public string GetOneLakeFolder(Guid workspaceId)
        {
            // connection settings are held in the file upload instance
            Dictionary<string, string> config = IntegrationConfig.GetConfigurationByInstance(
                si, workspaceId, (int)ProcessType.FileUpload, new[] { ConfigConstants.DataUrl });

            // get OneLake folder
            return config[ConfigConstants.DataUrl];
        }
        #endregion

    }
}