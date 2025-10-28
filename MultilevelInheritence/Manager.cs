using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultilevelInheritence
{
    internal class Manager:Employee
    {
        public string Department;
        public double Bonus;
        
        public void DisplayManager()
        {
            Console.WriteLine($"Department Name: {Department}, Bonus: {Bonus}");
        } 

    }
}
