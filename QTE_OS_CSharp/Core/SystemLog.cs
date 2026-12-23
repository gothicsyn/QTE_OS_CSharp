
using System;
using System.IO;

namespace QTE_OS.Core
{
    public static class SystemLog
    {
        private static readonly string LogDirectory =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "QTE_OS",
                "Logs");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "system.log");

        // INITIALISE THE SYSTEM LOG

        public static void Initialize()
        {
            try
            {
                Directory.CreateDirectory(LogDirectory);

                Write("SYSTEM", "QTE/OS SESSION INITIALISED.");
            }
            catch
            {
                // Logging failure must not prevent system startup.
            }
        }

        // WRITE AN ENTRY TO THE SYSTEM LOG

        public static void Write(string category, string message)
        {
            try
            {
                Directory.CreateDirectory(LogDirectory);

                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                message = message
                    .Replace("\r", " ")
                    .Replace("\n", " ");

                string entry =
                    $"[{timestamp}] [{category.ToUpper()}] {message}";

                File.AppendAllText(
                    LogFile,
                    entry + Environment.NewLine);
            }
            catch
            {
                // Logging failure must not crash QTE/OS.
            }
        }
    }
}
