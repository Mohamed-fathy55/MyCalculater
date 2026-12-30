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
            double number;

            Console.Write(Message);

            while (!double.TryParse(Console.ReadLine(), out number))
            {
                Console.WriteLine("Invalid input! Please enter a valid number again.");
                Console.Write(Message);
            }

            return number;
        }
        public static int WriteIntegareNumber(string Message)
        {
            int number = 0;
           
            do
            {   Console.Write(Message);
                number = Convert.ToInt32(Console.ReadLine()); ;
            } while (number < 1 || number > 4);
             
            return number;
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
