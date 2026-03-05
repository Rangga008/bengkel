using bengkel.Models;

namespace bengkel.Forms
{
    public class UserDialogData
    {
        public int IdUser { get; set; }
        public string Username { get; set; } = "";
        public string PlainPassword { get; set; } = ""; // empty = unchanged (edit mode)
        public string NamaLengkap { get; set; } = "";
        public string Role { get; set; } = UserRole.Kasir;
        public string? Email { get; set; }
        public string? Telepon { get; set; }
    }

    public class UserDialog : Form
    {
        public UserDialogData? UserData { get; private set; }
        private TextBox txtUsername = null!, txtPassword = null!, txtNama = null!;
        private TextBox txtEmail = null!, txtTelepon = null!;
        private ComboBox cmbRole = null!;
        private readonly bool _isEditMode;
        private readonly int _editUserId;

        /// <summary>Tambah User mode.</summary>
        public UserDialog()
        {
            _isEditMode = false;
            BuildForm(null);
        }

        /// <summary>Edit User mode — pre-fills existing data.</summary>
        public UserDialog(User existingUser)
        {
            _isEditMode = true;
            _editUserId = existingUser.IdUser;
            BuildForm(existingUser);
        }

        private void BuildForm(User? existing)
        {
            this.Text = _isEditMode ? "Edit User" : "Tambah User";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            int y = 20;
            txtUsername = AddRow("Username *", ref y);
            txtPassword = AddRow(_isEditMode ? "Password" : "Password *", ref y, password: true);
            if (_isEditMode)
            {
                txtPassword.PlaceholderText = "kosong = tidak berubah";
            }
            txtNama = AddRow("Nama Lengkap *", ref y);

            // Role
            this.Controls.Add(new Label { Text = "Role *", Font = new Font("Segoe UI", 9.5F), Location = new Point(20, y + 3), AutoSize = true });
            cmbRole = new ComboBox { Font = new Font("Segoe UI", 10F), Location = new Point(160, y), Size = new Size(240, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new[] { UserRole.Kasir, UserRole.Admin, UserRole.Owner });
            cmbRole.SelectedIndex = 0;
            this.Controls.Add(cmbRole);
            y += 50;

            txtEmail   = AddRow("Email", ref y);
            txtTelepon = AddRow("Telepon", ref y);

            // Pre-fill for edit mode
            if (existing != null)
            {
                txtUsername.Text = existing.Username;
                txtNama.Text     = existing.NamaLengkap;
                int roleIdx = cmbRole.Items.IndexOf(existing.Role);
                cmbRole.SelectedIndex = roleIdx >= 0 ? roleIdx : 0;
                txtEmail.Text   = existing.Email ?? "";
                txtTelepon.Text = existing.Telepon ?? "";
            }

            y += 10;
            var btnSimpan = new Button { Text = "Simpan", BackColor = Color.FromArgb(46, 204, 113), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(150, y), Size = new Size(120, 36), Cursor = Cursors.Hand };
            btnSimpan.FlatAppearance.BorderSize = 0;
            btnSimpan.Click += BtnSimpan_Click;
            this.Controls.Add(btnSimpan);

            var btnBatal = new Button { Text = "Batal", BackColor = Color.FromArgb(149, 165, 166), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(280, y), Size = new Size(120, 36), Cursor = Cursors.Hand };
            btnBatal.FlatAppearance.BorderSize = 0;
            btnBatal.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            this.Controls.Add(btnBatal);

            this.ClientSize = new Size(420, y + 65);
        }

        private TextBox AddRow(string label, ref int y, bool password = false)
        {
            this.Controls.Add(new Label { Text = label, Font = new Font("Segoe UI", 9.5F), Location = new Point(20, y + 3), AutoSize = true });
            var txt = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(160, y), Size = new Size(240, 28), UseSystemPasswordChar = password };
            this.Controls.Add(txt);
            y += 45;
            return txt;
        }

        private void BtnSimpan_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || txtUsername.Text.Trim().Length < 3)
            { MessageBox.Show("Username minimal 3 karakter.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!_isEditMode && (string.IsNullOrWhiteSpace(txtPassword.Text) || txtPassword.Text.Length < 6))
            { MessageBox.Show("Password minimal 6 karakter.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (_isEditMode && !string.IsNullOrWhiteSpace(txtPassword.Text) && txtPassword.Text.Length < 6)
            { MessageBox.Show("Password baru minimal 6 karakter.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (string.IsNullOrWhiteSpace(txtNama.Text) || txtNama.Text.Trim().Length < 3)
            { MessageBox.Show("Nama lengkap minimal 3 karakter.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            UserData = new UserDialogData
            {
                IdUser       = _editUserId,
                Username     = txtUsername.Text.Trim(),
                PlainPassword = txtPassword.Text,  // empty string if not changed
                NamaLengkap  = txtNama.Text.Trim(),
                Role         = cmbRole.SelectedItem?.ToString() ?? UserRole.Kasir,
                Email        = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                Telepon      = string.IsNullOrWhiteSpace(txtTelepon.Text) ? null : txtTelepon.Text.Trim()
            };
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
