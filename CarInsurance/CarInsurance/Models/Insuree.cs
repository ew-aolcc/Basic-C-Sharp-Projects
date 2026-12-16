using System.ComponentModel.DataAnnotations;         // Display, Range, EmailAddress, DataType
using System.ComponentModel.DataAnnotations.Schema;  // Column

namespace CarInsurance.Models {
    public class Insuree {
        // Primary key: EF uses "Id" automatically and the database fills it in
        public int Id { get; set; }

        // Display: the label shown on the page instead of "FirstName"
        // required: C# keyword (not an annotation), the value cannot be left out
        [Display(Name = "First Name")]
        public required string FirstName { get; set; }

        [Display(Name = "Last Name")]
        public required string LastName { get; set; }

        // EmailAddress: checks that the text looks like an email (has an @)
        [EmailAddress]
        [Display(Name = "Email Address")]
        public required string EmailAddress { get; set; }

        // DataType.Date: shows a date picker with no time
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        // Range: only accepts numbers from 1900 to 2100
        [Range(1900, 2100)]
        [Display(Name = "Car Year")]
        public int CarYear { get; set; }

        [Display(Name = "Car Make")]
        public required string CarMake { get; set; }

        [Display(Name = "Car Model")]
        public required string CarModel { get; set; }

        // bool: shows as a checkbox (checked = true)
        [Display(Name = "Ever had a DUI?")]
        public bool DUI { get; set; }

        // Range: stops negative tickets from lowering the quote
        [Range(0, 100)]
        [Display(Name = "Speeding Tickets")]
        public int SpeedingTickets { get; set; }

        // true = full coverage, false = liability
        [Display(Name = "Full Coverage?")]
        public bool CoverageType { get; set; }

        // Column: the database type, 18 digits in total with 2 after the decimal point
        // DataType.Currency: shows the value as money, such as $75.00
        [Column(TypeName = "decimal(18,2)")]
        [DataType(DataType.Currency)]
        [Display(Name = "Quote")]
        public decimal Quote { get; set; }
    }
}