using System.ComponentModel.DataAnnotations;

namespace SchoolApp.Models
{
    public class ModuleSelection
    {
        [Key]
        public int ModuleSelectionId { get; set; }
        public Student? Student { get; set; }
        public Module? Module { get; set; }
    }
}
