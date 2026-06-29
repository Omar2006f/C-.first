using System;
using C_.first;

namespace C_.first
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Employee[] employees = {
                new Manager("Ahmad", 101, 5000m, 5),
                new Developer("Yousef", 102, 3000m, "C#"),
                new Intern("Ali", 103, 1000m)
            };

            decimal totalPayroll = 0;

            Console.WriteLine("--- Salary Report ---");
            foreach (Employee emp in employees)
            {
                totalPayroll += emp.CalculateMonthlySalary();
                Console.WriteLine($"{emp} | Salary: {emp.CalculateMonthlySalary():c}");
            }
            Console.WriteLine($"Total Payroll: {totalPayroll:C}\n");

            Console.WriteLine("--- Bonus Report ---");
            foreach (Employee emp in employees)
            {
                if (emp is IBonusEligible b)
                    Console.WriteLine($"{emp.Name} : Bonus: {b.CalculateBonus():C}");
                else
                    Console.WriteLine($"{emp.Name} :No Bonus");
            }

            Console.ReadLine();
        }
    }
}