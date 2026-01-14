using System;

namespace Upgrade.Provider.Utility
{
    public static class Logs
    {
        public static void Info(string message) => Console.WriteLine("INFO: " + message);
        public static void Error(string message) => Console.WriteLine("ERROR: " + message);
    }
}
