using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ref_Out
{
    internal class Program
    {

        static void DoubleValue(ref int number)
        {
            number = number * 2;
            Console.WriteLine("Number is: "+number);
        }

        static void GetValues(out int a,out int b)
        {
            a = 10;
            b = 20;
        }
        static void Main(string[] args)
        {
            int x = 5;
            int y, z;
          
            Console.WriteLine("Before REference: "+x);

            DoubleValue(ref x);

            Console.WriteLine("After Reference: " + x);


            GetValues(out y,out z);

            Console.WriteLine("y: "+y);
            Console.WriteLine("z: " + z);


        }
    }
}
