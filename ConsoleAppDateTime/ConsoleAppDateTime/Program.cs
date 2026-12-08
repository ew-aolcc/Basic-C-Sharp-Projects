namespace ConsoleAppDateTime {
     class Program {
        static void Main(string[] args) {
            // Display the current data and time to the console.
            Console.WriteLine($"The current data and time is: {DateTime.Now}");

            // Variable to hold the input if no error.
            double number;

            // Ask for the user for a number.
            Console.WriteLine("\n Enter a number to see what time it will be in hours: ");


            // Keep asking until the user types a valid whole number.
            // TryParse returns false instead of crashing when the text isn't a number.
            while (!double.TryParse(Console.ReadLine(), out number)) {
                Console.Write("That's not a number. Please try again: ");
            }

            Console.WriteLine($"{number} hour(s) from now will be: {DateTime.Now.AddHours(number)}");
        }
    }
}
