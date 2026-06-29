using System;
using System.Collections.Generic;
using System.Text;

namespace C_.first
{
    public  class Manager : Employee, IBonusEligible
    {
        public Manager(string name, int employeeId, decimal baseSalary, int teamSize) : base(name, employeeId, baseSalary)
    {
        TeamSize = teamSize;
    }
    public int TeamSize { get; set; } 

        public override decimal CalculateMonthlySalary()
        {
            return BaseSalary + (TeamSize * 100);
        }

        public decimal CalculateBonus()
        {
            return (BaseSalary*0.1m) + (TeamSize * 50);
        }
    }
}
