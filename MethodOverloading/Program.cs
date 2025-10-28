using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverloading
{
    internal class Program
    {

        public int Add(int a,int b)
        {
            int sum = a + b;
            return sum;
        }
        public double Add(double a, double b)
        {
            double sum = a + b;
            return sum;
        }
        static void Main(string[] args)
        {
            Program program = new Program();
            Console.WriteLine("Add numbers using first Method: " +program.Add(10,20));

            Console.WriteLine("Add numbers using second Method: " + program.Add(10.23, 15.36));
        }
    }
}
