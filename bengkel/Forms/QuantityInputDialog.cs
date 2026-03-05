namespace bengkel.Forms
{
    /// <summary>Simple numeric quantity input dialog.</summary>
    public class QuantityInputDialog : Form
    {
        public int Quantity { get; private set; }
        private TextBox txtQty = null!;

        public QuantityInputDialog(string prompt, int max)
        {
            this.Text = "Masukkan Jumlah";
            this.ClientSize = new Size(360, 155);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            this.Controls.Add(new Label { Text = prompt, Font = new Font("Segoe UI", 9.5F), Location = new Point(15, 18), Size = new Size(330, 40), AutoSize = false });
            txtQty = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(15, 62), Size = new Size(328, 28), Text = "1" };
            this.Controls.Add(txtQty);
            txtQty.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Confirm(max); };

            var btnOK = new Button { Text = "OK", BackColor = Color.FromArgb(46, 204, 113), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(115, 105), Size = new Size(100, 32), Cursor = Cursors.Hand };
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.Click += (s, e) => Confirm(max);
            this.Controls.Add(btnOK);

            var btnCancel = new Button { Text = "Batal", BackColor = Color.FromArgb(149, 165, 166), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(226, 105), Size = new Size(100, 32), Cursor = Cursors.Hand };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            this.Controls.Add(btnCancel);
        }

        private void Confirm(int max)
        {
            if (!int.TryParse(txtQty.Text, out int q) || q <= 0 || q > max)
            {
                MessageBox.Show($"Jumlah harus antara 1 dan {max}.", "Input Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Quantity = q;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
