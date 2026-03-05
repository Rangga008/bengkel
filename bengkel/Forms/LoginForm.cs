using bengkel.Helpers;
using bengkel.Services;
using bengkel.DataAccess;

namespace bengkel.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService;

        public LoginForm()
        {
            InitializeComponent();
            _authService = new AuthService();

            // Enter key handler
            this.txtPassword.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    btnLogin_Click(s, e);
                }
            };

            // Auto-seed users jika tidak ada user di database
            this.Load += LoginForm_Load;
        }

        private void LoginForm_Load(object? sender, EventArgs e)
        {
            try
            {
                var userRepo = new UserRepository();
                var users = userRepo.GetAll(includeDeleted: false);

                Logger.LogInfo($"LoginForm_Load: Found {users.Count} active users in database");

                if (users.Count == 0)
                {
                    Logger.LogWarning("No users found in database, showing seed dialog");

                    // Tidak ada users, seed default users
                    var result = MessageBox.Show(
                        "Database tidak memiliki user. Apakah Anda ingin membuat user default?\n\n" +
                        "User yang akan dibuat:\n" +
                        "- admin / admin123 (Admin)\n" +
                        "- kasir / admin123 (Kasir)\n" +
                        "- owner / admin123 (Owner)",
                        "Setup User",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        bool success = UserSeeder.SeedDefaultUsers();

                        if (success)
                        {
                            MessageBox.Show(
                                "User default berhasil dibuat!\n\n" +
                                "Silakan login dengan:\n" +
                                "Username: admin\n" +
                                "Password: admin123",
                                "Sukses",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            txtUsername.Text = "admin";
                            txtPassword.Focus();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Gagal membuat users.\nSilakan check log file untuk detail.",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    Logger.LogInfo($"Users found: {string.Join(", ", users.Select(u => u.Username))}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error checking/seeding users", ex);
                MessageBox.Show(
                    "Gagal memeriksa database users.\n\n" + 
                    "Error: " + ex.Message + "\n\n" +
                    "Pastikan:\n" +
                    "1. SQL Server running\n" +
                    "2. Database BengkelDB exists\n" +
                    "3. Connection string correct\n\n" +
                    "Check log file untuk detail.",
                    "Error Database",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;

                if (string.IsNullOrWhiteSpace(username))
                {
                    Validator.ShowError("Username tidak boleh kosong");
                    txtUsername.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    Validator.ShowError("Password tidak boleh kosong");
                    txtPassword.Focus();
                    return;
                }

                btnLogin.Enabled = false;
                btnLogin.Text = "Loading...";
                Application.DoEvents();

                if (_authService.Login(username, password))
                {
                    this.Hide();
                    var mainForm = new MainForm();
                    mainForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    Validator.ShowError("Username atau password salah!");
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error during login", ex);
                Validator.ShowError("Terjadi kesalahan saat login. Silakan coba lagi.");
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "LOGIN";
            }
        }
    }
}
