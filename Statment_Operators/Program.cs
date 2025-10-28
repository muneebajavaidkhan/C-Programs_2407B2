using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Statment_Operators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int num = 0;
            //if(num>=1 && num <= 10)
            //{
            //    Console.WriteLine("The number exists between 1 and 10");
            //}
            //else
            //{
            //    Console.WriteLine("The number doess not exists between 1 and 10");

            //}

            //Even Odd Program
            //int num;
            //Console.Write("Enter a number: ");
            //num = Convert.ToInt32(Console.ReadLine());
            //if(num  % 2 == 0) 
            //{
            //    Console.Write("Even number: " + num);
            //}
            //else
            //{
            //    Console.Write("Odd number: " + num);

            //}

            //Check Uncheck

            //try
            //{
            //    unchecked
            //    {
            //        int max = int.MaxValue;
            //        int res = max + 1;
            //        Console.WriteLine("Result: " + res);
            //    }
            //}
            //catch
            //{
            //    Console.WriteLine("Overflow occured in checked block");
            //}

            //Ternary OPerators
            //int numOne = 5;
            //int numTwo = 25;
            //int numThree = 15;
            //int res = 0;
            //if (numOne > numTwo) //5 >25 //f
            //{
            //    res = (numOne > numThree) ? res = numOne : res = numThree;
            //}
            //else
            //{
            //    res = (numOne > numThree) ? res = numOne : res = numThree;//5>15

            //}
            //if(res != 0)
            //{
            //    Console.WriteLine("REsult: "+res);
            //}
            //Implicit Conversion
            //int num = 123;
            //long bignum = num;

            //float f = 12.5f;
            //double d = f;

            //Console.WriteLine(bignum);
            //Console.WriteLine(d);

            //Explicit type
            //double d = 123.45;
            //int i = (int)d;

            //long bignum = 500000;
            //short smallnum = (short)bignum;


            //SWITCH CASE
            int numOne;
            int numTwo;
            int res = 0;
            Console.WriteLine("****Enter your Airthmaic Operation****");
            Console.WriteLine("(1) Addition");
            Console.WriteLine("(2) Subtraction");
            Console.WriteLine("(3) Mulitplication");
            Console.WriteLine("(4) Divsion");
            int input = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter value One: ");
            numOne = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ente value Two: ");
            numTwo = Convert.ToInt32(Console.ReadLine());
            switch (input)
            {
                case 1:
                    res = numOne + numTwo;
                    break;
                case 2:
                    res = numOne - numTwo;
                    break;
                case 3:
                    res = numOne * numTwo;
                    break;
                case 4:
                    Console.WriteLine("Do you wnat to calculate the quotient or reminder");
                    Console.WriteLine("(1) Quotient");
                    Console.WriteLine("(2) Reminder");
                    int choice = Convert.ToInt32(Console.ReadLine());
                    switch (choice) {
                        case 1:
                            res = numOne / numTwo;
                            break;
                        case 2:
                            res = numOne % numTwo;
                            break;
                        default: Console.WriteLine("Incorrect Choice");
                            break;
                    }

                    break;
                default:
                    Console.WriteLine("Incorrect Choice");
                    break;
                   
            }
            Console.WriteLine("Result: " + res);






        }   
    }
}
