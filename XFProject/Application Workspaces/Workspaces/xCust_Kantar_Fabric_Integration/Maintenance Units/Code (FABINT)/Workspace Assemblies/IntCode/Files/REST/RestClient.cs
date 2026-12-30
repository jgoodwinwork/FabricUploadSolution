#region using directives
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
// additional
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class RestClient
    {
        // Class for managing REST calls
        // Get OAuth2 access token, upload to OneLake, list a OneLake folder

        #region Fields
        private readonly HttpClient _httpClient = new HttpClient();
        private readonly int _maxRetries;
        private readonly int _retryWait;
        private string _accessToken;
        private readonly SimpleLogger _logger;
        #endregion

        #region Constructor
        // Arguments: retries, wait, timeout, logger
        public RestClient(int maxRetries, int retryWait, int timeout, SimpleLogger logger)
        {
            // Must attempt at least once
            if (maxRetries < 1)
                throw new ArgumentOutOfRangeException(nameof(maxRetries), "Must be at least 1.");

            // Wait and timeout cannot be negative
            if (retryWait < 0)
                throw new ArgumentOutOfRangeException(nameof(retryWait), "Cannot be negative.");

            if (timeout < 1)
                throw new ArgumentOutOfRangeException(nameof(timeout), "Must be at least 1 minute.");

            // Number of retries and wait time
            _maxRetries = maxRetries;
            _retryWait = retryWait;

            // Timeout in minutes
            _httpClient.Timeout = TimeSpan.FromMinutes(timeout);

            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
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

            // make post and get response
            string result = SendRequest("Get access token", () => new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new FormUrlEncodedContent(paramDict)
            });

            try
            {
                // validate returned text which should be JSON and contain the access token
                using var doc = JsonDocument.Parse(result);

                if (!doc.RootElement.TryGetProperty("access_token", out var tokenElement))
                    throw new Exception("JSON from API call does not contain access_token.");

                _accessToken = tokenElement.GetString();

                _logger.AppendToLogger("JSON contains access token");
            }
            catch (JsonException)
            {
                throw new Exception("There was a problem parsing the data returned from token URL. " +
                    $"Valid JSON was not returned:{Environment.NewLine}{result}");
            }
        }
        #endregion

        #region Check OneLake Folder Exists
        // OneLake creates a missing folder on upload, so check it first
        public void CheckFolderExists(string url)
        {
            try
            {
                SendRequest("Check folder", () => CreateUploadRequest(HttpMethod.Head, url.TrimEnd('/')));
            }
            catch (RestClientException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                throw new DirectoryNotFoundException(string.Format(LogMessages.FolderNotFound, url));
            }
        }
        #endregion

        #region List OneLake Folder
        // returns the JSON for each page of results, sub folders are not searched
        public List<string> ListFolder(string url)
        {
            // first part of the path is the workspace, the rest is the folder
            var folderUri = new Uri(url);
            string[] pathParts = folderUri.AbsolutePath.Trim('/').Split('/', 2);

            if (pathParts.Length < 2)
                throw new ArgumentException($"URL must contain a workspace and a folder: {url}", nameof(url));

            string directory = Uri.EscapeDataString(Uri.UnescapeDataString(pathParts[1]));
            string listUrl = $"{folderUri.GetLeftPart(UriPartial.Authority)}/{pathParts[0]}?resource=filesystem&recursive=false&directory={directory}";

            var pages = new List<string>();
            string continuation = null;

            try
            {
                do
                {
                    // include token to get the next page
                    string pageUrl = string.IsNullOrEmpty(continuation)
                        ? listUrl : $"{listUrl}&continuation={Uri.EscapeDataString(continuation)}";

                    // token is returned in the header if there are more results
                    pages.Add(SendRequest("List folder", () => CreateUploadRequest(HttpMethod.Get, pageUrl),
                        response => continuation = response.Headers.TryGetValues("x-ms-continuation", out var values) ? values.FirstOrDefault() : null));

                } while (!string.IsNullOrEmpty(continuation));
            }
            catch (RestClientException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                throw new DirectoryNotFoundException(string.Format(LogMessages.FolderNotFound, url));
            }

            return pages;
        }
        #endregion

        #region Upload Stream To OneLake
        // the caller closes the stream
        public void UploadStream(Stream stream, string url)
        {
            // length is needed to commit the file, and a retry has to go back to the start
            if (!stream.CanSeek)
                throw new ArgumentException("Stream must support seeking.", nameof(stream));

            // create file
            SendRequest("Create file", () => CreateUploadRequest(HttpMethod.Put, url + "?resource=file"));

            // send content
            SendRequest("Append content", () =>
            {
                // back to the start for each attempt
                stream.Position = 0;

                var content = new StreamContent(stream);
                content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

                var request = CreateUploadRequest(HttpMethod.Patch, url + "?action=append&position=0");
                request.Content = content;

                return request;
            });

            // flush to commit file
            SendRequest("Flush file", () => CreateUploadRequest(HttpMethod.Patch, url + "?action=flush&position=" + stream.Length));
        }

        // create request with bearer token
        private HttpRequestMessage CreateUploadRequest(HttpMethod method, string url)
        {
            var request = new HttpRequestMessage(method, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);

            return request;
        }
        #endregion

        #region Send Request With Retries
        // a request cannot be sent twice, so it is created again for each attempt
        // readResponse is optional, to read the headers of a successful call
        private string SendRequest(string action, Func<HttpRequestMessage> createRequest, Action<HttpResponseMessage> readResponse = null)
        {
            for (int attempt = 1; attempt <= _maxRetries; attempt++)
            {
                _logger.AppendToLogger($"{action}. Attempt {attempt} calling REST API");

                // not disposed, this would close the stream being uploaded before a retry
                var request = createRequest();

                HttpResponseMessage response;

                try
                {
                    // Make request and get result
                    response = _httpClient.SendAsync(request).GetAwaiter().GetResult();
                }
                catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
                {
                    // Timeout or connection failure, fail on last attempt
                    if (attempt == _maxRetries)
                        throw;

                    _logger.AppendToLogger($"Retryable failure. Error: {ex.GetBaseException().Message}");
                    _logger.AppendToLogger($"Waiting {_retryWait} seconds before next retry");

                    Thread.Sleep(TimeSpan.FromSeconds(_retryWait));
                    continue;
                }

                using (response)
                {
                    int status = (int)response.StatusCode;
                    string body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                    // Return content if valid status code
                    if (response.IsSuccessStatusCode)
                    {
                        _logger.AppendToLogger($"{action}. Call successful");

                        readResponse?.Invoke(response);

                        return body;
                    }

                    // Non-retryable failure or last attempt
                    if (!SolutionSettings.RetryCodes.Contains(status) || attempt == _maxRetries)
                    {
                        throw new RestClientException(
                            status,
                            body,
                            $"{action} failed. Attempt: {attempt} Status Code: {status} Reason: {response.ReasonPhrase}");
                    }

                    // Retryable failure
                    _logger.AppendToLogger($"Retryable failure. Status Code: {status} Reason: {response.ReasonPhrase}");
                    _logger.AppendToLogger($"Waiting {_retryWait} seconds before next retry");

                    Thread.Sleep(TimeSpan.FromSeconds(_retryWait));
                }
            }

            throw new HttpRequestException("All attempts to call REST API failed");
        }
        #endregion

    }
}
