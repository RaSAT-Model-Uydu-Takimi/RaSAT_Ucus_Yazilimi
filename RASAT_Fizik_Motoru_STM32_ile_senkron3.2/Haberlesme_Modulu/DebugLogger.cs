using System;
using System.IO;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public static class DebugLogger
    {
        private static object _lock = new object();
        public static void Log(string msg)
        {
            lock (_lock)
            {
                File.AppendAllText("debug_haberlesme.txt", DateTime.Now.ToString("HH:mm:ss.fff") + " - " + msg + Environment.NewLine);
            }
        }
    }
}
