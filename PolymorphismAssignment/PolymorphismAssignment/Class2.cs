using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolymorphismAssignment {
    // Define the Employee class inheriting from the Person abstract class and implementing the IQuittable interface
    public class Employee : Person, IQuittable {
        // Auto-implemented property to store the employee's unique ID number
        public int Id { get; set; }

        // Override and implement the abstract from Person
        public override void SayName() {
            Console.WriteLine("Name: " + firstName + " " + lastName);
        }

        // Implement the Quit() method from IQuittable interface
        public void Quit() {
            Console.WriteLine(firstName + " " + lastName + " (ID: " + Id + ") has quit the job.");
        }
    }
}
