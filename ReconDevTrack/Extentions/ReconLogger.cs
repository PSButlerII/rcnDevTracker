
using System.Diagnostics;


namespace ReconDevTrack.Extentions
{
    public class ReconLogger : ILogger
    {
        private readonly string _logFilePath;
        private static readonly object LockObject = new object();

        public ReconLogger()
        {
            // Set the file path of the log file.
            string programDataPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            _logFilePath = Path.Combine(programDataPath, "ReconDevTracker", "Logs", "log.txt");

            // Create Directory C:\ProgramData\ReconDevTracker\Logs if it doesn't already exist
            if (!Directory.Exists(Path.GetDirectoryName(_logFilePath)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_logFilePath));

            }

            // Create the log file if it doesn't already exist.
            if (!File.Exists(_logFilePath))
            {
                using (var file = File.CreateText(_logFilePath))
                {
                    file.WriteLine($"Log file created at {DateTime.Now}.");
                }
            }
        }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull
        {
            throw new NotImplementedException();
        }

        public bool IsEnabled(LogLevel logLevel)
        {

            return true;
        }

        public void Log(string message)
        {
            lock (LockObject)
            {
                using (var fileStream = new FileStream(_logFilePath, FileMode.Append, FileAccess.Write, FileShare.Read))
                using (var writer = new StreamWriter(fileStream))
                {
                    //TODO: Add the log level to the log file.
                    //TODO: Add the eventId to the log file.
                    //TODO: Add the category to the log file (or the loggers name).
                    //TODO: Add the scope to the log file.
                    writer.WriteLine($"[{DateTime.Now}] {message}");
                }
            }
            Trace.WriteLine(message);
        }

        /// <summary>
        /// This method is called when a log is being written. It writes the log to the log file and the trace. The TState
        /// </summary>
        /// <typeparam name="TState"></typeparam>
        /// <param name="logLevel"></param>
        /// <param name="eventId"></param>
        /// <param name="state"></param>
        /// <param name="exception"></param>
        /// <param name="formatter"></param>
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            Log(formatter(state, exception));


        }

        public void LogError(Exception ex)
        {
            Log($"Error: {ex.Message} | Stack Trace: {ex.StackTrace}");
            Trace.WriteLine(ex);
        }
    }


}