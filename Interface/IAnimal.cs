using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    interface IAnimal
    {
        void Habitat();
    }
    class Dog : IAnimal
    {
        public void Habitat() {
            Console.WriteLine("Can be house with human beings");
        }
        static void Main(string[] args)
        {
           Dog d = new Dog();
            d.Habitat();                                                                                       
        }
    }
}
