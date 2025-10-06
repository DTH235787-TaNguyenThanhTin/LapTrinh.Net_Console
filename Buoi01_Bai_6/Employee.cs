
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai6
{
    internal class Employee
    {

        private int id;
        private string name;
        private int yearOfBirth;
        private double salaryLevel;
        private static double basicSalary;

        // Getters
        public int GetId() => id;
        public string GetName() => name;
        public int GetYearOfBirth() => yearOfBirth;

        // Get income
        public double GetIncome() => salaryLevel * basicSalary;

        // Setters
        public void SetSalaryLevel(double level) => salaryLevel = level;
        public static void SetBasicSalary(double salary) => basicSalary = salary;

        // Input employee info
        public void Input()
        {
            Console.Write("Nhập ID: ");
            while (!int.TryParse(Console.ReadLine(), out id))
                Console.Write("ID không hợp lệ. Nhập lại: ");

            Console.Write("Nhập họ tên: ");
            name = Console.ReadLine();

            Console.Write("Nhập năm sinh: ");
            while (!int.TryParse(Console.ReadLine(), out yearOfBirth))
                Console.Write("Năm sinh không hợp lệ. Nhập lại: ");

            Console.Write("Nhập bậc lương: ");
            while (!double.TryParse(Console.ReadLine(), out salaryLevel) || salaryLevel < 0)
                Console.Write("Bậc lương không hợp lệ. Nhập lại: ");
        }

        // Display employee info
        public void Display()
        {
            Console.WriteLine("{0,-10}{1,-20}{2,-12}{3,-15}{4,-15}",
                id, name, yearOfBirth, basicSalary, GetIncome());
        }
    }
}
