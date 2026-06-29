using System;
using System.Collections.Generic;
using System.Text;

namespace C_.first
{
    internal class Intern : Employee
    {
        public Intern(string name, int employeeId, decimal baseSalary) : base(name, employeeId, baseSalary)
        {
            
        }
        public override decimal CalculateMonthlySalary()
        {
            return BaseSalary * 0.5m;
        }
    }
}
