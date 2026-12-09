using System;

namespace ConsoleAppTryCatch {
    class Program {
        static void Main(string[] args) {
            try {
                // Ask the user for their age.
                Console.Write("Please enter your age: ");

                
                int age = Convert.ToInt32(Console.ReadLine());

                // Zero isn't a valid age, so throw our custom exception.
                if (age == 0) {
                    throw new CustomException();
                }

                // Negative isn't a valid age, so throw our custom exception.
                if (age < 0) {
                    throw new CustomException("Age can't be negative. Please enter a number greater than 0.");
                }

                // Compute the the user age.
                int birthYear = DateTime.Now.Year - age;

                // Show the result.
                Console.WriteLine("You were born in " + birthYear + ".");
            }
            // Runs only if the CustomException was thrown (zero or negative age).
            // The order matters, it must come before catch (Exception).
            catch (CustomException ex) {
                // ex.Message is the message that was passed via throw new.
                Console.WriteLine(ex.Message);
            }
            // Default
            catch (Exception) {
                Console.WriteLine("An error occurred. Please enter your age as a whole number.");
            }
        }
    }
}