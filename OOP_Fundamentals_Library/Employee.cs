using System;

namespace OOP_Fundamentals_Library
{
    public class Employee : Person
    {
        public decimal Salary { get; set; }
        public string Position { get; set; }

        //чтобы создавать работников без аргументов
        public Employee() { }

        //конструктор с параметрами для создания работника с заполненными данными
        public Employee(string name, int age, decimal salary, string position)
        {
            Name = name;
            Age = age;
            Salary = salary;
            Position = position;
        }

        public virtual void ProcessPayroll()
        {
            Console.WriteLine($"{Name} salary processed: {Salary}");
        }

        //виртуальный отчёт о сотруднике
        public virtual void PrintReport()
        {
            Console.WriteLine("Employee Report:");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Position: {Position}");
            Console.WriteLine($"Salary: {Salary}");
        }
    }
}