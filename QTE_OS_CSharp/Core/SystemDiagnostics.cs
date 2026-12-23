
using System;
using System.Threading.Tasks;

namespace QTE_OS.Core
{
    public static class SystemDiagnostics
    {
        private static readonly Random Randomiser = new Random();

        public static async Task RunTestAsync(
            string testName,
            Action<int> progressUpdate)
        {
            int progress = 0;

            SystemLog.Write("DIAGNOSTIC",
                testName + " STARTED.");

            while (progress < 100)
            {
                // Generate an unpredictable progress increment.
                int increment = Randomiser.Next(1, 21);

                progress = Math.Min(100, progress + increment);

                // Send the updated percentage to the terminal.
                progressUpdate(progress);

                // Simulate variable processing time.
                int delay = Randomiser.Next(100, 451);

                await Task.Delay(delay);
            }

            SystemLog.Write("DIAGNOSTIC",
                testName + " PASSED.");

        }
    }
}
