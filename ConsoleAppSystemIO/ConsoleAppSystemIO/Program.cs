using System;
using System.IO;

namespace ConsoleAppSystemIO {
    class Program {
        static void Main(string[] args) {
            // Default name for the txt file
            // Example: C:\Users\awkbk4\Projects\numbers.txt
            // The file is created next to the program (in the bin folder).
            string filePath = "numbers.txt";

            // Ask the user for a number.
            Console.Write("Please enter a number: ");

            // Variable to hold the input if no error.
            double number;

            // Keep asking until the user types a valid whole number.
            // TryParse returns false instead of crashing when the text isn't a number.
            while (!double.TryParse(Console.ReadLine(), out number)) {
                Console.Write("That's not a number. Please try again: ");
            }

            
            // "true" means append, so earlier numbers are kept. The file is created if it doesn't exist.
            // "using" closes the file automatically when the block ends.
            using (StreamWriter writer = new StreamWriter(filePath, true)) {
                writer.WriteLine(number);
            }

            // Open the file again and read everything in it.
            using (StreamReader reader = new StreamReader(filePath)) {
                string contents = reader.ReadToEnd();

                // Print the file's contents back to the user.
                Console.WriteLine("\nContents of " + filePath + ":");
                Console.WriteLine(contents);
            }
        }
    }
}