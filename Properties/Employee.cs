using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalProject_2026_C_.Properties
{
    internal class Employee
    {
        public string EmpName { get; set; }
        public string EmpPassword { get; set; }

        public Employee(string empName, string empPassword)
        {
            EmpName = empName;
            EmpPassword = empPassword;
        }

        public override string ToString()
        {
            return $"{EmpName},{EmpPassword}";
        }
    }
}
