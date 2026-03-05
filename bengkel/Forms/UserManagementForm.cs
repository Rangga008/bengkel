using bengkel.DataAccess;
using bengkel.Helpers;
using bengkel.Models;
using bengkel.Services;

namespace bengkel.Forms
{
    public partial class UserManagementForm : Form
    {
        private readonly AuthService _authService;
        private readonly UserRepository _userRepository;
        private DataGridView dgvUsers = null!;
        private Label lblTitle = null!;

        public UserManagementForm()
        {
            _authService = new AuthService();
            _userRepository = new UserRepository();
            InitializeFormComponents();
            LoadData();
        }

        private void InitializeFormComponents()
        {
            this.Text = "Manajemen User";
            this.ClientSize = new Size(1000, 590);
            this.BackColor = Color.FromArgb(240, 244, 250);

            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.White };
            lblTitle = new Label
            {
                Text = "\U0001f465 Manajemen User",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 32, 65),
                Location = new Point(20, 18),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(new Panel { BackColor = Color.FromArgb(214, 40, 57), Dock = DockStyle.Bottom, Height = 3 });

            var panelTop = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(240, 244, 250) };

            panelTop.Controls.Add(MakeBtn("+ Tambah User",  Color.FromArgb(46, 204, 113),  new Point(0,   5), 130, (s, e) => TambahUser()));
            panelTop.Controls.Add(MakeBtn("✏️ Edit User",   Color.FromArgb(52, 152, 219),  new Point(140, 5), 120, (s, e) => EditUser()));
            panelTop.Controls.Add(MakeBtn("Reset Password", Color.FromArgb(241, 196, 15),  new Point(270, 5), 130, (s, e) => ResetPassword()));
            panelTop.Controls.Add(MakeBtn("Non-aktifkan",   Color.FromArgb(231, 76, 60),   new Point(410, 5), 130, (s, e) => NonaktifkanUser()));
            panelTop.Controls.Add(MakeBtn("✅ Aktifkan",    Color.FromArgb(39, 174, 96),   new Point(550, 5), 120, (s, e) => AktifkanUser()));
            panelTop.Controls.Add(MakeBtn("Refresh",        Color.FromArgb(149, 165, 166), new Point(680, 5), 100, (s, e) => LoadData()));
            panelTop.Controls.Add(MakeBtn("📊 Export",      Color.FromArgb(39, 174, 96),   new Point(790, 5), 110, (s, e) => Helpers.ExportHelper.ExportGridToCsv(dgvUsers, "Daftar_User")));

