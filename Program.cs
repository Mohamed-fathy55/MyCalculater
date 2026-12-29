using System;
using System.Transactions;
namespace Calculator
{
    internal class Program
    {

        public static void Main(string[] args)
        {
           calculater();
            Console.ReadKey();
        }

        public static double WriteDoubleNumber(string Message)
        {
            Console.Write(Message);
            double Num = Convert.ToDouble(Console.ReadLine()); ;
            return Num;
        }
        public static int WriteIntegareNumber(string Message)
        {
            Console.Write(Message);
            int Num = Convert.ToInt32(Console.ReadLine()); ;
            return Num;
        }

       public static void calculater()
        {
          clsCalculaterScreen.Screen();
        clsCalculater calculater1 =new clsCalculater();
           
          int Mode = WriteIntegareNumber("Choose an operation: ");
           Console.WriteLine("\n\n");

           
            double Num1 = WriteDoubleNumber("enter Number 1: ");

            double Num2 = WriteDoubleNumber("enter Number 2: ");

            if (calculater1.Calculate(Num1, Num2, Mode))
            {
                return;
            }
            else
            {
                Console.WriteLine("the enter is not right ..");
            }

           
        }
    }
}
