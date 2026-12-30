namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class LogMessages
    {

        // Class for common messages that written to output fatal/debug logs

        // general
        public static readonly string ProcessStarted = "Process Started (log entries in UTC)";
        public static readonly string ProcessComplete = "Process completed";
        public static readonly string ValidateParams = "Validating supplied parameters";
        public static readonly string ParameterMissing = "Parameter '{0}' was not supplied from Task Scheduler/Data Management";
        public static readonly string GetSecret = "Retrieving {0} Secret from CAT (key vault). SecretName: {1}";
        public static readonly string SecretRetrieved = "Secret Retrieved";
        public static readonly string SuppliedParameter = "Supplied parameter {0}: {1}";
        public static readonly string FileNotFound = "File '{0}' not found";
        public static readonly string GetApiConfig = "Retrieving and validating API configuration";
        public static readonly string ConvertToParquet = "Converting data to parquet";
        public static readonly string CreateExportFile = "Creating data export file: {0}";

        // auth
        public static readonly string GetAccessToken = "Retrieving access token.{0}URL: {1}";
        public static readonly string RetrievedAccessToken = "Access token retrieved";

        // rest
        public static readonly string FileToUpload = "File '{0}' will be uploaded";
        public static readonly string UploadingFile = "Uploading file: {0}";
        public static readonly string FileUploaded = "File has been uploaded";
        public static readonly string FolderNotFound = "OneLake folder not found. Check DATA_URL in the configuration: {0}";
        public static readonly string FabricUrl = "Fabric URL: {0}";
        public static readonly string ListingFolder = "Listing files in OneLake folder: {0}";
        public static readonly string FilesFound = "{0} files found";
        public static readonly string ResponseBody = "Response body: {0}";

        // FDX
        public const string GetFdxConfig = "Retrieving and validating data extract configuration";
        public const string ExportRoute = "Data extract will be uploaded from: {0}"; // file or memory
        public const string LogFdxDetails = "Executing FDX Data Unit function with:\nCube: {0}\nEntity Filter: {1}\nCons: {2}\nScenario Filter: {3}\nTime Filter: {4}\nView: {5}\nData Filter: {6}";
        public const string LogFdxNoData = "FDX returned no results";
        public const string LogFdxDataRows = "FDX returned {0} rows of data";
    }
}
