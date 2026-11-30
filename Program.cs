using System.Runtime.InteropServices;

namespace TASK_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("please enter the number of small carpets");
            int x = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("please enter the number of large carpets");
            int y = Convert.ToInt32(Console.ReadLine());
            double z = ((x * 25) + (y * 35));
            double m = z * 0.06;
            Console.WriteLine($"ur final estimate after tax = {m + z}\nThis estimate is valid for 30 days");
            int X = 10;
            int Y = 20;
            Console.WriteLine($"Equation: {X} + {Y} = {X + Y:C}");


            //double m = 2212.4411;
            //double b = 123.154322;
            //Console.WriteLine($"{m*b:N3}");

        }
    }
}
