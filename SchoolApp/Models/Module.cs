using System.ComponentModel.DataAnnotations;

namespace SchoolApp.Models
{
    public class Module
    {
        [Key]
        public int ModuleCode { get; set; }
        public required string ModuleName { get; set; }
        public required int ModuleCredits { get; set; }
        public required string ModuleLecturer {  get; set; }
    }
}
