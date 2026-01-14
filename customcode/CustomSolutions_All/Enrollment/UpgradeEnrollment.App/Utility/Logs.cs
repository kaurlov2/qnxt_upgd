using System;

namespace UpgradeEnrollment.App.Utility
{
    public static class Logs
    {
        public static void Info(string msg) => Console.WriteLine($"[INFO] {msg}");
        public static void Error(string msg) => Console.WriteLine($"[ERROR] {msg}");
    }
}
