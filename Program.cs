using System;
using System.Transactions;
namespace Calculator
{
    internal class Program
    {

        static void Main(string[] args)
        {

            clsCalculaterScreen.Screen();

            Console.Write("Choose an operation: ");
            int Mode = Convert.ToInt32(Console.ReadLine());

            clsCalculater calculater1 =new clsCalculater();
            Console.WriteLine("\n\n");

            Console.Write("enter Number 1: ");
            double Num1 = Convert.ToDouble(Console.ReadLine());


            Console.Write("enter Number 2: ");
            double Num2 = Convert.ToDouble(Console.ReadLine());

            if (calculater1.Calculate(Num1, Num2, Mode))



            Console.ReadKey();
        }
    }
}
