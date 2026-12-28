using Microsoft.VisualBasic;
using System;
using System.Runtime.InteropServices;


namespace Calculator
{
    public class clsCalculaterScreen
    {
        public static void Screen()
        {
            Console.WriteLine("======================");
            Console.WriteLine("    Calculator App");
            Console.WriteLine("======================");

            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Subtraction");
            Console.WriteLine("3. Multiplication");
            Console.WriteLine("4. Division");
        }
    }
    public class clsCalculater
    {
        private enum enCalculaterMode
        {
            Addition = 1,
            Subtraction = 2,
            Multiplication = 3,
            Division = 4
        }

        private double Add(double num1, double num2)
        {
            return num1 + num2;
        }

        private double Subtract(double num1, double num2)
        {
            return num1 - num2;
        }

        private double Multiply(double num1, double num2)
        {
            return num1 * num2;
        }

        private double Divide(double num1, double num2)
        {
            return num1 / num2;
        }

        public bool Calculate(double Number1, double Number2, int Mode)
        {
            enCalculaterMode _Mode = (enCalculaterMode)Mode;

            double result = 0;
            char Mark = ' ';

            switch (_Mode)
            {
                case enCalculaterMode.Addition:
                    result = Add(Number1, Number2);
                    Mark = '+';
                    break;

                case enCalculaterMode.Subtraction:
                    result = Subtract(Number1, Number2);
                    Mark = '-';
                    break;

                case enCalculaterMode.Multiplication:
                    result = Multiply(Number1, Number2);
                    Mark = '*';
                    break;

                case enCalculaterMode.Division:
                    result = Divide(Number1, Number2);
                    Mark = '/';
                    break;

                default:
                    return false;
            }

            PrintResult(Number1, Number2, Mark, result);

            return true;
        }

        private void PrintResult(
            double n1,
            double n2,
            char Mark,
            double result)
        {
            Console.WriteLine("----------------------");
            Console.WriteLine($"{n1} {Mark} {n2} = {result}");
            Console.WriteLine("----------------------");
        }
    }
}