            dgvUsers = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9.5F),
                MultiSelect = false,
                EnableHeadersVisualStyles = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(245, 248, 250) }
            };
            dgvUsers.RowTemplate.Height = 36;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 32, 65);
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // Dock order: Fill first, then Top panels, Header last
            this.Controls.Add(dgvUsers);
            this.Controls.Add(panelTop);
            this.Controls.Add(pnlHeader);
        }

        private Button MakeBtn(string text, Color back, Point loc, EventHandler click)
            => MakeBtn(text, back, loc, 150, click);

        private Button MakeBtn(string text, Color back, Point loc, int width, EventHandler click)
        {
            var btn = new Button { Text = text, BackColor = back, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = loc, Size = new Size(width, 34), Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(214, 40, 57);
            btn.MouseLeave += (s, e) => btn.BackColor = back;
            btn.Click += click;
            return btn;
        }

        private void LoadData()
        {
            try
            {
                var users = _userRepository.GetAll(includeDeleted: true);
                var dt = new System.Data.DataTable();
                dt.Columns.Add("IdUser", typeof(int));
                dt.Columns.Add("Username");
                dt.Columns.Add("Nama Lengkap");
                dt.Columns.Add("Role");
                dt.Columns.Add("Email");
                dt.Columns.Add("Telepon");
                dt.Columns.Add("Status");

                foreach (var u in users)
                    dt.Rows.Add(u.IdUser, u.Username, u.NamaLengkap, u.Role.ToString(), u.Email, u.Telepon,
                        u.IsDeleted ? "Non-aktif" : (u.IsActive ? "Aktif" : "Inactive"));

                dgvUsers.DataSource = dt;
                dgvUsers.Columns["IdUser"].Visible = false;

                // Color non-active rows
                foreach (DataGridViewRow row in dgvUsers.Rows)
                {
                    string? status = row.Cells["Status"].Value?.ToString();
                    row.DefaultCellStyle.BackColor = status == "Non-aktif"
                        ? Color.FromArgb(253, 237, 236)
                        : Color.White;
                    row.DefaultCellStyle.ForeColor = status == "Non-aktif"
                        ? Color.FromArgb(150, 150, 150)
                        : Color.FromArgb(15, 32, 65);
                }
            }
            catch (Exception ex) { Logger.LogError("Error loading users", ex); Validator.ShowError("Gagal memuat data: " + ex.Message); }
        }

        private User? GetSelected()
        {
            if (dgvUsers.SelectedRows.Count == 0) { Validator.ShowError("Pilih user terlebih dahulu."); return null; }
            int id = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["IdUser"].Value);
            return _userRepository.GetAll().FirstOrDefault(u => u.IdUser == id);
        }

        private void TambahUser()
        {
            using var dlg = new UserDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.UserData != null)
            {
                try
                {
                    var ok = _authService.Register(dlg.UserData.Username, dlg.UserData.PlainPassword, dlg.UserData.Role, dlg.UserData.NamaLengkap);
                    if (ok) { Validator.ShowSuccess("User berhasil ditambahkan."); LoadData(); }
                    else Validator.ShowError("Gagal menambahkan user.");
                }
                catch (Exception ex) { Validator.ShowError(ex.Message); }
            }
        }

        private void EditUser()
        {
            var user = GetSelected();
            if (user == null) return;
            if (user.IsDeleted) { Validator.ShowError("Aktifkan user terlebih dahulu sebelum mengedit."); return; }
            using var dlg = new UserDialog(user);
            if (dlg.ShowDialog(this) != DialogResult.OK || dlg.UserData == null) return;

            user.Username    = dlg.UserData.Username;
            user.NamaLengkap = dlg.UserData.NamaLengkap;
            user.Role        = dlg.UserData.Role;
            user.Email       = dlg.UserData.Email;
            user.Telepon     = dlg.UserData.Telepon;
            user.UpdatedBy   = SessionManager.CurrentUser?.IdUser;
            // Only update password if a new one was provided
            if (!string.IsNullOrWhiteSpace(dlg.UserData.PlainPassword))
                user.PasswordHash = Helpers.PasswordHelper.HashPassword(dlg.UserData.PlainPassword);

            bool ok2 = _userRepository.Update(user);
            if (ok2) { Validator.ShowSuccess($"User '{user.Username}' berhasil diperbarui."); LoadData(); }
            else Validator.ShowError("Gagal memperbarui user.");
        }

        private void ResetPassword()
        {
            var user = GetSelected();
            if (user == null) return;
            using var dlg = new PasswordInputDialog($"Reset password untuk '{user.Username}':");
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                if (string.IsNullOrWhiteSpace(dlg.InputValue) || dlg.InputValue.Length < 6)
                {
                    Validator.ShowError("Password minimal 6 karakter.");
                    return;
                }
                _userRepository.UpdatePassword(user.IdUser, PasswordHelper.HashPassword(dlg.InputValue));
                Validator.ShowSuccess("Password berhasil direset.");
            }
        }

        private void NonaktifkanUser()
        {
            var user = GetSelected();
            if (user == null) return;
            if (user.IdUser == SessionManager.CurrentUser?.IdUser) { Validator.ShowError("Tidak dapat menonaktifkan akun Anda sendiri."); return; }
            if (user.IsDeleted) { Validator.ShowError("User sudah non-aktif."); return; }
            if (!Validator.ConfirmAction($"Non-aktifkan user '{user.Username}'?")) return;
            _userRepository.SoftDelete(user.IdUser);
            Validator.ShowSuccess("User berhasil dinonaktifkan."); LoadData();
        }

        private void AktifkanUser()
        {
            var user = GetSelected();
            if (user == null) return;
            if (!user.IsDeleted) { Validator.ShowError("User sudah aktif."); return; }
            if (!Validator.ConfirmAction($"Aktifkan kembali user '{user.Username}'?")) return;
            bool ok = _userRepository.RestoreUser(user.IdUser);
            if (ok) { Validator.ShowSuccess($"User '{user.Username}' berhasil diaktifkan kembali."); LoadData(); }
            else Validator.ShowError("Gagal mengaktifkan user.");
        }
    }
}
