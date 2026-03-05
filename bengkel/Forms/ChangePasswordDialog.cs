namespace bengkel.Forms
{
    /// <summary>
    /// Dialog untuk mengganti password user yang sedang login.
    /// </summary>
    public class ChangePasswordDialog : Form
    {
        public string OldPassword     => txtOld.Text;
        public string NewPassword     => txtNew.Text;
        public string ConfirmPassword => txtConfirm.Text;

        private TextBox txtOld     = null!;
        private TextBox txtNew     = null!;
        private TextBox txtConfirm = null!;

        public ChangePasswordDialog()
        {
            this.Text            = "Ganti Password";
            this.ClientSize      = new Size(400, 265);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition   = FormStartPosition.CenterParent;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.BackColor       = Color.White;

            this.Controls.Add(new Label { Text = "Password Lama:", Font = new Font("Segoe UI", 9.5F), Location = new Point(20, 18), AutoSize = true });
            txtOld = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(20, 38), Size = new Size(360, 28), UseSystemPasswordChar = true };
            this.Controls.Add(txtOld);

            this.Controls.Add(new Label { Text = "Password Baru:", Font = new Font("Segoe UI", 9.5F), Location = new Point(20, 78), AutoSize = true });
            txtNew = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(20, 98), Size = new Size(360, 28), UseSystemPasswordChar = true };
            this.Controls.Add(txtNew);

            this.Controls.Add(new Label { Text = "Konfirmasi Password Baru:", Font = new Font("Segoe UI", 9.5F), Location = new Point(20, 138), AutoSize = true });
            txtConfirm = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(20, 158), Size = new Size(360, 28), UseSystemPasswordChar = true };
            this.Controls.Add(txtConfirm);

            var btnOK = new Button
            {
                Text = "Ganti Password",
                BackColor = Color.FromArgb(46, 204, 113), FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(80, 205), Size = new Size(140, 34), Cursor = Cursors.Hand
            };
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.Click += BtnOK_Click;
            this.Controls.Add(btnOK);

            var btnCancel = new Button
            {
                Text = "Batal",
                BackColor = Color.FromArgb(149, 165, 166), FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(235, 205), Size = new Size(100, 34), Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }

        private void BtnOK_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(OldPassword) || string.IsNullOrWhiteSpace(NewPassword) || string.IsNullOrWhiteSpace(ConfirmPassword))
            { MessageBox.Show("Semua field harus diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (NewPassword.Length < 6)
            { MessageBox.Show("Password baru minimal 6 karakter.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (NewPassword != ConfirmPassword)
            { MessageBox.Show("Password baru dan konfirmasi tidak cocok.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
