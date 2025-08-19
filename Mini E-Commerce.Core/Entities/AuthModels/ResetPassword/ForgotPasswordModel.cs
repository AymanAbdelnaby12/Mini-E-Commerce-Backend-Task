using System.ComponentModel.DataAnnotations;

namespace Mini_E_Commerce.Core.Entities.AuthModels.ResetPassword
{
    public class ForgotPasswordModel
    {
        [Required, DataType(DataType.EmailAddress)]
        public string Email { get; set; }
    }
}
