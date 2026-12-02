namespace PolymorphismAssignment {
    class Program {
        static void Main(string[] args) {
            // Use polymorphism to instantiate an Employee object
            // and assign it to a variable of interface type IQuittable
            // Object Initializer Syntax.
            // Employee sam = new Employee() { firstName = "Sample", lastName = "Student", Id = 101 };
            IQuittable quittableEmployee = new Employee() {
                firstName = "Sample",
                lastName = "Student",
                Id = 101
            };

            // Call the Quit() method on the IQuittable interface object
            quittableEmployee.Quit();

            // Keep the console window open until the user presses Enter
            Console.ReadLine();
        }
    }
}
