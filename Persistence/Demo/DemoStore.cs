using Domain.Entities;
using System.Reflection;
using System.Security.Cryptography;

namespace Persistence.Demo
{
    /// <summary>
    /// Almacén 100% en memoria del modo demo. Vive solo mientras el proceso está en marcha:
    /// al reiniciar el contenedor todo vuelve al estado inicial del <see cref="DemoSeeder"/>.
    /// </summary>
    public class DemoStore
    {
        /// <summary>Bloqueo único para todas las colecciones (es una demo, no hace falta más fino).</summary>
        public readonly object Sync = new();

        public readonly List<Profile> Profiles = new();
        public readonly List<BookMetadata> Books = new();
        public readonly List<Interaction> Interactions = new();
        public readonly List<BookList> Lists = new();
        public readonly List<Follow> Follows = new();
        public readonly List<Achievement> Achievements = new();
        public readonly List<UserAchievement> UserAchievements = new();

        private readonly Dictionary<string, Credential> _credentials = new();

        private sealed record Credential(string UserId, byte[] Salt, byte[] Hash);

        public static string NewId() => Guid.NewGuid().ToString();

        /// <summary>Crea cuenta + perfil sin verificar el correo. Devuelve null si el email o el usuario ya existen.</summary>
        public Profile? AddUser(string email, string password, string username, string? avatarUrl, string? bio = null, DateTime? createdAt = null)
        {
            lock (Sync)
            {
                var key = email.Trim().ToLowerInvariant();
                if (_credentials.ContainsKey(key)) return null;
                if (Profiles.Any(p => string.Equals(p.Username, username, StringComparison.OrdinalIgnoreCase))) return null;

                var profile = new Profile
                {
                    Id = NewId(),
                    Username = username,
                    Bio = bio,
                    AvatarUrl = avatarUrl,
                    TopFourIds = new List<string>(),
                    CreatedAt = createdAt ?? DateTime.UtcNow
                };
                Profiles.Add(profile);
                SetPassword(key, profile.Id, password);
                return Clone.Of(profile);
            }
        }

        /// <summary>Devuelve el id de usuario si las credenciales son correctas.</summary>
        public string? CheckLogin(string email, string password)
        {
            lock (Sync)
            {
                if (!_credentials.TryGetValue(email.Trim().ToLowerInvariant(), out var c)) return null;
                return CryptographicOperations.FixedTimeEquals(Hash(password, c.Salt), c.Hash) ? c.UserId : null;
            }
        }

        public bool ChangePassword(string userId, string newPassword)
        {
            lock (Sync)
            {
                var entry = _credentials.FirstOrDefault(kv => kv.Value.UserId == userId);
                if (entry.Key == null) return false;
                SetPassword(entry.Key, userId, newPassword);
                return true;
            }
        }

        public bool RemoveUser(string userId)
        {
            lock (Sync)
            {
                var removed = Profiles.RemoveAll(p => p.Id == userId) > 0;
                foreach (var k in _credentials.Where(kv => kv.Value.UserId == userId).Select(kv => kv.Key).ToList())
                    _credentials.Remove(k);
                Interactions.RemoveAll(i => i.UserId == userId);
                Lists.RemoveAll(l => l.ProfileId == userId);
                Follows.RemoveAll(f => f.FollowerId == userId || f.FollowingId == userId);
                UserAchievements.RemoveAll(a => a.ProfileId == userId);
                return removed;
            }
        }

        private void SetPassword(string emailKey, string userId, string password)
        {
            var salt = RandomNumberGenerator.GetBytes(16);
            _credentials[emailKey] = new Credential(userId, salt, Hash(password, salt));
        }

        private static byte[] Hash(string password, byte[] salt) =>
            Rfc2898DeriveBytes.Pbkdf2(password, salt, 10_000, HashAlgorithmName.SHA256, 32);
    }

    /// <summary>
    /// Copia de entidades al entrar/salir del almacén, para imitar a una base de datos real:
    /// mutar un objeto leído NO cambia lo guardado hasta llamar a Update.
    /// </summary>
    internal static class Clone
    {
        public static T Of<T>(T source) where T : class, new()
        {
            var copy = new T();
            foreach (var p in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (!p.CanRead || !p.CanWrite) continue;
                var value = p.GetValue(source);
                if (value is List<string> list) value = new List<string>(list);
                p.SetValue(copy, value);
            }
            return copy;
        }
    }
}
