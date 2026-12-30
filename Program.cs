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
       int Num;

     do
        {
         Console.Write(Message);

         if (!int.TryParse(Console.ReadLine(), out Num))
         {
            Console.WriteLine("Invalid input! Please enter a number.");
            Num = 0;
            continue;
         }

         if (Num < 1 || Num > 4)
         {
            Console.WriteLine("Please choose a number between 1 and 4.");
         }
  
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
                Console.WriteLine("Do you want to use Calculator again? Y/N");

                string anser = Console.ReadLine().ToUpper();

                if (anser == "Y")
                {
                    Console.Clear();
                    calculater();
                }
                else
                {
                    Console.WriteLine("Thank you for using Calculator!");
                }
            }
            else
            {
                Console.WriteLine("The input is not right.");
            }


        }
    }
}
