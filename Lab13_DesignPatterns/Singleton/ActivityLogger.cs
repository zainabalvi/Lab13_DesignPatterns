using System;
using System.Collections.Generic;

namespace Lab13_DesignPatterns.Singleton
{
    // Singleton Design Pattern (Creational)
    // One shared logger collects messages from the whole application.
    public class ActivityLogger
    {
        // 1. Static instance - shared by the whole class
        private static ActivityLogger? instance;

        // Lock object keeps the Singleton safe when multiple threads call GetInstance()
        private static readonly object padlock = new object();

        private readonly List<string> logs = new List<string>();

        // 2. Private constructor - "new ActivityLogger()" is not possible outside this class
        private ActivityLogger()
        {
            Console.WriteLine("Logger started.");
        }

        // 3. Public static method - global access point to the single instance
        public static ActivityLogger GetInstance()
        {
            lock (padlock)
            {
                if (instance == null)
                {
                    instance = new ActivityLogger();
                }
                return instance;
            }
        }

        public void Log(string source, string message)
        {
            logs.Add($"[{source}] {message}");
        }

        public void ShowLogs()
        {
            Console.WriteLine($"Total log entries: {logs.Count}");
            foreach (string entry in logs)
            {
                Console.WriteLine(entry);
            }
        }
    }
}
