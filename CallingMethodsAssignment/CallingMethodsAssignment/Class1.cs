using System;

namespace ClassMethodAssignment {

    // STATIC class: it cannot be instantiated with "new".
    // Its methods are called directly on the class name,
    // e.g. InputHelper.GetValidInteger("...").
    // Every member of a static class must also be static.
    public static class InputHelper {

        // Shows the prompt, then keeps asking until the user types a whole number.
        // Returns the valid integer the user entered.
        public static int GetValidInteger(string prompt) {
            // Display the message asking the user for a number.
            Console.Write(prompt);

            // Loop until a valid integer is entered.
            // Use Try Catch to prevent errors/
            while (true) {
               
                try {
                    // Read the user's input and convert it to an int.
                    int number = Convert.ToInt32(Console.ReadLine());

                    // Return the input.
                    return number;
                }
                // Runs when the input is not a whole number (e.g. "abc" or "4.5").
                catch (FormatException) {
                    Console.Write("Invalid number. Please enter a whole number: ");
                }
                // Runs when the number is too big or too small to fit in an int.
                catch (OverflowException) {
                    Console.Write("That number is too large. Please try again: ");
                }
            }
        }
    }
}