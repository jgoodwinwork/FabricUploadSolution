#region using directives
using System;
using OneStream.Shared.Common;
using OneStream.Shared.Database;
using OneStream.Shared.Wcf;
using System.Text;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    // Simple logger to add log entries and write to OneStream log
    public class SimpleLogger
    {
        #region Properties/Fields

        private readonly SessionInfo _si;
        private StringBuilder Logger { get; set; }
        public string RuleName { get; set; } = string.Empty;
        public string ProcessName { get; set; }
        public int LogType { get; set; } = (int)LogLevels.NoLog; // Default, no log added unless fatal exception
        public bool IncTimestamp { get; set; } = false;
        public string LineDivider { get; set; } = "-----------------------------------------------";

        public enum LogLevels
        {
            NoLog = 1,
            Debug = 2,
            Fatal = 3
        }
        #endregion

        #region Constructors

        // Constructor
        public SimpleLogger()
        {

            _si = new SessionInfo(); // Assign session info
            Logger = new StringBuilder(); // Initialize log entries
            IncTimestamp = true; // include timestamp
            LogType = (int)LogLevels.NoLog; // Default no log
            ProcessName = string.Empty;

        }

        // Constructor
        public SimpleLogger(bool isDebug)
        {
            _si = new SessionInfo(); // Assign session info
            if (isDebug)
                LogType = (int)LogLevels.Debug; // Set if Debug
            Logger = new StringBuilder(); // Initialize log entries
            ProcessName = string.Empty;
        }

        // Constructor
        public SimpleLogger(SessionInfo si, bool isDebug, string procType, bool incTimestamp)
        {
            _si = si; // Assign session info
            if (isDebug)
                LogType = (int)LogLevels.Debug; // Set if Debug
            Logger = new StringBuilder(); // Initialize log entries
            ProcessName = procType; // Process name
            IncTimestamp = incTimestamp;
        }

        #endregion

        #region Logger Helpers
        /// <summary>
        ///  Append line to logger
        ///  </summary>
        /// <param name="msg">Log message</param>
        public void AppendToLogger(string msg)
        {

            string timestamp = string.Empty;
            if (IncTimestamp)
                timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss > ");

            Logger.AppendLine($"{timestamp}{msg}");
        }

        /// <summary>
        /// Append line to logger with update DM task activity
        /// </summary>
        /// <param name="msg">The message to log</param>
        /// <param name="extArgs">Extender arguments</param>
        /// <param name="perComplete">Percent complete </param>
        public void AppendToLoggerWithDM(string msg, ExtenderArgs args, decimal perComplete)
        {

            // append to logger
            AppendToLogger(msg);

            // update DM task activity
            BRApi.TaskActivity.UpdateRunningTaskActivityAndCheckIfCanceled(_si, args, msg, perComplete);

        }

        /// <summary>
        ///  Append to process name
        /// </summary>
        /// <param name="msg">message to append to process name</param>
        public void AppendToProcessName(string msg)
        {

            ProcessName = $"{ProcessName}{msg}";

        }

        /// <summary>
        /// Write log entries to OneStream log
        /// </summary>
        public void WriteToLog()
        {
            if (LogType != (int)LogLevels.NoLog)
            {

                // Get current log type as string
                string curLogType = Enum.GetName(typeof(LogLevels), LogType)?.ToUpper() ?? string.Empty;

                if (DetailedLoggingEnabled()) // Check if detailed logging enabled
                {

                    // Write to log
                    BRApi.ErrorLog.LogMessage(_si, $"{curLogType} Logger: Process: {ProcessName}, Rule: {RuleName}", Logger.ToString());
                }

                else
                {

                    // Write to log
                    BRApi.ErrorLog.LogMessage(_si, $"{curLogType} Logger > Process: {ProcessName}, Rule: {RuleName}" + Environment.NewLine + Logger.ToString());

                }

            }
        }

        /// <summary>
        /// Returns log entries as string
        /// </summary>
        public string GetLog()
        {

            return Logger.ToString();

        }

        // Is Detailed Logging Enabled
        public bool DetailedLoggingEnabled()
        {

            return AppServerConfig.GetSettings(_si).EnvironmentSettings?.UseDetailedErrorLogging ?? false;

        }

        // set to debug if true
        public void SetDebug(bool isDebug)
        {
            if (isDebug) LogType = (int)LogLevels.Debug;
        }

        // set fatal
        public void SetFatal()
        {
            LogType = (int)LogLevels.Fatal;
        }

        // log fatal exception
        public void LogFatal(Exception ex)
        {
            SetFatal(); // Set logger as fatal

            // add exception to log
            var logMessage = string.IsNullOrWhiteSpace(ex.Message)
                ? $"{ProcessName} process failed"
                : $"{ex.Message}{Environment.NewLine}{ProcessName} process failed";

            AppendToLogger(logMessage);
        }

        #endregion

    }
}
