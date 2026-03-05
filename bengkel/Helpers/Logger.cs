namespace bengkel.Helpers
{
    public static class Logger
    {
        private static readonly string LogDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
        private static readonly object LockObject = new object();

        static Logger()
        {
            if (!Directory.Exists(LogDirectory))
            {
                Directory.CreateDirectory(LogDirectory);
            }
        }

        private static string GetLogFileName()
        {
            return Path.Combine(LogDirectory, $"log_{DateTime.Now:yyyyMMdd}.txt");
        }

        public static void LogInfo(string message)
        {
            WriteLog("INFO", message);
        }

        public static void LogError(string message, Exception? ex = null)
        {
            string errorMessage = ex != null ? $"{message}\n{ex.Message}\n{ex.StackTrace}" : message;
            WriteLog("ERROR", errorMessage);
        }

        public static void LogWarning(string message)
        {
            WriteLog("WARNING", message);
        }

        private static void WriteLog(string level, string message)
        {
            lock (LockObject)
            {
                try
                {
                    string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
                    File.AppendAllText(GetLogFileName(), logEntry + Environment.NewLine);
                }
                catch
                {
                    // Suppress logging errors
                }
            }
        }
    }
}
