namespace MethodClassAssignment {
     class Program {
        static void Main(string[] args) {
            // Instantiate the MathHelper class
            MathHelper helper = new MathHelper();

            // Call the method in the class, passing in two numbers positionally
            helper.PerformOperation(3, 9);

            // Add a blank line to separate the two outputs
            Console.WriteLine();

            // Call the method in the class, specifying the parameters by name
            helper.PerformOperation(numOne: 12, numTwo: 24);

            // Keep the console window open until the user presses Enter
            Console.ReadLine();
        }
    }
}
