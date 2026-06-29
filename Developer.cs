using System;
using System.Collections.Generic;
using System.Text;

namespace C_.first
{
    public  class Developer : Employee, IBonusEligible 
    {
        public string ProgrammingLanguage { get; set; }
        public Developer(string name, int employeeId, decimal baseSalary, string programmingLanguage) : base(name, employeeId, baseSalary)
        {
            ProgrammingLanguage = programmingLanguage;
        }

        public override decimal CalculateMonthlySalary()
        {
            return BaseSalary;
        }

        public decimal CalculateBonus()
        {
            return BaseSalary * 0.5m;
        }
    }
}
