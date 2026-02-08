using System;
using System.Collections.Generic;
using OOP_Fundamentals_Library;

class Program
{
    static void Main()
    {
        var employees = new List<Employee>();

        var emp1 = new Employee("Alice", 25, 50000, "Developer");
        var emp2 = new Employee("John", 28, 52000, "Tester");

        var manager = new Manager("Bob", 40, 80000, "IT");
        manager.Team.Add(emp1);
        manager.Team.Add(emp2);

        employees.Add(emp1);
        employees.Add(emp2);
        employees.Add(manager);

        Console.WriteLine("PAYROLL");
        foreach (var emp in employees)
        {
            emp.ProcessPayroll();
        }

        Console.WriteLine("\nREPORTS");
        foreach (var emp in employees)
        {
            ReportService.GenerateReport(emp);
            Console.WriteLine();
        }

        Console.ReadLine();
    }
}