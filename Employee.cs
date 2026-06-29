using System;
using System.Collections.Generic;
using System.Text;

namespace C_.first
{
    public abstract class Employee
    {
        private decimal _baseSalary;
        public string Name { get; set; }
        public int EmployeeId { get; set; }
        public decimal BaseSalary { get { return _baseSalary; }

            set {
                if (value >= 0)
                {
                    _baseSalary = value;
                }
                else
                {
                    _baseSalary = 0;
                }
            }
        }
        public Employee(string name, int employeeId, decimal baseSalary)
        {
            Name = name;
            EmployeeId = employeeId;
            BaseSalary = baseSalary;
        }
        public abstract decimal CalculateMonthlySalary();

    }
}
