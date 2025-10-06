using System;
using System.Collections.Generic;

namespace Buoi01_Bai_6
{
    class Employee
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

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Nhập lương cơ bản: ");
            double basic;
            while (!double.TryParse(Console.ReadLine(), out basic) || basic < 0)
                Console.Write("Lương cơ bản không hợp lệ. Nhập lại: ");
            Employee.SetBasicSalary(basic);

            Console.Write("Nhập số lượng nhân viên: ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
                Console.Write("Số lượng không hợp lệ. Nhập lại: ");

            List<Employee> employees = new List<Employee>();
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nNhập thông tin nhân viên thứ {i + 1}:");
                Employee emp = new Employee();
                emp.Input();
                employees.Add(emp);
            }

            Console.WriteLine("\n{0,-10}{1,-20}{2,-12}{3,-15}{4,-15}",
                "ID", "Họ tên", "Năm sinh", "Lương cơ bản", "Thu nhập");
            foreach (var emp in employees)
            {
                emp.Display();
            }
        }
    }
}