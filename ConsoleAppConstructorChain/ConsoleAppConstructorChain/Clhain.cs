using System;

namespace ConsoleAppConstructorChain {
    public class Chain {
        string Name { get; set; }
        float Num { get; set; }

        //Constructor if one parameter, a float, is provided
        public Chain(float num1) : this(num1, "Bob") {
            Console.WriteLine(num1 + " and your default name is " + Name);
        }

        //Constructor if one parameter, a string, is provided
        public Chain(string name1) : this(36, name1) {
            Console.WriteLine(name1 + " and your default favorite number is " + Num);
        }

        //Constructor if both parameters, a string and a float, are provided
        public Chain(float num, string name) {
            Name = name;
            Num = num;
        }
    }
}