using ClassMethodAssignment;
using System;

namespace ClassMethodAssignment {

    // Program class: contains Main(), where the program starts running.
    class Program {

        // Entry point of the application.
        static void Main(string[] args) {

            // ---- Instantiate the class ----
            // Create an object of the Divider class so we can call its methods.
            Divider divider = new Divider();

            // ---- Ask the user for a number (static class) ----
            // InputHelper is static, so we call its method on the class name, without "new".
            int userNumber = InputHelper.GetValidInteger("Enter a whole number: ");

            // ---- Call the void method ----
            // DivideByTwo returns nothing; it stores its answer in divider.Result.
            divider.DivideByTwo(userNumber);

            // Display the entered number divided by two.
            Console.WriteLine($"\n{userNumber} divided by 2 = {divider.Result}");

            // ---- Call the method with output parameters ----
            // "out int quotient" and "out int remainder" create variables that
            // the method fills in; the bool return value says if the number is even.
            bool isEven = divider.SplitInHalf(userNumber, out int quotient, out int remainder);

            // Display the two values that came back through the out parameters.
            Console.WriteLine($"Quotient: {quotient}, Remainder: {remainder}");

            // Use a ternary (?:) to print "even" or "odd" based on the returned bool.
            Console.WriteLine($"{userNumber} is {(isEven ? "even" : "odd")}.");

            // ---- Call the overloaded method ----
            // Ask for a divisor using the static helper again.
            int divisor = InputHelper.GetValidInteger("\nEnter a number to divide by: ");

            // Dividing by zero crashes the program, so keep asking until it is not 0.
            while (divisor == 0) {
                // Ask again, explaining why 0 was rejected.
                divisor = InputHelper.GetValidInteger("Cannot divide by 0. Enter another number: ");
            }

            // Passing a divisor makes C# choose the overloaded version of SplitInHalf.
            bool dividesEvenly = divider.SplitInHalf(userNumber, divisor, out int quotient2, out int remainder2);

            // Display the result of the overloaded method.
            Console.WriteLine($"\n{userNumber} / {divisor} = {quotient2} remainder {remainder2}");

            // Tell the user whether the division came out even.
            Console.WriteLine(dividesEvenly ? "It divides evenly." : "It does not divide evenly.");

            // Keep the console window open until the user presses a key.
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}