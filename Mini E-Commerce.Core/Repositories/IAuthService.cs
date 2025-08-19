
using Mini_E_Commerce.Core.Entities.AuthModels;
using Mini_E_Commerce.Core.Entities.AuthModels.ResetPassword;
using System.IdentityModel.Tokens.Jwt;

namespace Mini_E_Commerce.Core.Repositories
{
    public interface IAuthService
    { 
        Task<AuthModel> Register(RegisterModel model);
        Task<AuthModel> Login(LoginModel model);
        Task<AuthModel> ConfirmEmail(ConfirmedEmail model);
        Task<AuthModel> ResendConfirmEmail(ResendConfirmationEmail model);
        Task<string> AddRole(AddRole role);

        Task<AuthModel> ForgotPassword(ForgotPasswordModel model);
        Task<AuthModel> ResetPassword(ResetPasswordModel model);
        Task<JwtSecurityToken> CreateJwtToken(ApplicationUser user);

    }
}
