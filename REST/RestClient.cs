#region using directives
using Microsoft.CSharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Linq;
// additional
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
	public class RestClient
	{
		// Class for managing REST calls
		// Get OAuth2 access token, Get request
		
		#region Fields
		private readonly HttpClient _httpClient = new HttpClient();
		private readonly int _maxRetries;
		private readonly int _retryWait;
		private string _accessToken;
		private readonly SimpleLogger _logger;
		#endregion
		
		#region Constructor
		// Arguments: full URL, host, username, password, api key name and value, retries and wait
		public RestClient(int maxRetries, int retryWait, int timeout, SimpleLogger logger)
		{
		    // Set Number of retries and wait time
		    _maxRetries = maxRetries;
		    _retryWait = retryWait;
		
		    // Set timeout in minutes
		    _httpClient.Timeout = TimeSpan.FromMinutes(timeout);
		
		   	_logger = logger; // set logger
		}
		#endregion		

		#region Get Access Token
		public void GetAccessToken(string url, string clientId, string clientSecret, string grantType, string scope = null)
		{
			// Oauth2 params
			var paramDict = new Dictionary<string, string>
		    {
		        { "grant_type", grantType },
		        { "client_id", clientId },
		        { "client_secret", clientSecret }
		    };

			// if scope included add
			if (!string.IsNullOrEmpty(scope)) paramDict["scope"] = scope;
		
		    for (int attempt = 1; attempt <= _maxRetries; attempt++) // retry attempt
		    {
	           _logger.AppendToLogger($"Attempt {attempt} calling REST API");
	
	            // recreate encoded content, cannot be reused
	            using var formEncode = new FormUrlEncodedContent(paramDict);
	
				// make post and get response
                using (var response = _httpClient.PostAsync(new Uri(url), formEncode).GetAwaiter().GetResult())
                {					
	
		            if (response.IsSuccessStatusCode) // check returned status code
		            {
						// ge text from response
		                var result = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
		
		               _logger.AppendToLogger("Successfully called REST API. Validating response");
		
		                try
		                {
							// validate returned text which should be JSON and contain the access token
							
		                    using var doc = JsonDocument.Parse(result);
		                    var root = doc.RootElement;
		
		                    if (root.TryGetProperty("access_token", out var tokenElement))
		                    {
								Console.WriteLine("Token retrieved: " + tokenElement.GetString());
		                        _logger.AppendToLogger("JSON contains access token");
		                        _accessToken = tokenElement.GetString();
		                        return;
		                    }
		
		                    //_logger.AppendToLogger($"JSON returned: {result}");
		                    throw new Exception("JSON from API call does not contain access_token.");
		                }
		                catch (JsonException)
		                {
		                    throw new Exception("There was a problem parsing the data returned from token URL." +
								$"Valid JSON was not returned:{Environment.NewLine}{result}");
		                }
		            }
		
		            // non success status code
		            int statusCode = (int)response.StatusCode;
		
					// check if status code in retry list
		            if (!SolutionSettings.RetryCodes.Contains(statusCode))
		            {
						// not in list, throw error
		                throw new Exception($"Call to REST API to obtain access token failed. Status Code: {statusCode} Reason: {response.ReasonPhrase}");
		            }
		
		            _logger.AppendToLogger($"Retryable status code {statusCode}. Retrying");
		
		            if (attempt < _maxRetries) // wait for next attempt
		            {
		                //_logger.AppendToLogger($"Waiting {_retryWait} seconds before next retry");
		                Thread.Sleep(TimeSpan.FromSeconds(_retryWait));
		            }
				}
	    	}
			throw new HttpRequestException("All attempts to call REST API failed");
		}
        #endregion

        #region stream upload file to fabric
        public void UploadFileStream(string filePath, string baseUrl)
        {
			// add bearer token
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);

            // create file url
            var createUrl = baseUrl + "?resource=file";

			// create file
            var createResp = _httpClient.PutAsync(createUrl, null)
                .GetAwaiter().GetResult();

			// check response code
            if (!createResp.IsSuccessStatusCode)
                throw new Exception("Create failed: " + createResp.Content.ReadAsStringAsync().GetAwaiter().GetResult());

            // stream content
            using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            using (var content = new StreamContent(fs))
            {
				// url to append content
                var appendUrl = baseUrl + "?action=append&position=0";

				// set stream content
                content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

				// create request message with url and content type, PATCH method
                var appendReq = new HttpRequestMessage(HttpMethod.Patch, appendUrl)
                {
                    Content = content
                };

				// send file
                var appendResp = _httpClient.SendAsync(appendReq, HttpCompletionOption.ResponseHeadersRead)
                    .GetAwaiter().GetResult();

				// check status
                if (!appendResp.IsSuccessStatusCode)
                    throw new Exception("Append failed: " + appendResp.Content.ReadAsStringAsync().GetAwaiter().GetResult());


				// flush url to commit file
                var flushUrl = baseUrl + "?action=flush&position=" + fs.Length;

				// create request message with flush url, PATCH method
                var flushReq = new HttpRequestMessage(HttpMethod.Patch, flushUrl);

				// send to commit
                var flushResp = _httpClient.SendAsync(flushReq).GetAwaiter().GetResult();

				// check response code
                if (!flushResp.IsSuccessStatusCode)
                    throw new Exception("Flush failed: " + flushResp.Content.ReadAsStringAsync().GetAwaiter().GetResult());
                }
        }
        #endregion

    }
}