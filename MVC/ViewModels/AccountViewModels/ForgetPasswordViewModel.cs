using System.ComponentModel.DataAnnotations;

namespace MVC.ViewModels.AccountViewModels
{
        public class ForgetPasswordViewModel
        {
            [Required(ErrorMessage = "Email is required")]
            [EmailAddress(ErrorMessage = "Enter a valid email")]
            public string Email { get; set; } = null!;
        }
    
}
