using FawryTask;

class Program
{
    static void Main()
    {
        Console.WriteLine(" Gasoline Car ");
        var gasCar = CarFactory.CreateCar("gas");
        gasCar.Start();
        gasCar.Accelerate();
        gasCar.Brake();
        gasCar.Stop();

        Console.WriteLine("\n Electronic Car ");
        var electricCar = CarFactory.CreateCar("electric");
        electricCar.Start();
        electricCar.Accelerate();
        electricCar.Stop();

        Console.WriteLine("\n Hybrid Car ");
        var hybridCar = CarFactory.CreateCar("hybrid");
        hybridCar.Start();
        hybridCar.Accelerate(); // Electric
        hybridCar.Accelerate(); // Electric
        hybridCar.Accelerate(); // Gas
        hybridCar.Stop();

        Console.WriteLine("\n Replace Engine ");
        hybridCar.SetEngine(new GasolineEngine());
        hybridCar.Start();
        hybridCar.Accelerate();
        hybridCar.Stop();
    }
}