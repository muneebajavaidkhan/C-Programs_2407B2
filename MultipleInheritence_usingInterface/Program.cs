using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultipleInheritence_usingInterface
{

    interface ITerrestrialAnimal {
        void Eat();
    }
    interface IMarineAnimal {
        void Swim();
    }

    class Crocodile:ITerrestrialAnimal,IMarineAnimal { 
        public void Eat()
        {
            Console.WriteLine("The Crocodile eats flesh");
        }
        public void Swim() {
            Console.WriteLine("The Crocodile can swim four times faster than an Olymic Swimer");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Crocodile c = new Crocodile();
            c.Eat();
            c.Swim();
        }
    }
}
