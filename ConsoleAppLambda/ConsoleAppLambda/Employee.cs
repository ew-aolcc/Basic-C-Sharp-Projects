using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLambda {
    public class Employee {
        // Unique employee number.
        public int Id { get; set; }

        // Employee first name.
        public string FirstName { get; set; }

        // Employee last name.
        public string LastName { get; set; }

        // Constructor: sets all three properties when the object is created.
        public Employee(int id, string firstName, string lastName) {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
        }
    }
}
