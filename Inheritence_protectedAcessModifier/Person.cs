using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Inheritence_protectedAcessModifier
{
    internal class Person
    {
        protected string name;

        public void SetName(string newNAme)
        {
            name = newNAme;
        }
        
    }

    class Student : Person {

        public void Introduce()
        {
            Console.WriteLine("Hello my name is: "+name);
        }


        static void Main(string[] args)
        {
            Student s = new Student();
           
            s.SetName("Ali");
            s.Introduce();
        }
    }

}
