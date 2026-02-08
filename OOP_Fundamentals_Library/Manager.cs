using System;
using System.Collections.Generic;

namespace OOP_Fundamentals_Library
{
    public class Manager : Employee
    {
        public string Department { get; set; }
        public List<Employee> Team { get; set; }

        //пустой конструктор, создаёт пустой список команды
        public Manager()
        {
            Team = new List<Employee>();
        }

        //конструктор с параметрами; вызывает конструктор родительского класса и передаёт ему
        public Manager(string name, int age, decimal salary, string department)
            : base(name, age, salary, "Manager")
        {
            Department = department;
            Team = new List<Employee>();
        }

        public override void ProcessPayroll()
        {
            Console.WriteLine($"{Name} (manager) salary processed: {Salary}");
        }

        //переопределяем отчёт для менеджера
        public override void PrintReport()
        {
            Console.WriteLine("Manager Report:");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Department: {Department}");
            Console.WriteLine($"Salary: {Salary}");
            Console.WriteLine($"Team size: {Team.Count}");
        }
    }
}