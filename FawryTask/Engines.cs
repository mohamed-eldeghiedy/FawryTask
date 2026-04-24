using System;
using System.Collections.Generic;
using System.Text;

namespace FawryTask
{
    public class GasolineEngine : IEngine
    {
        public void Increase() { }
        public void Decrease() { }

        public void SetCarSpeed(int speed)
        {
            Console.WriteLine($"Gasoline Engine running at speed {speed}");
        }
    }


    public class ElectronicEngine : IEngine
    {
        public void Increase() { }
        public void Decrease() { }

        public void SetCarSpeed(int speed)
        {
            Console.WriteLine($"Electronic Engine running at speed {speed}");
        }
    }


    public class MixedHybridEngine : IEngine
    {
        private readonly GasolineEngine gasEngine = new GasolineEngine();
        private readonly ElectronicEngine electricEngine = new ElectronicEngine();

        public void Increase() { }
        public void Decrease() { }

        public void SetCarSpeed(int speed)
        {
            if (speed < 50)
                electricEngine.SetCarSpeed(speed);
            else
                gasEngine.SetCarSpeed(speed);
        }
    }

}
