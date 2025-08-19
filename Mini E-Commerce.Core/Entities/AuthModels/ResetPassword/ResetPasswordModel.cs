using System.ComponentModel.DataAnnotations;

namespace Mini_E_Commerce.Core.Entities.AuthModels.ResetPassword
{
    public class ResetPasswordModel
    {
        [Required,DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Required]
        public string Token { get; set; }
        [Required, DataType(DataType.Password)]
        public string NewPassword { get; set; }
    }
}
