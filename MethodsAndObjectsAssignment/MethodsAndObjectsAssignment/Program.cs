namespace MethodsAndObjectsAssignment {
    class Program {
        static void Main(string[] args) {
            // Iinitialize an Employee object with Object Initializer Syntax.
            Employee sam = new Employee() { FirstName = "Sample", LastName = "Student" };

            // Call the superclass method SayName() on the Employee object
            sam.SayName();
            Console.ReadLine();
        }
    }
}
