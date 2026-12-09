namespace ConsoleAppConstructorChain {
    class Program {
        static void Main(string[] args) {
            // Create two constant variables
            const string const1 = "Your name is: ";
            const string const2 = "Your favorite number is: ";

            // Ask user for their favorite number
            Console.WriteLine("Enter your name or favorite number: ");

            // implicit variable using var
            var answer = Console.ReadLine();

            if (float.TryParse(answer, out float value)) {
                Console.WriteLine(const2);
                Chain newChain = new Chain(value);
                Console.ReadLine();
            } else {
                Console.WriteLine(const1);
                Chain newChain = new Chain(answer);
                Console.ReadLine();
            }
        }
    }
}
