using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advance_Properties
{
  
    internal class Program
    {
        static void Main(string[] args)
        {
            //University.universityName = "SIUT University";
            //University.Department = "IT Depart";
            //Console.WriteLine("University Name is: "+University.universityName);
            //Console.WriteLine("Department Name is: "+University.Department);

            Rectangle r = new Rectangle();
            r.DimensionOne = 10;
            r.DimensionTwo = 20.23F;
            Console.WriteLine(r.Area());


            Employee emp = new Employee();
            emp[0] = "john";
            emp[1] = "Doe";
            //emp[2] = "xyz";
            Console.WriteLine("*** EMPLOYEE NAMES: ****");
            for(int i = 0; i < 2; i++)
            {
                Console.Write(emp[i]+"\t");
            }


       
        }
    }
}
