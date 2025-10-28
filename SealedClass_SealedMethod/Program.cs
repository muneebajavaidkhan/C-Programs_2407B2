using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SealedClass_SealedMethod
{
    //Selaed Class Concept
    sealed class Car { 
        public void drive()
        {
            Console.WriteLine("Car is driving");
        }
    }
    //Selaed method concept
    class vehicles {
        public virtual void Start()
        {
            Console.WriteLine("Vehicle is starting");
        }
    }
    class Bike : vehicles {
        public sealed override void Start()
        {
         base.Start();
            Console.WriteLine("Bike is starting");
        }
    }
    class ElectBike : Bike {
        public override void Start() {
            Console.WriteLine("Electric Bike is starting");
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Car c = new Car();
            c.drive();


            vehicles v1 = new Bike();
            vehicles v2 = new ElectBike();

            v1.Start();
            v2.Start();
        }
    }
}
