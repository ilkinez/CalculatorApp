using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorAppTask
{
    public interface ICalculation
    {
        void Result(double n, double m, string operation);
    }
}
