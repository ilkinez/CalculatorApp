namespace CalculatorAppTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculation calculate = new Calculation();

            Console.WriteLine("n ededini daxil et:");
            double n = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("m ededini daxil et:");
            double m = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Operation-u daxil et:");
            string operation = Console.ReadLine();

            double result = calculate.Result(n, m, operation);
            Console.WriteLine($"Cavab : {result}");
        }
    }
}
