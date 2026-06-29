using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace C_.first
{
    public class student
    {
        public string name { get; private set; }
        private double greade;

        int[] Greade ;
        public student()
        {
            Console.WriteLine("Helllo everyone");
        }
        public void input(int n)
        {
            Greade = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Enter the name of student " + (i + 1));
                name = Console.ReadLine();
                Console.WriteLine("Enter the grade of student " + (i + 1));
                Gread = Convert.ToDouble(Console.ReadLine());
            }
        }
        public double Gread
        {
            get=> greade;
            set
            {
                if (value <= 100 && value >= 0)
                {
                    greade = value;
                }
                else
                {
                    Console.WriteLine("invalid grade");
                }
            }
        }
        public double calculateGPA()
        {
            double sum = 0;
             for(int i =0;i<Greade.Length;i++)
            {
                sum += Greade[i];
            }
            return sum / Greade.Length;
        }
        public string explainGPA()
        {
            double gpa = calculateGPA();
            if (gpa >= 90)
            {
                return "Excellent";
            }
            else if (gpa >= 80)
            {
                return "Very Good";
            }
            else if (gpa >= 70)
            {
                return "Good";
            }
            else if (gpa >= 60)
            {
                return "Average";
            }
            else
            {
                return "Fail";
            }
        }
        public void display()
        {
            Console.WriteLine("Name: " + name);
            Console.WriteLine("GPA: " + calculateGPA());
            Console.WriteLine("Explanation: " + explainGPA());
        }

    }
}
