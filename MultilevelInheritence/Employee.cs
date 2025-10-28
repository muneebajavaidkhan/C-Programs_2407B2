using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultilevelInheritence
{
    internal class Employee:Person
    {
        public int EmpId;
        public double Salary;

        public void DisplaySalary()
        {
            Console.WriteLine($"Employee ID: {EmpId}, Salary: {Salary}");
        }
    }
}
