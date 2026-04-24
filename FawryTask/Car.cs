using System;
using System.Collections.Generic;
using System.Text;

namespace FawryTask
{
    public class Car
    {
        private IEngine engine;
        private int speed = 0;

        public Car(IEngine engine)
        {
            this.engine = engine;
        }

        public void SetEngine(IEngine newEngine)
        {
            engine = newEngine;
            Console.WriteLine("Engine replaced");
        }

        public void Start()
        {
            speed = 0;
            engine.SetCarSpeed(speed);
            Console.WriteLine("Car started");
        }

        public void Stop()
        {
            speed = 0;
            engine.SetCarSpeed(speed);
            Console.WriteLine("Car stopped");
        }

        public void Accelerate()
        {
            if (speed < 200)
            {
                speed += 20;
                engine.SetCarSpeed(speed);
                Console.WriteLine($"Speed increased to {speed}");
            }
        }

        public void Brake()
        {
            if (speed > 0)
            {
                speed -= 20;
                engine.SetCarSpeed(speed);
                Console.WriteLine($"Speed decreased to {speed}");
            }
        }
    }




    public static class CarFactory
    {
        public static Car CreateCar(string engineType)
        {
            return engineType switch
            {
                "gas" => new Car(new GasolineEngine()),
                "electric" => new Car(new ElectronicEngine()),
                "hybrid" => new Car(new MixedHybridEngine()),
                _ => throw new ArgumentException("Invalid engine type")
            };
        }
    }

}
