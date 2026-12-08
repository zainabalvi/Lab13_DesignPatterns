using System;

namespace Lab13_DesignPatterns.Facade
{
    // Subsystem 3
    public class AirConditioner
    {
        public void SetTemperature(int degrees)
        {
            Console.WriteLine($"Air conditioner set to {degrees} degrees.");
        }
    }
}
