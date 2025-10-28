using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritence
{
    class Animal
    {
       public void eat()
        {
            Console.WriteLine("Animal eat food");
        }
    }

    class Dog:Animal {
        public void Bark()
        {
            Console.WriteLine("Dog are Barks");
        }

        static void Main(string[] args)
        {
            Dog d = new Dog();
            d.eat();
            d.Bark();

           
        }

    }

}
