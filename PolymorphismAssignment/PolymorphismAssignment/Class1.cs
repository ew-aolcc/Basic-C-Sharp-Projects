using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolymorphismAssignment {
    // Create an abstract class that provides the shape "Person" with two string properties: firstName and lastName
    public abstract class Person {
        // Auto-implemented property to store the person's first name
        public string firstName { get; set; }

        // Auto-implemented property to store the person's last name
        public string lastName { get; set; }

        // Abstract method signature that must be "overide" by any derived class
        // public override void SayName(){}
        public abstract void SayName();
    }
}
