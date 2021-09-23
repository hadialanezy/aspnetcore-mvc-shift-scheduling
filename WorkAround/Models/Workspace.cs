using System.ComponentModel.DataAnnotations;

namespace WorkAround.Models
{
    public class Workspace
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Sted")]
        [Required(ErrorMessage = "This field needs to be filled.")]
        public string Name { get; set; }
    }
}
