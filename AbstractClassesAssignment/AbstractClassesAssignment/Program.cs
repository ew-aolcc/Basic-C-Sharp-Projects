namespace AbstractClassesAssignment {
    class Program {
        static void Main(string[] args) {
            // Iinitialize an Employee object with Object Initializer Syntax.
            Employee sam = new Employee() { firstName = "Sample", lastName = "Student" };

            // Call the SayName method on the object
            sam.SayName();
            Console.ReadLine();
        }
    }
   }
