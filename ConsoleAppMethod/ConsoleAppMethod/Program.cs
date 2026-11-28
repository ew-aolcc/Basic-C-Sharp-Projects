using System;

namespace ConsoleAppMethod {
    class Program {

        static void Main(string[] args) {
            // Create an object of the SimpleMath class so we can call its methods
            SimpleMath math = new SimpleMath();

            double num1 = GetValidNumber("\nEnter the first number: ");
            string op = GetValidOperator("Enter an operator (+, *, /): ");
            double num2 = GetValidNumber("Enter the second number: ");

            double result = 0;

            // Call the matching method based on the operator the user entered
            switch (op) {
                case "+":
                    // SimpleMath.Addition(num1, num2) if methods is static
                    result = math.Addition(num1, num2);
                    break;
                case "*":
                    result = math.Multiplication(num1, num2);
                    break;
                case "/":
                    result = math.Division(num1, num2);
                    break;
            }

            // Display the result
            Console.WriteLine($"\n{num1} {op} {num2} = {result}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static double GetValidNumber(string prompt) {
            Console.Write(prompt);

            // Flag to check if number is valid
            bool isValid = false;

            // Give number a starting value so the compiler knows it is assigned
            double number = 0;

            while (!isValid) {
                // Using a try/catch block to catch potential error.
                try {
                    number = double.Parse(Console.ReadLine());

                    // If statement to check if the user entered 0
                    if (number == 0) {
                        Console.Write("Please enter a number other than 0: ");
                    }
                    else {
                        isValid = true;
                    }

                }
                // Catch block to display error message for string input
                catch (FormatException) {
                    Console.Write("Invalid number. Please try again: ");
                }
            }

            return number;
        }

        static string GetValidOperator(string prompt) {
            Console.Write(prompt);
            while (true) {
                string input = Console.ReadLine();

                if (input == "+" || input == "*" || input == "/") {
                    // Break the loop
                    return input;
                }

                Console.Write("Invalid operator. Please enter +, *, or /: ");
            }
        }
    }
}