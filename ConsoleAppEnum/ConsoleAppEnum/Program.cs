using System; // Gives access to Console, Enum and Exception

namespace ConsoleAppEnum {
    // Each name is automatically given a number starting at 0
    // Ex: (Monday = 0, Tuesday = 1, ... Sunday = 6).
    public enum DaysOfWeek {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }

    class Program {
        static void Main(string[] args) {
            // Get User Input
            Console.Write("Please enter the current day of the week: ");

            
            bool isValid = false;

            // Loop untill we recive a valid input.
            while (!isValid) {
                // Use a try/catch block to handle potential errors.
                try {
                    // Read what the user typed.
                    string input = Console.ReadLine();

                    // "true" makes the match case-insensitive, ie "monday", "MONDAY".
                    // Trim() removes any extra spaces typed before or after the day.
                    // If the text does not match any day name, Enum.Parse throws an ArgumentException.
                    DaysOfWeek currentDay = (DaysOfWeek)Enum.Parse(typeof(DaysOfWeek), input.Trim(), true);

                    if (Enum.IsDefined(typeof(DaysOfWeek), currentDay)) {
                        Console.WriteLine($"Today is {currentDay}.");

                        isValid = true;
                    }

                }
                catch {
                    Console.WriteLine("Please enter an actual day of the week.");
                }
            }
        }
    }
}