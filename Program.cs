using System;
using System.Transactions;
namespace Calculator
{
    internal class Program
    {

        public void Main(string[] args)
        {

            clsCalculaterScreen.Screen();

           
            int Mode = WriteIntegareNumber("Choose an operation: ");

            clsCalculater calculater1 =new clsCalculater();

            Console.WriteLine("\n\n");

          
            double Num1 = WriteDoubleNumber("enter Number 1: ");

            double Num2 = WriteDoubleNumber("enter Number 2: ");

            if (calculater1.Calculate(Num1, Num2, Mode))



            Console.ReadKey();
        }

        public double WriteDoubleNumber(string Message)
        {
            Console.Write(Message);
            double Num = Convert.ToDouble(Console.ReadLine()); ;
            return Num;
        }
        public int WriteIntegareNumber(string Message)
        {
            Console.Write(Message);
            int Num = Convert.ToInt32(Console.ReadLine()); ;
            return Num;
        }

       /* public void calculater()
        {

        }*/
    }
}
