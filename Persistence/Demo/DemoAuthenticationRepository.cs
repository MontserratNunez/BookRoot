using Application.Interfaces;
using Domain.Interfaces;

namespace Persistence.Demo
{
    /// <summary>
    /// Autenticación de la demo: sin Supabase y sin verificación de correo.
    /// Las cuentas se crean y quedan activas al instante.
    /// </summary>
    public class DemoAuthenticationRepository : IAuthenticationRepository
    {
        private const string DefaultAvatar = "/images/profile-images/default-avatar.png";
        private const string DemoToken = "demo-token"; // las cookies de sesión de Supabase no se usan en la demo

        private readonly DemoStore _s;
        private readonly ICurrentUserService _currentUser;

        public DemoAuthenticationRepository(DemoStore store, ICurrentUserService currentUser)
        {
            _s = store;
            _currentUser = currentUser;
        }

        public Task<(string? UserId, string? AccessToken)> SignUpNoEmail(string email, string password, string username, string? avatarUrl)
        {
            var p = _s.AddUser(email, password, username, string.IsNullOrWhiteSpace(avatarUrl) ? DefaultAvatar : avatarUrl);
            return Task.FromResult<(string?, string?)>(p == null ? (null, null) : (p.Id, DemoToken));
        }

        public Task<string?> SignUp(string email, string password, string username, string? avatarUrl)
        {
            var p = _s.AddUser(email, password, username, string.IsNullOrWhiteSpace(avatarUrl) ? DefaultAvatar : avatarUrl);
            return Task.FromResult(p?.Id);
        }

        public Task<(string? AccessToken, string? RefreshToken, string? UserId)> Login(string email, string password)
        {
            var id = _s.CheckLogin(email, password);
            return Task.FromResult<(string?, string?, string?)>(id == null ? (null, null, null) : (DemoToken, DemoToken, id));
        }

        public Task<bool> DeleteAccount(string userId) => Task.FromResult(_s.RemoveUser(userId));

        // En la demo no se envía ningún correo.
        public Task<bool> ResendConfirmationEmail(string email) => Task.FromResult(true);
        public Task<bool> SendPasswordResetEmail(string email) => Task.FromResult(true);

        public Task<(bool IsSuccess, string? ErrorMessage, string? AccessToken, string? RefreshToken, string? UserId)> VerifyTokenHash(string tokenHash, string type) =>
            Task.FromResult<(bool, string?, string?, string?, string?)>((false, "No disponible en modo demo.", null, null, null));

        public Task<bool> UpdatePassword(string newPassword)
        {
            var userId = _currentUser.UserId;
            return Task.FromResult(userId != null && _s.ChangePassword(userId, newPassword));
        }

        public Task<bool> UpdatePassword(string newPassword, string accessToken, string refreshToken) => Task.FromResult(false);

        public Task<bool> LogOut() => Task.FromResult(true);
    }
}
