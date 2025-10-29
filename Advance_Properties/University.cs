using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advance_Properties
{
    internal class University
    {
       private static string department;
       private static string UniversityName;
        public static string Department { 
            get
            {
                return department;
            }
            set
            {
                department = value;
            } 
        }
        public static string universityName
        {
            get
            {
                return UniversityName;
            }
            set { 
                UniversityName = value;
            }
        }

    }
}
