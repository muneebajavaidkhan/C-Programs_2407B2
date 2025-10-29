using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Is_As_Operator
{
   
    interface ICalcualte { double Area(); }
    class Rectangle:ICalcualte
    {
        float length;
        float breadth;

        public Rectangle(float valOne,float valTwo) { }
        public double Area()
        {
            return length * breadth;
        }
        
        static void Main(string[] args)
        {
            Rectangle r = new Rectangle(10.2F,20.3F);
            if(r is ICalcualte)
            {
                Console.WriteLine("Area of Rectangle is: {0:2F}",r.Area());
            }
            else
            {
                Console.WriteLine("Interface method is not implemented");
            }

        }
    }
}
