using System;
using System.Collections.Generic;
using System.Text;

namespace FawryTask
{
    public interface IEngine
    {
        void Increase();
        void Decrease();
        void SetCarSpeed(int speed);
    }
}
