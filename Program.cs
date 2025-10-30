
// Write a program to create a list of employees. Consider a hard coded list. Display all employees who have salary more than $5000 and age < 30

using System;
using System.Collections.Generic;
using System.Linq;

public class Employee
{
    public string Name { get; set; }
    public int Age { get; set; }
    public decimal Salary { get; set; }

    public Employee(string name, int age, decimal salary)
    {
        Name = name;
        Age = age;
        Salary = salary;
    }

    public override string ToString()
    {
        return $"Name: {Name}, Age: {Age}, Salary: {Salary:C}";
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        // Create a hard-coded list of employees
        List<Employee> employees = new List<Employee>
        {
            new Employee("Debbie", 28, 6000),
            new Employee("Adam", 35, 7500),
            new Employee("Charlie", 25, 4500),
            new Employee("Diana", 29, 8000),
            new Employee("Jane", 32, 5500),
            new Employee("Dustin", 27, 7000)
        };

        Console.WriteLine("Employees with salary greater than $5000 and less than 30 years in age:\n");

        // Filter and display employees using LINQ
        var filteredEmployees = employees.Where(e => e.Salary > 5000 && e.Age < 30);

        foreach (var employee in filteredEmployees)
        {
            Console.WriteLine(employee);
        }
    }
}