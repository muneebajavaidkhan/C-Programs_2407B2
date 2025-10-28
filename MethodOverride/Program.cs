using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverride
{
    class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("This animal makes a sound");
        }
    }
    class Dog : Animal
    {
        public override void MakeSound()
        {
           base.MakeSound();
            Console.WriteLine("Dog says: Woof!");
        }
    }
    class Cat : Animal {
        public override void MakeSound()
        {
            base.MakeSound();
            Console.WriteLine("Cat says: Meo!");
        }
    }
    class Cow : Animal {
        public override void MakeSound()
        {
            base.MakeSound();
            Console.WriteLine("Cow  says: Moo!");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Animal a1 = new Dog();
            Animal a2 = new Cat();
            Animal a3 = new Cow();

            a1.MakeSound();
            a2.MakeSound();
            a3.MakeSound();
        }
    }
}
