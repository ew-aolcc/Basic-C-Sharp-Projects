using ClassMethodAssignment;
using System;

namespace ClassMethodAssignment {

    // Program class: contains Main(), where the program starts running.
    class Program {

        // Entry point of the application.
        static void Main(string[] args) {

            
            // Create an object of the Divider class so we can call its methods.
            Divider divider = new Divider();

            
            // InputHelper is static, so we call its method on the class name, without "new".
            int userNumber = InputHelper.GetValidInteger("Enter a whole number: ");

            
            // Void method to stores the answer in divider.Result.
            divider.Divide(userNumber);

            // Display the entered number divided by two.
            Console.WriteLine($"\n{userNumber} divided by 2 = {divider.Result}");

            // Show the remainder, and use a ternary  to say "even" or "odd".
            Console.WriteLine($"Remainder: {divider.Remainder} ({(divider.DividedEvenly() ? "even" : "odd")})");

            
            // Ask for a divisor using the static helper again.
            int divisor = InputHelper.GetValidInteger("\nEnter a number to divide by: ");

            // Dividing by zero is not allowed, so keep asking until it is not 0.
            while (divisor == 0) {
                // Ask again, explaining why 0 was rejected.
                divisor = InputHelper.GetValidInteger("Cannot divide by 0. Enter another number: ");
            }

            // Passing two arguments makes C# choose the overloaded Divide(int, int).
            divider.Divide(userNumber, divisor);

            // Display the result of the overloaded method.
            Console.WriteLine($"\n{userNumber} / {divider.Divisor} = {divider.Result} remainder {divider.Remainder}");

            // Tell the user whether the division came out even.
            Console.WriteLine(divider.DividedEvenly() ? "It divides evenly." : "It does not divide evenly.");

            // Keep the console window open until the user presses a key.
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}