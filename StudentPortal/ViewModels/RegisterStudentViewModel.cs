using System.ComponentModel.DataAnnotations;

namespace StudentPortal.ViewModels
{
    public class RegisterStudentViewModel
    {
        [Required]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
        public string Password { get; set; }


        [Required(ErrorMessage = "You must accept the Terms of Use.")]
        [Display(Name = "I accept the Terms of Use")]

        //[Required(ErrorMessage = "You must accept the Terms of Use.")]
        [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the Terms of Use.")]
        public bool TermsAccepted { get; set; }

    }

}





