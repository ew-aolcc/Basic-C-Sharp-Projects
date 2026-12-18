
using System;
using System.Linq;

namespace StudentApp {
    internal class Program {
        static void Main(string[] args) {
            using (var db = new SchoolContext()) {

                // Create the database and tables if not already exist.
                db.Database.EnsureCreated();

                var students = db.Students.ToList();

                if (students.Any()) {
                    // Display any existing students.
                    Console.WriteLine("=== Existing Students ===");

                    foreach (var s in students) {
                        Console.WriteLine(
                            $"{s.Id}: {s.FirstName} {s.LastName}, enrolled {s.EnrollmentDate:yyyy-MM-dd}"
                        );
                    }
                }
                else {
                    Console.WriteLine("No students found.");
                }

                // Ask the user to enter a new student.
                Console.WriteLine("\n=== Add New Student ===");

                string firstName = ParseStrings("Enter first name: ");

                string lastName = ParseStrings("Enter last name: ");

                // Create a new Student object.
                var student = new Student {
                    FirstName = firstName,
                    LastName = lastName,
                    EnrollmentDate = DateTime.Today
                };

                // Add the new student to the database.
                db.Students.Add(student);
                db.SaveChanges();

                Console.WriteLine("\nStudent added successfully!");

                // Display the updated student list.
                Console.WriteLine("\n=== Updated Student List ===");

                foreach (var s in db.Students.ToList()) {
                    Console.WriteLine(
                        $"{s.Id}: {s.FirstName} {s.LastName}, enrolled {s.EnrollmentDate:yyyy-MM-dd}"
                    );
                }
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // Parse
        static string ParseStrings(string message) {
            string name;

            while (true) {
                Console.Write(message);
                name = Console.ReadLine() ?? "";

                if (!string.IsNullOrWhiteSpace(name) &&
                    name.All(char.IsLetter)) {
                    return name;
                }

                Console.WriteLine("Invalid input. Letters only.");
            }
        }
    }
}
