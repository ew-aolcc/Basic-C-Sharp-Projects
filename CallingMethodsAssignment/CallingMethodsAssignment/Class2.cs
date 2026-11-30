using System;

namespace ClassMethodAssignment {

    // Divider class: divides whole numbers and remembers the last answer.
    public class Divider {

        // Property that holds the whole-number answer of the last division.
        // "private set" means only this class can change it; Main can only read it.
        public int Result { get; private set; }

        // Property that holds what was left over from the last division.
        public int Remainder { get; private set; }

        // Property that holds the divisor used in the last division,
        // so Main can show what the number was divided by.
        public int Divisor { get; private set; }

        // VOID method: returns nothing.
        // Divides the number passed to it by 2 and stores the answer
        // in the Result and Remainder properties.
        public void Divide(int number) {
            // Reuse the overloaded version below, passing 2 as the divisor,
            // so the division logic is written in only one place.
            Divide(number, 2);
        }

        // OVERLOADED version of Divide.
        // Same name, but it takes a second parameter (the divisor),
        // so the caller can divide by any number, not only 2.
        // C# picks this version when two arguments are passed in.
        public void Divide(int number, int divisor) {
           
            // Remember which divisor was used.
            Divisor = divisor;

            // Integer division: the decimal part is dropped (e.g. 7 / 2 = 3).
            Result = number / divisor;

            // Modulus (%) gives the leftover part (e.g. 7 % 2 = 1).
            Remainder = number % divisor;
        }

        // Returns true if the last division came out evenly (nothing left over).
        public bool DividedEvenly() {
            // No remainder means the number divided evenly.
            return Remainder == 0;
        }
    }
}