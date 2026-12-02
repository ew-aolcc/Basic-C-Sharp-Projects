using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace OperatorsAssignment {
    // The Employee class represents a single employee record.
    public class Employee {
        // Auto-implemented property to store the unique identifier for the employee.
        // This is the value used for equality checks.
        public int Id { get; set; }

        // Auto-implemented property to store the employee's first name.
        public string FirstName { get; set; } = string.Empty;

        // Auto-implemented to store the employee's last name.
        public string LastName { get; set; } = string.Empty;

        //  == Overloads operator.
        // Returns true when both Employee objects have the same Id.
        public static bool operator ==(Employee emp1, Employee emp2) {
            return emp1.Id == emp2.Id;
        }

        // != Overloads operator.
        // Comparison operators must be overloaded in pairs, so != is required whenever == is defined.
        // returns the opposite of the == result.
        public static bool operator !=(Employee emp1, Employee emp2) {
           // Still valid, but valid DRY.
           // return emp1.Id != emp2.Id;

            // Uses the == overloaod to keep the comparison consistent.
            return !(emp1 == emp2);
        }


        // CS0660: Type defines operator == or operator != but does not override Object.Equals(object o)
        public override bool Equals(object? obj) {
            // Check whether obj is an Employee before comparing.
            // Treat obj as an Employee (null if it is not one) and reuse the == logic.
            return obj is Employee employee && this == employee;
        }

        // CS0661: Type defines operator == or operator != but does not override Object.GetHashCode()
        public override int GetHashCode() {
            return Id.GetHashCode();
        }
    }
}
