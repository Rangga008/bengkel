using bengkel.Models;

namespace bengkel.Forms
{
    public class SparepartDialog : Form
    {
        public Sparepart? Result { get; private set; }
        private readonly Sparepart? _existing;

        private TextBox txtKode = null!;
        private TextBox txtNama = null!;
        private TextBox txtKategori = null!;
        private TextBox txtHargaBeli = null!;
        private TextBox txtHargaJual = null!;
        private TextBox txtStok = null!;
        private TextBox txtMinStok = null!;
        private Button btnSimpan = null!;
        private Button btnBatal = null!;

        public SparepartDialog(Sparepart? existing = null)
        {
            _existing = existing;
            InitializeFormComponents();
            if (existing != null) PopulateForm(existing);
        }

        private void InitializeFormComponents()
        {
            this.Text = _existing == null ? "Tambah Sparepart" : "Edit Sparepart";
            this.ClientSize = new Size(420, 460);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            int y = 20;
            int labelX = 20, inputX = 150, inputW = 240;

            txtKode = AddRow("Kode Sparepart *", ref y, labelX, inputX, inputW);
            txtNama = AddRow("Nama Sparepart *", ref y, labelX, inputX, inputW);
            txtKategori = AddRow("Kategori", ref y, labelX, inputX, inputW);
            txtHargaBeli = AddRow("Harga Beli (Rp) *", ref y, labelX, inputX, inputW);
            txtHargaJual = AddRow("Harga Jual (Rp) *", ref y, labelX, inputX, inputW);
            txtStok = AddRow("Stok Awal", ref y, labelX, inputX, inputW);
            txtMinStok = AddRow("Minimum Stok", ref y, labelX, inputX, inputW);

            y += 15;
            btnSimpan = new Button
            {
                Text = "Simpan",
                BackColor = Color.FromArgb(46, 204, 113),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(150, y),
                Size = new Size(120, 38),
                Cursor = Cursors.Hand
            };
            btnSimpan.FlatAppearance.BorderSize = 0;
            btnSimpan.Click += btnSimpan_Click;
            this.Controls.Add(btnSimpan);

            btnBatal = new Button
            {
                Text = "Batal",
                BackColor = Color.FromArgb(149, 165, 166),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(280, y),
                Size = new Size(120, 38),
                Cursor = Cursors.Hand
            };
            btnBatal.FlatAppearance.BorderSize = 0;
            btnBatal.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(btnBatal);

            this.ClientSize = new Size(420, y + 70);
        }

        private TextBox AddRow(string label, ref int y, int labelX, int inputX, int inputW)
        {
            this.Controls.Add(new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(labelX, y + 3),
                AutoSize = true
            });
            var txt = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(inputX, y),
                Size = new Size(inputW, 28)
            };
            this.Controls.Add(txt);
            y += 45;
            return txt;
        }

        private void PopulateForm(Sparepart s)
        {
            txtKode.Text = s.KodeSparepart;
            txtNama.Text = s.NamaSparepart;
            txtKategori.Text = s.Kategori;
            txtHargaBeli.Text = s.HargaBeli.ToString();
            txtHargaJual.Text = s.HargaJual.ToString();
            txtStok.Text = s.Stok.ToString();
            txtMinStok.Text = s.MinimumStok.ToString();
        }

        private void btnSimpan_Click(object? sender, EventArgs e)
        {
            // Strip thousand-separator dots and convert comma decimal to dot (Indonesian format: 900.000 or 900,50)
            string hargaBeliStr = txtHargaBeli.Text.Trim().Replace(".", "").Replace(",", ".");
            string hargaJualStr = txtHargaJual.Text.Trim().Replace(".", "").Replace(",", ".");

            if (!decimal.TryParse(hargaBeliStr, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out decimal hargaBeli) ||
                !decimal.TryParse(hargaJualStr, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out decimal hargaJual))
            {
                MessageBox.Show("Periksa kembali input harga.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Stok & MinStok: default to 0 if empty or non-numeric
            if (!int.TryParse(txtStok.Text.Trim(), out int stok)) stok = 0;
            if (!int.TryParse(txtMinStok.Text.Trim(), out int minStok)) minStok = 0;

            Result = new Sparepart
            {
                IdSparepart = _existing?.IdSparepart ?? 0,
                KodeSparepart = txtKode.Text.Trim(),
                NamaSparepart = txtNama.Text.Trim(),
                Kategori = txtKategori.Text.Trim(),
                HargaBeli = hargaBeli,
                HargaJual = hargaJual,
                Stok = stok,
                MinimumStok = minStok
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
