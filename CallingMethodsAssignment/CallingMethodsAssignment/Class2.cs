using System;

namespace ClassMethodAssignment {

    // Divider class: holds methods that divide whole numbers.
    public class Divider {

        // Property that stores the answer from DivideByTwo.
        // "private set" on this class can access it.
        public int Result { get; private set; }

        // Stoe the result for later.
        public void DivideByTwo(int number) {
            Result = number / 2;
        }

        // Method with out parameters.
        // It divides the number by 2 and hands back two values at once
        // through the "out" parameters: the quotient and the remainder.
        // It also returns a bool: true if the number is even.
        public bool SplitInHalf(int number, out int quotient, out int remainder) {
            // Whole-number part of the division.
            quotient = number / 2;

            // Leftover part of the division (0 for even numbers, 1 or -1 for odd).
            remainder = number % 2;

            // A number is even when nothing is left over after dividing by 2.
            return remainder == 0;
        }

        // OVERLOADED version of SplitInHalf.
        // Same name, but it takes an extra "divisor" parameter,
        // so the caller can divide by any number instead of only 2.
        // C# picks this version when three values plus two outs are passed in.
        public bool SplitInHalf(int number, int divisor, out int quotient, out int remainder) {
            // Whole-number part of number divided by divisor.
            quotient = number / divisor;

            // Leftover part of number divided by divisor.
            remainder = number % divisor;

            // True when the number divides evenly by the divisor.
            return remainder == 0;
        }
    }
}