namespace ConsoleAppMainMethod {
    class Program {
        static void Main(string[] args) {
            Console.WriteLine("=============");
            Console.WriteLine("Method Overloading");
            Console.WriteLine("=============");
            // Instantiate the MathMethods2 class
            MathMethods2 math1 = new MathMethods2();

            // Call the first method with an int parameter
            Console.WriteLine(math1.MathOp(7));

            // Call the second method with a decimal parameter
            Console.WriteLine(math1.MathOp(7.3m));

            // Call the third method with a string parameter
            Console.WriteLine(math1.MathOp("7"));

            Console.WriteLine("=============");
            Console.WriteLine("Optional Parameters (Default Arguments)");
            Console.WriteLine("=============");

            // Instantiate MathOperation1 class
            MathOperation1 mathOp = new MathOperation1();

            // Ask the user to provide first parameter
            Console.WriteLine("Enter an integer: ");
            int num1 = Convert.ToInt32(Console.ReadLine());

            // Ask the user to provide a second parameter or press enter
            Console.WriteLine("Enter a second integer, or just press enter: ");
            try {
                // Call method with 2 parameters if both parameters are provided
                int num2 = Convert.ToInt32(Console.ReadLine());
                int results = mathOp.MathOperation(num1, num2);
                Console.WriteLine(num1 + " x " + num2 + " = " + results);
            }
            catch {
                // Call method with one parameter if only one is provided
                int results = mathOp.MathOperation(num1);
                Console.WriteLine(num1 + " x Default 1 = " + results);
            }

            Console.ReadLine();
        }
    }
}
