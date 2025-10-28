using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SameMethod_Interfaces
{

    interface IterrestrialAnimal
    {
        string Eat();
    }
    interface IMarineAnimal
    {
        string Eat();
    }
    class Crocodile : IterrestrialAnimal, IMarineAnimal
    {
        string IterrestrialAnimal.Eat()
        {
            string terCroc = "Crocodils eat other animals";
            return terCroc;
           
        }
        string IMarineAnimal.Eat()
        {
            string marCroc = "Crocodils eats fish and marine animals";
            return marCroc;
            
        }

        public string EatTerrestrial() {
            IterrestrialAnimal objTerAnimal;
            objTerAnimal = this;
            return objTerAnimal.Eat();

        }

        public string EatMarine()
        {
            IMarineAnimal objMerAnimal;
            objMerAnimal = this;
            return objMerAnimal.Eat();

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Crocodile c = new Crocodile();

            string terCroc = c.EatTerrestrial();
            Console.WriteLine(terCroc);


            string MerCroc = c.EatMarine();
            Console.WriteLine(MerCroc);



        }
    }
}
