using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQAssignment
{
    // Employee Model
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Branch { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
    }

    // Department Model
    public class Department
    {
        public string DepartmentName { get; set; }
        public string Head { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Create Employee List
            List<Employee> employees = new List<Employee>
            {
                new Employee{Id=101, Name="Arun", Branch="Hyd", Department="Admin", Salary=48000},
                new Employee{Id=102, Name="Bala", Branch="Chn", Department="Developer", Salary=55000},
                new Employee{Id=103, Name="Charan", Branch="Pune", Department="IT", Salary=60000},
                new Employee{Id=104, Name="Deepa", Branch="Hyd", Department="Developer", Salary=47000},
                new Employee{Id=105, Name="Esha", Branch="Chn", Department="IT", Salary=62000},
                new Employee{Id=106, Name="Farhan", Branch="Pune", Department="Admin", Salary=51000},
                new Employee{Id=107, Name="Gopi", Branch="Hyd", Department="Developer", Salary=57000},
                new Employee{Id=108, Name="Harini", Branch="Chn", Department="Admin", Salary=49000},
                new Employee{Id=109, Name="Isha", Branch="Pune", Department="Developer", Salary=59000},
                new Employee{Id=110, Name="Jaya", Branch="Hyd", Department="IT", Salary=61000},
                new Employee{Id=111, Name="Kiran", Branch="Chn", Department="Admin", Salary=52000},
                new Employee{Id=112, Name="Lalitha", Branch="Pune", Department="Developer", Salary=48000},
                new Employee{Id=113, Name="Mohan", Branch="Hyd", Department="IT", Salary=60000},
                new Employee{Id=114, Name="Neha", Branch="Chn", Department="Developer", Salary=57000},
                new Employee{Id=115, Name="Omkar", Branch="Pune", Department="Admin", Salary=54000},
                new Employee{Id=116, Name="Priya", Branch="Hyd", Department="Developer", Salary=59000},
                new Employee{Id=117, Name="Qadir", Branch="Chn", Department="IT", Salary=61000},
                new Employee{Id=118, Name="Rohit", Branch="Pune", Department="Developer", Salary=58000},
                new Employee{Id=119, Name="Sita", Branch="Hyd", Department="Admin", Salary=47000},
                new Employee{Id=120, Name="Teja", Branch="Chn", Department="IT", Salary=60000}
            };

            // Create Department List
            List<Department> departments = new List<Department>
            {
                new Department{DepartmentName="Admin", Head="Mr. Rao"},
                new Department{DepartmentName="Developer", Head="Ms. Devi"},
                new Department{DepartmentName="IT", Head="Mr. Kumar"}
            };

            Console.WriteLine("========== Filtering ==========");
            var hydEmployees = employees.Where(e => e.Branch == "Hyd");
            Print("Employees from Hyd", hydEmployees);

            var nameStartsWithA = employees.Where(e => e.Name.StartsWith("A"));
            Print("Employees whose name starts with A", nameStartsWithA);

            var nameEndsWithA = employees.Where(e => e.Name.EndsWith("a"));
            Print("Employees whose name ends with a", nameEndsWithA);

            var hydDevelopers = employees.Where(e => e.Branch == "Hyd" && e.Department == "Developer");
            Print("Employees in Hyd branch and Developer department", hydDevelopers);

            var nameContainsHa = employees.Where(e => e.Name.IndexOf("ha", StringComparison.OrdinalIgnoreCase) >= 0);
            Print("Employees whose name contains 'ha'", nameContainsHa);

            var salaryLessThan50k = employees.Where(e => e.Salary < 50000);
            Print("Employees with salary < 50000", salaryLessThan50k);

            Console.WriteLine("\n========== Projection (Select) ==========");
            var allNames = employees.Select(e => e.Name);
            Console.WriteLine("All Employee Names: " + string.Join(", ", allNames));

            var idAndNames = employees.Select(e => new { e.Id, e.Name });
            Console.WriteLine("\nEmployee IDs and Names:");
            foreach (var item in idAndNames)
                Console.WriteLine($"{item.Id} - {item.Name}");

            Console.WriteLine("\n========== Order By ==========");
            var descById = employees.OrderByDescending(e => e.Id);
            Print("Employees in descending order by ID", descById);

            var ascBySalary = employees.OrderBy(e => e.Salary);
            Print("Employees in ascending order by Salary", ascBySalary);

            var descBySalary = employees.OrderByDescending(e => e.Salary);
            Print("Employees in descending order by Salary", descBySalary);

            Console.WriteLine("\n========== Grouping ==========");
            var groupByBranch = employees.GroupBy(e => e.Branch)
                                         .Select(g => new { Branch = g.Key, Count = g.Count() });
            Console.WriteLine("Employees count by Branch:");
            foreach (var g in groupByBranch)
                Console.WriteLine($"{g.Branch} - {g.Count}");

            var groupByDept = employees.GroupBy(e => e.Department)
                                       .Select(g => new { Department = g.Key, AvgSalary = g.Average(e => e.Salary) });
            Console.WriteLine("\nAverage Salary by Department:");
            foreach (var g in groupByDept)
                Console.WriteLine($"{g.Department} - {g.AvgSalary}");

            Console.WriteLine("\n========== Distinct ==========");
            var distinctDept = employees.Select(e => e.Department).Distinct();
            Console.WriteLine("Distinct Departments: " + string.Join(", ", distinctDept));

            var distinctBranch = employees.Select(e => e.Branch).Distinct();
            Console.WriteLine("Distinct Branches: " + string.Join(", ", distinctBranch));

            Console.WriteLine("\n========== Pagination ==========");
            var skip10Take10 = employees.Skip(10).Take(10);
            Print("Employees (Skip 10, Take 10)", skip10Take10);

            var alternateEmployees = employees.Where((e, index) => index % 2 == 0);
            Print("Alternate Employees (odd positions)", alternateEmployees);

            Console.WriteLine("\n========== Joining ==========");
            var empWithDeptHead = from e in employees
                                  join d in departments
                                  on e.Department equals d.DepartmentName
                                  select new { e.Name, e.Department, d.Head };

            Console.WriteLine("Employee | Department | Department Head");
            foreach (var item in empWithDeptHead)
                Console.WriteLine($"{item.Name} | {item.Department} | {item.Head}");
        }

        // Helper method to print Employee list
        static void Print(string title, IEnumerable<Employee> employees)
        {
            Console.WriteLine($"\n{title}:");
            foreach (var e in employees)
                Console.WriteLine($"{e.Id} | {e.Name} | {e.Branch} | {e.Department} | {e.Salary}");
        }
    }
}
