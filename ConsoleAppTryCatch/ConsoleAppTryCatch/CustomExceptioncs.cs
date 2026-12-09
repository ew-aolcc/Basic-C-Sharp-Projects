using System;

namespace ConsoleAppTryCatch {
    public class CustomException : Exception {
        // Empty constructor: creates the exception with a default message.
        public CustomException() : base("Age must be greater than zero.") {
        }

        // Constructor with a custom message.
        // passes the message up to Exception, so it can be called via ex.Message.
        public CustomException(string message) : base(message) {
        }
    }
}