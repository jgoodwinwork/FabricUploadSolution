#region using directives
using System.Net;
using System.Net.Http;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    // handle exception from the REST API

    public class RestClientException : HttpRequestException
    {
        // error text returned by the API
        public string ResponseBody { get; }

        public RestClientException(int statusCode, string responseBody, string message)
            : base(message, inner: null, statusCode: (HttpStatusCode)statusCode)
        {
            ResponseBody = responseBody;
        }
    }
}