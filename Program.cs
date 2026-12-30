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
            double Num;

            Console.Write(Message);

            while (!double.TryParse(Console.ReadLine(), out Num))
            {
                Console.WriteLine("Invalid input! Please enter a valid number.");
                Console.Write(Message);
            }

            return Num;
        }
        public static int WriteIntegareNumber(string Message)
        {
            int Num = 0;
           
            do
            {   Console.Write(Message);
                Num = Convert.ToInt32(Console.ReadLine()); ;
            } while (Num < 1 || Num > 4);
             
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
