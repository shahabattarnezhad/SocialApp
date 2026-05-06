using SocialApp.Api.Models.Auth;

namespace SocialApp.Api.Interfaces;

public interface ITokenService
{
    string CreateTokenAsync(AppUser user);
}
