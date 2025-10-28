using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructor_Destructor
{
    internal class Student
    {
        public string name;
        public int age;

        //default constructor
        public Student()
        {
            name = "ABcd";
            age = 18;
            Console.WriteLine("****DEFAULT CONSTRUCTOR******");
            Console.WriteLine("Name: "+name+ "Age: "+age);
        }
        //Paramterized Constructor
        public Student(string Studname,int studAge)
        {
            name = Studname;
            age = studAge;
            Console.WriteLine("****PArmterized CONSTRUCTOR******");
            Console.WriteLine("Name: " + name + "Age: " + age);

        }
        //DEstructor
        ~Student() {
            Console.WriteLine("DEstructor for Student Called");
        }
        static void Main(string[] args)
        {
            Student s = new Student();
            Student student = new Student("Xyz",21);
            
        }
    }
}
