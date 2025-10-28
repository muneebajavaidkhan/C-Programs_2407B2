using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Variable_DataTypes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int age = 25;
            //string name = "Ali";
            //double height = 9.0;

            ////Implicit DataTypes
            //var studName = "Ahmed";
            //var num = 90;

            //Console.WriteLine("Name: " + name);
            //Console.WriteLine("Age: " + age);
            //Console.WriteLine("Height: " + height);
            //Console.WriteLine("Student Name: "+studName);


            //int num1;
            //int num2;
            //int sum;
            //Console.WriteLine("Enter first number: ");
            //num1 = Convert.ToInt32(Console.ReadLine()); //90
            //Console.WriteLine("Enter second number: ");
            //num2 = Convert.ToInt32(Console.ReadLine());

            //sum = num1 + num2;
            //Console.WriteLine("Sum of two num is: " + sum);

            //Console.ReadLine();

            //string uname;
            //int age;
            //double Salary;
            //Console.Write("Enter name: ");
            //uname = Console.ReadLine();
            //Console.Write("Enter your age: ");
            //age = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Enter Salary: ");
            //Salary = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("Name: {0},Age: {1},Salary: {2}",uname,age,Salary);


            Console.Write("Enter a number");
            int number = Convert.ToInt32(Console.ReadLine());
            if (number > 0)
            {
                Console.WriteLine("Number is positive");
            }
            else if (number < 0) {
                Console.WriteLine("Number is negative");
            }
            else
            {
                Console.WriteLine("Number is Zero");
            }
        }
    }
}
