// Program.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeAggregationReport
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;


            List<Employee> employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Anushka", Department = "HR", Salary = 50000M, Age = 25 },
                new Employee { Id = 2, Name = "Krishna", Department = "IT", Salary = 80000M, Age = 28 },
                new Employee { Id = 3, Name = "Tanishka", Department = "Finance", Salary = 60000M, Age = 32 },
                new Employee { Id = 4, Name = "Vikram", Department = "IT", Salary = 110000M, Age = 30 },
                new Employee { Id = 5, Name = "Neha", Department = "HR", Salary = 35000M, Age = 24 },
                new Employee { Id = 6, Name = "Raj", Department = "Finance", Salary = 90000M, Age = 40 },
                new Employee { Id = 7, Name = "Kavya", Department = "IT", Salary = 55000M, Age = 26 },
                new Employee { Id = 8, Name = "Arjun", Department = "Finance", Salary = 40000M, Age = 29 },
                new Employee { Id = 9, Name = "Divya", Department = "HR", Salary = 70000M, Age = 27 },
                new Employee { Id = 10, Name = "Rohan", Department = "IT", Salary = 75000M, Age = 23 }
            };

            

           
            int totalEmployees = employees.Count();
           
            decimal totalSalary = employees.Sum(e => e.Salary);
         
            decimal averageSalary = employees.Average(e => e.Salary);
           
            int youngestAge = employees.Min(e => e.Age);
         
            int oldestAge = employees.Max(e => e.Age);

            
            Console.WriteLine("Company-Wide Summary");
            Console.WriteLine($"Total Employees: {totalEmployees}");
            Console.WriteLine($"Total Salary Payout: {totalSalary:N0}");      
            Console.WriteLine($"Average Salary: {Math.Round(averageSalary, 0):N0}");
            Console.WriteLine($"Youngest Employee Age: {youngestAge}");
            Console.WriteLine($"Oldest Employee Age: {oldestAge}");
            Console.WriteLine();

            
            var departmentGroups = employees
                .GroupBy(e => e.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    Count = g.Count(),
                    AvgSalary = g.Average(e => e.Salary),
                    MinSalary = g.Min(e => e.Salary),
                    MaxSalary = g.Max(e => e.Salary)
                })
                .OrderBy(g => g.Department); 

            
            Console.WriteLine("Department-wise Summary");
            foreach (var dept in departmentGroups)
            {
                Console.WriteLine($"{dept.Department} → " +
                                  $"Count: {dept.Count}, " +
                                  $"Avg Salary: {Math.Round(dept.AvgSalary, 0):N0}, " +
                                  $"Min: {dept.MinSalary:N0}, " +
                                  $"Max: {dept.MaxSalary:N0}");
            }

            
            Console.WriteLine();
            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
    }
}
