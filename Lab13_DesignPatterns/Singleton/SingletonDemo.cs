using System;

namespace Lab13_DesignPatterns.Singleton
{
    public static class SingletonDemo
    {
        public static void Run()
        {
            Console.WriteLine("========== SINGLETON DESIGN PATTERN ==========");

            // Login module gets the logger
            ActivityLogger loginLogger = ActivityLogger.GetInstance();
            loginLogger.Log("Login", "User signed in.");

            // Payment module gets the logger too
            ActivityLogger paymentLogger = ActivityLogger.GetInstance();
            paymentLogger.Log("Payment", "Payment completed.");

            // Both modules wrote into the same logger, so one list shows everything
            loginLogger.ShowLogs();

            Console.WriteLine("Are both references the same object? " + ReferenceEquals(loginLogger, paymentLogger));
            Console.WriteLine();
        }
    }
}
