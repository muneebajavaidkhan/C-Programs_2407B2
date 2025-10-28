using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaticClass
{
    public static class MathHelper { 
    
        public static int Add(int a, int b) { return a + b; }
        public static int square(int number) {  return number; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int result = MathHelper.Add(10, 20);
            int squ = MathHelper.square(10);

            Console.WriteLine("Addition: "+result);
            Console.WriteLine("Square: "+squ);

        }
    }
}
