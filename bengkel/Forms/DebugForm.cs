using bengkel.DataAccess;
using bengkel.Helpers;
using System.Text;

namespace bengkel.Forms
{
    public partial class DebugForm : Form
    {
        private TextBox txtResults;
        private Button btnCheckUsers;
        private Button btnTestPassword;
        private Button btnCreateUsers;
        private Button btnClearUsers;
        private TextBox txtTestUsername;
        private TextBox txtTestPassword;

        public DebugForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Debug Tool - User Database";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Title
            var lblTitle = new Label
            {
                Text = "Database User Debug Tool",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(400, 30)
            };

            // Buttons
            btnCheckUsers = new Button
            {
                Text = "1. Check Users in DB",
                Location = new Point(20, 70),
                Size = new Size(180, 40),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCheckUsers.Click += BtnCheckUsers_Click;

            btnCreateUsers = new Button
            {
                Text = "2. Create Default Users",
                Location = new Point(220, 70),
                Size = new Size(180, 40),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCreateUsers.Click += BtnCreateUsers_Click;

            btnClearUsers = new Button
            {
                Text = "3. Clear All Users",
                Location = new Point(420, 70),
                Size = new Size(180, 40),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnClearUsers.Click += BtnClearUsers_Click;

            // Test Login Section
            var lblTest = new Label
            {
                Text = "Test Login:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, 130),
                Size = new Size(150, 25)
            };

            var lblUsername = new Label
            {
                Text = "Username:",
                Location = new Point(20, 165),
                Size = new Size(100, 20)
            };

            txtTestUsername = new TextBox
            {
                Location = new Point(120, 162),
                Size = new Size(150, 25),
                Text = "admin"
            };

            var lblPassword = new Label
            {
                Text = "Password:",
                Location = new Point(290, 165),
                Size = new Size(100, 20)
            };

            txtTestPassword = new TextBox
            {
                Location = new Point(390, 162),
                Size = new Size(150, 25),
                Text = "admin123"
            };

            btnTestPassword = new Button
            {
                Text = "Test Login",
                Location = new Point(560, 160),
                Size = new Size(120, 30),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnTestPassword.Click += BtnTestPassword_Click;

            // Results TextBox
            txtResults = new TextBox
            {
                Location = new Point(20, 210),
                Size = new Size(740, 340),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 10),
                ReadOnly = true,
                BackColor = Color.White
            };

            this.Controls.AddRange(new Control[] {
                lblTitle, btnCheckUsers, btnCreateUsers, btnClearUsers,
                lblTest, lblUsername, txtTestUsername, lblPassword, txtTestPassword,
                btnTestPassword, txtResults
            });
        }

        private void BtnCheckUsers_Click(object? sender, EventArgs e)
        {
            var sb = new StringBuilder();
            sb.AppendLine("===========================================");
            sb.AppendLine("CHECKING USERS IN DATABASE");
            sb.AppendLine("===========================================");
            sb.AppendLine();

            try
            {
                var userRepo = new UserRepository();
                var users = userRepo.GetAll();

                if (users.Count == 0)
                {
                    sb.AppendLine("❌ NO USERS FOUND IN DATABASE!");
                    sb.AppendLine();
                    sb.AppendLine("Database kosong. Klik 'Create Default Users' untuk membuat users.");
                }
                else
                {
                    sb.AppendLine($"✓ Found {users.Count} users:");
                    sb.AppendLine();

                    foreach (var user in users)
                    {
                        sb.AppendLine($"Username: {user.Username}");
                        sb.AppendLine($"Role: {user.Role}");
                        sb.AppendLine($"Nama: {user.NamaLengkap}");
                        sb.AppendLine($"Active: {user.IsActive}");
                        sb.AppendLine($"Hash: {user.PasswordHash.Substring(0, 30)}...");
                        sb.AppendLine($"Created: {user.CreatedAt}");
                        sb.AppendLine();
                    }
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"❌ ERROR: {ex.Message}");
                sb.AppendLine();
                sb.AppendLine("Stack Trace:");
                sb.AppendLine(ex.StackTrace);
            }

            sb.AppendLine("===========================================");
            txtResults.Text = sb.ToString();
        }

        private void BtnCreateUsers_Click(object? sender, EventArgs e)
        {
            var sb = new StringBuilder();
            sb.AppendLine("===========================================");
            sb.AppendLine("CREATING DEFAULT USERS");
            sb.AppendLine("===========================================");
            sb.AppendLine();

            try
            {
                bool success = UserSeeder.SeedDefaultUsers();

                if (success)
                {
                    sb.AppendLine("✓ DEFAULT USERS CREATED SUCCESSFULLY!");
                    sb.AppendLine();
                    sb.AppendLine("Users created:");
                    sb.AppendLine("- admin / admin123 (Admin)");
                    sb.AppendLine("- kasir / admin123 (Kasir)");
                    sb.AppendLine("- owner / admin123 (Owner)");
                    sb.AppendLine();
                    sb.AppendLine("Silakan test login dengan button 'Test Login' di atas.");
                    
                    MessageBox.Show("Users berhasil dibuat!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    sb.AppendLine("⚠ Users mungkin sudah ada atau ada error.");
                    sb.AppendLine("Cek log file untuk detail.");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"❌ ERROR: {ex.Message}");
                sb.AppendLine();
                sb.AppendLine("Stack Trace:");
                sb.AppendLine(ex.StackTrace);
            }

            sb.AppendLine("===========================================");
            txtResults.Text = sb.ToString();
        }

        private void BtnClearUsers_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "PERINGATAN: Ini akan menghapus SEMUA users dari database!\n\nApakah Anda yakin?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            var sb = new StringBuilder();
            sb.AppendLine("===========================================");
            sb.AppendLine("CLEARING ALL USERS");
            sb.AppendLine("===========================================");
            sb.AppendLine();

            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = "DELETE FROM Users";
                    int deleted = command.ExecuteNonQuery();

                    sb.AppendLine($"✓ Deleted {deleted} users from database");
                    sb.AppendLine();
                    sb.AppendLine("Database sekarang kosong.");
                    sb.AppendLine("Klik 'Create Default Users' untuk membuat users baru.");

                    MessageBox.Show($"{deleted} users dihapus", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"❌ ERROR: {ex.Message}");
                sb.AppendLine();
                sb.AppendLine("Stack Trace:");
                sb.AppendLine(ex.StackTrace);
            }

            sb.AppendLine("===========================================");
            txtResults.Text = sb.ToString();
        }

        private void BtnTestPassword_Click(object? sender, EventArgs e)
        {
            var sb = new StringBuilder();
            sb.AppendLine("===========================================");
            sb.AppendLine("TESTING LOGIN");
            sb.AppendLine("===========================================");
            sb.AppendLine();

            string username = txtTestUsername.Text.Trim();
            string password = txtTestPassword.Text;

            sb.AppendLine($"Username: {username}");
            sb.AppendLine($"Password: {password}");
            sb.AppendLine();

            try
            {
                var userRepo = new UserRepository();
                var user = userRepo.GetByUsername(username);

                if (user == null)
                {
                    sb.AppendLine($"❌ USER '{username}' NOT FOUND IN DATABASE!");
                    sb.AppendLine();
                    sb.AppendLine("User tidak ada. Pastikan user sudah dibuat.");
                }
                else
                {
                    sb.AppendLine($"✓ User found: {user.NamaLengkap} ({user.Role})");
                    sb.AppendLine($"  Active: {user.IsActive}");
                    sb.AppendLine($"  Hash: {user.PasswordHash.Substring(0, 30)}...");
                    sb.AppendLine();

                    // Test password
                    bool isValid = PasswordHelper.VerifyPassword(password, user.PasswordHash);

                    if (isValid)
                    {
                        sb.AppendLine("✓ PASSWORD MATCH! LOGIN WOULD SUCCEED!");
                        sb.AppendLine();
                        sb.AppendLine($"Login sebagai: {user.NamaLengkap}");
                        sb.AppendLine($"Role: {user.Role}");

                        MessageBox.Show(
                            $"✓ LOGIN TEST BERHASIL!\n\n" +
                            $"User: {user.NamaLengkap}\n" +
                            $"Role: {user.Role}\n\n" +
                            $"Password '{password}' adalah BENAR!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        sb.AppendLine("❌ PASSWORD TIDAK MATCH! LOGIN WOULD FAIL!");
                        sb.AppendLine();
                        sb.AppendLine("Password yang Anda masukkan SALAH.");
                        sb.AppendLine($"Coba password: admin123");

                        MessageBox.Show(
                            $"❌ PASSWORD SALAH!\n\n" +
                            $"Password '{password}' tidak cocok.\n\n" +
                            $"Untuk user default, gunakan: admin123",
                            "Login Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"❌ ERROR: {ex.Message}");
                sb.AppendLine();
                sb.AppendLine("Stack Trace:");
                sb.AppendLine(ex.StackTrace);
            }

            sb.AppendLine("===========================================");
            txtResults.Text = sb.ToString();
        }
    }
}
