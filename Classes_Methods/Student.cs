using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes_Methods
{
    internal class Student
    {
        //string studName = "John Doe";
        //int studAge = 27;

        //void Display()
        //{
        //    Console.WriteLine("Student Name: " + studName);
        //    Console.WriteLine("Student Age: " + studAge);
        //}

        //public string name;
        //public int age;
        //public void showInfo()
        //{
        //    Console.WriteLine("Name: " + name);
        //    Console.WriteLine("AGe: " + age);
        //}



        void printName(string firstName,string lastName)
        {
            Console.WriteLine("firstName =  {0},LastName = {1}",firstName,lastName);    
        }

       
        static void Main(string[] args)
        {
           Student objstud =  new Student();
            //passing argument by position
            objstud.printName("Henry","Parker");
            //passing named argument
            objstud.printName(firstName: "Henry", lastName: "Parker");
            objstud.printName(lastName: "Parker", firstName: "Henry");
            objstud.printName("Henry",lastName: "Parker");



            //Student objstud1 = new Student();
            // objstud.name = "Ahmed";
            // objstud.age = 28;
            // objstud.showInfo();
            // objstud1.name = "Ali";
            // objstud1.age = 25;
            // objstud1.showInfo();


            //objstud.Display();
        }
    }
}
