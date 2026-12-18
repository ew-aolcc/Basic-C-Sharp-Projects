using System;
using System.Collections.Generic;
using System.Text;

namespace StudentApp {

    // Model/Students: Describes mapping to the ORM.
    public class Student {
        // EF will recognizes this as the primary key by convention.
        public int Id { get; set; }

        public string FirstName { get; set; } = "";

        public string LastName { get; set; } = "";

        public DateTime EnrollmentDate { get; set; }
    }
}
