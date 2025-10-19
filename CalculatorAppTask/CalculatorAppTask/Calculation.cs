using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorAppTask
{
    public class Calculation : ICalculation
    {
        public double Result(double n , double m , string operation)
        {
            switch (operation)
            {
                case "*":
                    return n * m;
                case "+":
                    return n + m;
                case "-":
                    return n - m;
                case "/":
                    if (n != 0)
                        return n / m;
                    else
                        Console.WriteLine("Bolen 0 ola bilmez!");
                    return 0;
                default:
                    Console.WriteLine("Daxil edilen eded duzgun deyil!");
                    return 0;

            }
        }

        void ICalculation.Result(double n, double m, string operation)
        {
            Console.WriteLine($"n:  {n}, m:  {m}, operation: {operation}");
        }

    }
}
