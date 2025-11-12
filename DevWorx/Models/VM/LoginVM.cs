using System.ComponentModel.DataAnnotations;

namespace DevWorx.Models.VM
{
    public class LoginVM
    {
        [Required]
        [EmailAddress(ErrorMessage = "حقل الايميل مطلوب")]
        public string? Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Display(Name = "Remmber me")]
        public bool RemmberMe { get; set; }
    }
}
