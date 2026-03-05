using bengkel.Models;

namespace bengkel.Forms
{
    public class SupplierDialog : Form
    {
        public Supplier? Result { get; private set; }
        private readonly Supplier? _existing;
        private TextBox txtKode = null!, txtNama = null!, txtPIC = null!, txtTelepon = null!, txtEmail = null!, txtAlamat = null!;

        public SupplierDialog(Supplier? existing = null)
        {
            _existing = existing;
            this.Text = existing == null ? "Tambah Supplier" : "Edit Supplier";
            this.ClientSize = new Size(450, 450);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            int y = 20;
            txtKode = AddRow("Kode Supplier *", ref y);
            txtNama = AddRow("Nama Supplier *", ref y);
            txtPIC = AddRow("Kontak PIC", ref y);
            txtTelepon = AddRow("Telepon", ref y);
            txtEmail = AddRow("Email", ref y);
            txtAlamat = AddRow("Alamat", ref y);

            y += 10;
            var btnSimpan = MakeBtn("Simpan", Color.FromArgb(46, 204, 113), new Point(160, y));
            btnSimpan.Click += BtnSimpan_Click;
            this.Controls.Add(btnSimpan);
            var btnBatal = MakeBtn("Batal", Color.FromArgb(149, 165, 166), new Point(290, y));
            btnBatal.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            this.Controls.Add(btnBatal);
            this.ClientSize = new Size(450, y + 65);

            if (existing != null)
            {
                txtKode.Text = existing.KodeSupplier;
                txtNama.Text = existing.NamaSupplier;
                txtPIC.Text = existing.ContactPerson;
                txtTelepon.Text = existing.Telepon;
                txtEmail.Text = existing.Email;
                txtAlamat.Text = existing.Alamat;
            }
        }

        private TextBox AddRow(string label, ref int y)
        {
            this.Controls.Add(new Label { Text = label, Font = new Font("Segoe UI", 9.5F), Location = new Point(20, y + 3), AutoSize = true });
            var txt = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(165, y), Size = new Size(265, 28) };
            this.Controls.Add(txt);
            y += 45;
            return txt;
        }

        private Button MakeBtn(string text, Color back, Point loc)
        {
            var btn = new Button { Text = text, BackColor = back, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = loc, Size = new Size(120, 36), Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void BtnSimpan_Click(object? sender, EventArgs e)
        {
            Result = new Supplier
            {
                IdSupplier = _existing?.IdSupplier ?? 0,
                KodeSupplier = txtKode.Text.Trim(),
                NamaSupplier = txtNama.Text.Trim(),
                ContactPerson = txtPIC.Text.Trim(),
                Telepon = txtTelepon.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Alamat = txtAlamat.Text.Trim()
            };
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
