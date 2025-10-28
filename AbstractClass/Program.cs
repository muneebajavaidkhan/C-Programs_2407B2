using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractClass
{
    abstract class Appliance {
        public abstract void TurnON(); //Must be implement in derived class
        public abstract void TurnOFF();

        public void PlugIn()
        {
            Console.WriteLine("Appliance plugged in");
        }

    }
    class Fan : Appliance {
        public override void TurnON()
        {
            Console.WriteLine("Fan is spinning");
        }
        public override void TurnOFF()
        {
            Console.WriteLine("Fan is OFF");
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {

           
            Appliance app = new Fan();
            app.PlugIn();
            app.TurnON();
            app.TurnOFF(); 
        }
    }
}
