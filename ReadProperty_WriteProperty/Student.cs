using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadProperty_WriteProperty
{

    //Write Only
    internal class Student
    {
        private string password;

        public string Password { set
            {
                password = value;
            } }

        
        public void Display()
        {
            Console.WriteLine("Password: " + password);
        }
    }
}
