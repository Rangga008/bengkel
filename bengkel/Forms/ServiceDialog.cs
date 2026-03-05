using bengkel.Models;

namespace bengkel.Forms
{
    public class ServiceDialog : Form
    {
        public Models.Service? Result { get; private set; }
        private readonly Models.Service? _existing;
        private TextBox txtKode = null!, txtNama = null!, txtBiaya = null!, txtWaktu = null!;

        public ServiceDialog(Models.Service? existing = null)
        {
            _existing = existing;
            this.Text = existing == null ? "Tambah Jasa" : "Edit Jasa";
            this.ClientSize = new Size(420, 280);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            int y = 20;
            txtKode = AddRow("Kode Jasa *", ref y);
            txtNama = AddRow("Nama Jasa *", ref y);
            txtBiaya = AddRow("Biaya Jasa (Rp) *", ref y);
            txtWaktu = AddRow("Est. Waktu (menit)", ref y);

            y += 10;
            var btnSimpan = MakeBtn("Simpan", Color.FromArgb(46, 204, 113), new Point(150, y));
            btnSimpan.Click += BtnSimpan_Click;
            this.Controls.Add(btnSimpan);
            var btnBatal = MakeBtn("Batal", Color.FromArgb(149, 165, 166), new Point(280, y));
            btnBatal.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            this.Controls.Add(btnBatal);
            this.ClientSize = new Size(420, y + 65);

            if (existing != null) { txtKode.Text = existing.KodeService; txtNama.Text = existing.NamaService; txtBiaya.Text = existing.BiayaJasa.ToString(); txtWaktu.Text = existing.EstimasiWaktu.ToString(); }
        }

        private TextBox AddRow(string label, ref int y)
        {
            this.Controls.Add(new Label { Text = label, Font = new Font("Segoe UI", 9.5F), Location = new Point(20, y + 3), AutoSize = true });
            var txt = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(180, y), Size = new Size(220, 28) };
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
            if (!decimal.TryParse(txtBiaya.Text, out decimal biaya)) { MessageBox.Show("Biaya tidak valid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            int.TryParse(txtWaktu.Text, out int waktu);
            Result = new Models.Service { IdService = _existing?.IdService ?? 0, KodeService = txtKode.Text.Trim(), NamaService = txtNama.Text.Trim(), BiayaJasa = biaya, EstimasiWaktu = waktu };
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
