using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Properities_with_AccessModifiers
{
    internal class SalaryDetails
    {
        private string empName;
        
        public string EmpployeeName { 
            get
                {
                    return empName;
                }
            set
                {
                    empName = value;
                } 
        }                                                                                                                                              


        static void Main(string[] args)
        {
            SalaryDetails sd = new SalaryDetails();
            sd.EmpployeeName = "Ali";
            Console.WriteLine("Employee Name: "+sd.EmpployeeName);
            
        }
    }
}
