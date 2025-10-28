using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultilevelInheritence
{-
    internal class Person
    {
        public string name;
        public int age;

        public void DisplayPerson()
        {
            Console.WriteLine($"Name: {name},Age: {age}");
        }
        static void Main(string[] args)
        {

            Manager m = new Manager();
            m.name = "Ali";
            m.age = 21;
            m.DisplayPerson();
            m.EmpId = 121;
            m.Salary = 85000;
            m.DisplaySalary();
            m.Department = "IT";
            m.Bonus = 5000;
            m.DisplayManager();
        }
    }
}
