using System;

namespace Lab13_DesignPatterns.Facade
{
    // Subsystem 1
    public class SecuritySystem
    {
        public void DisarmAlarm()
        {
            Console.WriteLine("Security alarm disarmed.");
        }
    }
}
