using System.Diagnostics;

namespace UiTests.Common.Utils
{
    public static class PollingUtils
    {
        public static bool WaitUntil<T>(Func<T> getResult, Func<T, bool> isResultAccepted, int timeoutMs, int intervalMs = 0)
        {
            var sw = Stopwatch.StartNew();

            if (intervalMs > timeoutMs)
            {
                intervalMs = 0;
            }

            do
            {
                var sw2 = Stopwatch.StartNew();

                var result = getResult();
                if (isResultAccepted(result))
                {
                    return true;
                }

                sw2.Stop();

                int sw2ElapsedMiliseconds = (int)sw2.ElapsedMilliseconds;

                Thread.Sleep(intervalMs - ((sw2ElapsedMiliseconds < intervalMs) ? sw2ElapsedMiliseconds : intervalMs));
            }
            while ((intervalMs != 0) && (sw.ElapsedMilliseconds <= timeoutMs));

            sw.Stop();
            return false;
        }
    }
}
