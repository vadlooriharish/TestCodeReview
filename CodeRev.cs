using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace EmployeeManagementSystem
{
    class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public double Salary { get; set; }
        public Employee(int id, string name, string department, double salary)
        {
            EmployeeId = id;
            Name = name;
            Department = department;
            Salary = salary;
        }
        public virtual void DisplayEmployee()
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Employee ID : " + EmployeeId);
            Console.WriteLine("Name        : " + Name);
            Console.WriteLine("Department  : " + Department);
            Console.WriteLine("Salary      : " + Salary);
        }
    }
    class Manager : Employee
    {
        public int TeamSize { get; set; }
        public Manager(int id, string name, string department, double salary, int teamSize)
            : base(id, name, department, salary)
        {
            TeamSize = teamSize;
        }
        public override void DisplayEmployee()
        {
            base.DisplayEmployee();
            Console.WriteLine("Team Size   : " + TeamSize);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Employee Management System");
        }
    }
}
