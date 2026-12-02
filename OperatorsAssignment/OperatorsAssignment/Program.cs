using System;


namespace OperatorsAssignment {
    class Program {
        static void Main(string[] args) {
            // Initialize the first Employee object.
            Employee employee1 = new Employee {
                Id = 101,
                FirstName = "Summer",
                LastName = "Smith"
            };

            // Initialize the second Employee object.
            Employee employee2 = new Employee {
                Id = 101,
                FirstName = "Jake",
                LastName = "Doe"
            };

            // First comparison.
            CompareEmployees(employee1, employee2);

            // Change the second employee's Id.
            employee2.Id = 202;

            Console.WriteLine("Changed Employee 2 Id to 202.");
            Console.WriteLine();

            // Second comparison.
            CompareEmployees(employee1, employee2);

            // Wait for the user to press a key.
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        // Helper method to compare two Employee objects.
        static void CompareEmployees(Employee employee1, Employee employee2) {
            Console.WriteLine("Employee Comparison");
            Console.WriteLine("-------------------");

            // Display employee details.
            Console.WriteLine($"Employee 1: Id = {employee1.Id}, Name = {employee1.FirstName} {employee1.LastName}");
            Console.WriteLine($"Employee 2: Id = {employee2.Id}, Name = {employee2.FirstName} {employee2.LastName}");
            Console.WriteLine();

            // Compare employees using overloaded operators.
            Console.WriteLine($"employee1 == employee2 : {employee1 == employee2}");
            Console.WriteLine($"employee1 != employee2 : {employee1 != employee2}");
            Console.WriteLine();
        }
    }
}