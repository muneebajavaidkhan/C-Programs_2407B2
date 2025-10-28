using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseKeyword
{

    internal class Animal
    {
     
        public virtual void Speak()
        {
            Console.WriteLine("Animal Speak");
        }
    }

    class Dog:Animal {

        public override void Speak()
        {
            base.Speak();
            Console.WriteLine("Dog Barks");
        }


        static void Main(string[] args)
        {
            Dog d = new Dog();
            d.Speak();
        }
    }

}
