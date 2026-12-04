using System;                     // Gives access to Console
using System.Collections.Generic; // Gives access to List<T>
using System.Linq;                // Gives access to Where() and ToList()

namespace ConsoleAppLambda {
    class Program {
        static void Main(string[] args) {
            // 10 employees where 3 of them are named "Joe".
            List<Employee> employees = new List<Employee> {
                new Employee(1, "Joe", "Smith"),
                new Employee(2, "Sarah", "Johnson"),
                new Employee(3, "Mike", "Brown"),
                new Employee(4, "Joe", "Davis"),
                new Employee(5, "Emily", "Wilson"),
                new Employee(6, "David", "Moore"),
                new Employee(7, "Joe", "Taylor"),
                new Employee(8, "Laura", "Anderson"),
                new Employee(9, "Chris", "Thomas"),
                new Employee(10, "Anna", "Martin")
            };

            List<Employee> joesLoop = new List<Employee>();

            // Loop and add each employee with the Firstname Joe to the joes list.
            foreach (Employee emp in employees) {
                if (emp.FirstName == "Joe") {
                    // It's a match, so add it to the new list.
                    joesLoop.Add(emp);
                }
            }

            // Display the result in the console.
            Console.WriteLine("Employees named Joe (foreach loop):");
            foreach (Employee emp in joesLoop) {
                Console.WriteLine($"{emp.Id} - {emp.FirstName} {emp.LastName}");
            }
            Console.WriteLine();

            // Use Lambda expression to find all employees named "Joe"
            // Both approach is valid, so this is more of a demonstration.
            // Where() runs the lambda on each employee and keeps the ones that return true.
            // "e => e.FirstName == "Joe"" reads as: "for each employee e, is e's first name Joe?"
            // ToList() turns the result back into a List<Employee>.
            List<Employee> joesLambda = employees.Where(e => e.FirstName == "Joe").ToList();

            // Display the result in the console.
            Console.WriteLine("Employees named Joe (lambda):");
            foreach (Employee emp in joesLambda) {
                Console.WriteLine($"{emp.Id} - {emp.FirstName} {emp.LastName}");
            }
            Console.WriteLine();


            // Use Lambda expression: find all employees with an Id greater than 5
            List<Employee> idOver5 = employees.Where(e => e.Id > 5).ToList();

            // Print the results.
            Console.WriteLine("Employees with Id greater than 5 (lambda):");
            foreach (Employee emp in idOver5) {
                Console.WriteLine($"{emp.Id} - {emp.FirstName} {emp.LastName}");
            }
        }
    }
}