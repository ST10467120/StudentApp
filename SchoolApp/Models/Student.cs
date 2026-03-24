using System.ComponentModel.DataAnnotations;

namespace SchoolApp.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        public required string StudentName { get; set; }
        public required int StudentAge { get; set; }
        [EmailAddress]
        public required string StudentEmail { get; set; }
    }
}
