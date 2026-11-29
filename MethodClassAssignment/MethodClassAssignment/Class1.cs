using System;

namespace MethodClassAssignment {
    public class MathHelper {
        // Create a void method that takes two integers as parameters
        public void PerformOperation(int numOne, int numTwo) {
            // Perform a math operation on the first integer
            int result = numOne * 9;

            // Display the result of the math operation (optional, good for clarity)
            Console.WriteLine("First number multiplied by 9: " + result);

            // Display the second integer to the screen
            Console.WriteLine("Second integer: " + numTwo);
        }
    }
}