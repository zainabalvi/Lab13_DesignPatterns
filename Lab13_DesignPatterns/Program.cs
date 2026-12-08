using Lab13_DesignPatterns.Facade;
using Lab13_DesignPatterns.Singleton;

namespace Lab13_DesignPatterns
{
    class Program
    {
        static void Main()
        {
            // Pattern 1: Singleton
            SingletonDemo.Run();

            // Pattern 2: Facade
            FacadeDemo.Run();

            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
    }
}
