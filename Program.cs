using System;
using System.Linq;

namespace _kozhincalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("List of operations:");
            Console.WriteLine("'+' for addition; \n'-' for substraction; \n'*' for multiplication;");
            Console.WriteLine("'/' for division; \n'^' for exponentiation; \n'S' for square root");
            Console.WriteLine("\nInput 'exit' to exit the app");
            Console.WriteLine();
            Console.WriteLine("Input your sequence in single string");

            string[] Operations = { "+", "-", "*", "/", "^", "s" };
            string Operation;
            Double a;
            Double b = 0;
            Double Ans = 0;
            string Sequence;

            while (true)
            {
                
                int OperatorPosition = -1;
                while (true)
                {
                    Sequence = (Console.ReadLine().Replace(" ", ""));
                    if (Sequence.ToLower() == "exit")
                        Environment.Exit(0);
                    for (int i = 0; i < Sequence.Length; i++)
                    {
                        string CurrentChar = (Convert.ToString(Sequence[i])).ToLower();
                        if (Operations.Contains(CurrentChar))
                        {
                            if (i == 0 && CurrentChar == "-")
                                continue;
                            OperatorPosition = i;
                            break;
                        }
                    }
                    if (OperatorPosition != -1)
                    {
                        Operation = Convert.ToString(Sequence[OperatorPosition]);
                        break;
                    }
                    
                    else
                    {
                        Console.WriteLine("No operator found");
                    }
                }
                if ((OperatorPosition == 0 && Operation != "s") || (OperatorPosition == Sequence.Length - 1 && Operation != "s"))
                {
                    Console.WriteLine("Sequence ends or begins with an operator, which means there's only one variable");
                    continue;
                }

                try
                {
                    a = Convert.ToDouble(Sequence.Substring(0, OperatorPosition));
                }
                catch
                {
                    Console.WriteLine("Can't read the first variable.");
                    continue;
                }

                if (Operation != "s")
                {
                    try
                    {
                        b = Convert.ToDouble(Sequence.Substring(OperatorPosition + 1));
                    }
                    catch
                    {
                        Console.WriteLine("Can't read the second variable");
                        continue;
                    }
                }

                switch (Operation)
                {
                    case "+":
                        Add(a, b, ref Ans);
                        break;
                    case "-":
                        Subtract(a, b, ref Ans);
                        break;
                    case "*":
                        Multiply(a, b, ref Ans);
                        break;
                    case "/":
                        Divide(a, b, ref Ans);
                        break;
                    case "^":
                        Exponent(a, b, ref Ans);
                        break;
                    case "s":
                        Root(a, ref Ans);
                        break;
                }
                Console.WriteLine("-----------------");
                
            }
        }
        static double Add(double a, double b, ref double Ans)
        {
            Ans = a + b;
            if (double.IsInfinity(Ans))
            {
                Console.WriteLine("The answer is too great");
                return 0;
            }
            if (Ans != 0 && Math.Abs(Ans) < 1e-300 || (a != 0 && Ans == 0))
            {
                Console.WriteLine("The answer is too close to zero");
                return 0;
            }
            Console.WriteLine(a + " + " + b + " = " + Ans);
            return Ans;
        }
        static double Subtract(double a, double b, ref double Ans)
        {
            Ans = a - b;
            if (double.IsInfinity(Ans))
            {
                Console.WriteLine("The answer is too great");
                return 0;
            }
            if (Ans != 0 && Math.Abs(Ans) < 1e-300 || (a != 0 && Ans == 0))
            {
                Console.WriteLine("The answer is too close to zero");
                return 0;
            }
            Console.WriteLine(a + " - " + b + " = " + Ans);
            return Ans;
        }
        static double Multiply(double a, double b, ref double Ans)
        {
            Ans = a * b;
            if (double.IsInfinity(Ans))
            {
                Console.WriteLine("The answer is too great");
                return 0;
            }
            if (Ans != 0 && Math.Abs(Ans) < 1e-300 || (a != 0 && Ans == 0))
            {
                Console.WriteLine("The answer is too close to zero");
                return 0;
            }
            Console.WriteLine(a + " * " + b + " = " + Ans);
            return Ans;
        }
        static double? Divide(double a, double b, ref double Ans)
        {
            if (b == 0)
            {
                Console.WriteLine("cannot divide by zero.");
                return null;
            }
            else
            {
                Ans = a / b;
                if (double.IsInfinity(Ans))
                {
                    Console.WriteLine("The answer is too great");
                    return null;
                }
                if (Ans != 0 && Math.Abs(Ans) < 1e-300 || (a != 0 && Ans == 0))
                {
                    Console.WriteLine("The answer is too close to zero");
                    return null;
                }
                Console.WriteLine(a + " / " + b + " = " + Ans);
                return Ans;
            }
        }
        static double Exponent(double a, double b, ref double Ans)
        {
            Ans = Math.Pow(a, b);
            if (double.IsInfinity(Ans))
            {
                Console.WriteLine("The answer is too great");
                return 0;
            }
            if (Ans != 0 && Math.Abs(Ans) < 1e-300 || (a != 0 && Ans == 0))
            {
                Console.WriteLine("The answer is too close to zero");
                return 0;
            }
            if (double.IsNaN(Ans))
            {
                Console.WriteLine("cannot work with complex numbers / unsupported real root");
                return 0;
            }
            Console.WriteLine(a + " ^ " + b + " = " + Ans);
            return Ans;
        }
        static double? Root(double a, ref double Ans)
        {
            if (a >= 0)
            {
                Ans = Math.Sqrt(a);
                if (double.IsInfinity(Ans))
                {
                    Console.WriteLine("The answer is too great");
                    return null;
                }
                if (Ans != 0 && Math.Abs(Ans) < 1e-300 || (a != 0 && Ans == 0))
                {
                    Console.WriteLine("The answer is too close to zero");
                    return null;
                }
                Console.WriteLine("sqrt(" + a + ") = " + Ans);
                return Ans;
            }
            else
            {
                Console.WriteLine("cannot take square root from negative number (cannot work with complex numbers)");
                return null;
            }
        }
    }
}