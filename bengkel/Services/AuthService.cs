using bengkel.DataAccess;
using bengkel.Helpers;
using bengkel.Models;

namespace bengkel.Services
{
    public class AuthService
    {
        private readonly UserRepository _userRepository;

        public AuthService()
        {
            _userRepository = new UserRepository();
        }

        public bool Login(string username, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    return false;
                }

                var user = _userRepository.GetByUsername(username);
                
                if (user == null)
                {
                    Logger.LogWarning($"Login gagal: User tidak ditemukan - {username}");
                    return false;
                }

                if (!user.IsActive)
                {
                    Logger.LogWarning($"Login gagal: User tidak aktif - {username}");
                    return false;
                }

                if (!PasswordHelper.VerifyPassword(password, user.PasswordHash))
                {
                    Logger.LogWarning($"Login gagal: Password salah - {username}");
                    return false;
                }

                SessionManager.CurrentUser = user;
                Logger.LogInfo($"Login berhasil: {username} ({user.Role})");
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error during login: {username}", ex);
                return false;
            }
        }

        public void Logout()
        {
            if (SessionManager.CurrentUser != null)
            {
                Logger.LogInfo($"Logout: {SessionManager.CurrentUser.Username}");
            }
            SessionManager.ClearSession();
        }

        /// <summary>
        /// Ganti password user yang sedang login.
        /// Returns (success, message).
        /// </summary>
        public (bool Ok, string Message) ChangePassword(int userId, string oldPassword, string newPassword)
        {
            try
            {
                var user = _userRepository.GetByUsername(
                    SessionManager.CurrentUser?.Username ?? string.Empty);
                if (user == null)
                    return (false, "User tidak ditemukan.");

                if (!PasswordHelper.VerifyPassword(oldPassword, user.PasswordHash))
                    return (false, "Password lama salah.");

                if (newPassword.Length < 6)
                    return (false, "Password baru minimal 6 karakter.");

                string hash = PasswordHelper.HashPassword(newPassword);
                bool ok = _userRepository.UpdatePassword(userId, hash);
                if (ok)
                    Logger.LogInfo($"Password diubah: {user.Username}");
                return ok
                    ? (true,  "Password berhasil diubah.")
                    : (false, "Gagal menyimpan password baru.");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error change password", ex);
                return (false, ex.Message);
            }
        }

        public bool Register(string username, string password, string role, string namaLengkap)
        {
            try
            {
                if (!Validator.IsValidString(username, 3))
                {
                    throw new ArgumentException("Username minimal 3 karakter");
                }

                if (!Validator.IsValidString(password, 6))
                {
                    throw new ArgumentException("Password minimal 6 karakter");
                }

                if (!Validator.IsValidString(namaLengkap, 3))
                {
                    throw new ArgumentException("Nama lengkap minimal 3 karakter");
                }

                // Check if username already exists
                var existingUser = _userRepository.GetByUsername(username);
                if (existingUser != null)
                {
                    throw new ArgumentException("Username sudah digunakan");
                }

                var user = new User
                {
                    Username = username,
                    PasswordHash = PasswordHelper.HashPassword(password),
                    Role = role,
                    NamaLengkap = namaLengkap,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                return _userRepository.Insert(user);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error during registration: {username}", ex);
                throw;
            }
        }
    }
}
