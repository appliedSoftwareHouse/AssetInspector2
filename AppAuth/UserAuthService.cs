using AppModels.Login;

namespace AppAuth;

public interface IUserAuthService
{
    public UserProfile? CurrentUser { get; set; }
    Task SignInAsync(UserProfile user);
    Task SignOutAsync();
}

public class UserAuthService(UserAuthStateProvider provider) : IUserAuthService
{
    public UserProfile? CurrentUser { get; set; } = provider.userProfile;

    public Task SignInAsync(UserProfile userProfile)
    {
        userProfile.Session = Guid.NewGuid();
        userProfile.LoginTime = DateTime.UtcNow;
        return provider.SignInAsync(userProfile);
    }

    public Task SignOutAsync() => provider.SignOutAsync();
}