namespace bengkel.Forms
{
    /// <summary>Simple single-line text input dialog.</summary>
    public class PasswordInputDialog : Form
    {
        public string InputValue => txtInput.Text;
        private TextBox txtInput = null!;

        public PasswordInputDialog(string prompt)
        {
            this.Text = "Input";
            this.ClientSize = new Size(380, 150);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            this.Controls.Add(new Label { Text = prompt, Font = new Font("Segoe UI", 10F), Location = new Point(20, 20), Size = new Size(340, 40), AutoSize = false });
            txtInput = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(20, 65), Size = new Size(340, 28), UseSystemPasswordChar = true };
            this.Controls.Add(txtInput);

            var btnOK = new Button { Text = "OK", BackColor = Color.FromArgb(46, 204, 113), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(130, 105), Size = new Size(100, 32), Cursor = Cursors.Hand };
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
            this.Controls.Add(btnOK);

            var btnCancel = new Button { Text = "Batal", BackColor = Color.FromArgb(149, 165, 166), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(240, 105), Size = new Size(100, 32), Cursor = Cursors.Hand };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            this.Controls.Add(btnCancel);
        }
    }
}
