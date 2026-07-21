namespace WavePoApiSln.HelperClasses
{
    public static class ApiFileLogger
    {
        private static readonly object _lock = new object();

        public static void Log(string text)
        {
            var logDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ApiLogs");

            if (!Directory.Exists(logDir))
                Directory.CreateDirectory(logDir);

            var filePath = Path.Combine(
                logDir,
                $"TaisysApi_{DateTime.Now:yyyyMMdd}.log");

            lock (_lock)
            {
                File.AppendAllText(
                    filePath,
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} | {text}{Environment.NewLine}");
            }
        }
    }
}
