using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessModifiers
{


    public class Student {

        private string name = "Ahmed";
        private void showName()
        {
            Console.WriteLine("Name: "+name);
        }

        public void display()
        {
            showName();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
           Student s = new Student();
            s.display();
            
        }
    }
}
