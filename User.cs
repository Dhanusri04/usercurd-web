using System.ComponentModel.DataAnnotations;

namespace UserCrudApp.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile is required")]
        [Phone(ErrorMessage = "Invalid mobile number")]
        public string Mobile { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; } = string.Empty;
    }
}
