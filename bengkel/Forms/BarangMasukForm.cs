using bengkel.Helpers;
using bengkel.Services;

namespace bengkel.Forms
{
    public class BarangMasukForm : Form
    {
        private readonly BarangService      _barangService;
        private readonly BarangMasukService _barangMasukService;

        private static readonly Color CNavy    = Color.FromArgb(15,  32,  65);
        private static readonly Color CCrimson = Color.FromArgb(214, 40,  57);
        private static readonly Color CBg      = Color.FromArgb(240, 244, 250);

        public BarangMasukForm()
        {
            _barangService      = new BarangService();
            _barangMasukService = new BarangMasukService();
            Build();
            LoadBarang();
        }

        private void Build()
        {
            Text          = "Barang Masuk";
            ClientSize    = new Size(620, 510);
            MinimumSize   = new Size(580, 470);
            BackColor     = CBg;
            Font          = new Font("Segoe UI", 10F);
            AutoScaleMode = AutoScaleMode.Font;

            // Header
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = CNavy };
            pnlHeader.Controls.Add(new Label
            {
                Text = "\U0001f4e6  Barang Masuk", ForeColor = Color.White,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0)
            });
            pnlHeader.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 3, BackColor = CCrimson });

            // Input card
            var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            Lbl(card, "Barang",                20, 16);
            cmbBarang = new ComboBox
            {
                Location = new Point(20, 36), Size = new Size(400, 30),
                DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F)
            };
            card.Controls.Add(cmbBarang);

            Lbl(card, "Jumlah",                20, 82);
            txtJumlah = new TextBox { Location = new Point(20, 102), Size = new Size(160, 30), Font = new Font("Segoe UI", 10F) };
            card.Controls.Add(txtJumlah);

            Lbl(card, "Supplier (Opsional)",   20, 148);
            txtSupplier = new TextBox { Location = new Point(20, 168), Size = new Size(400, 30), Font = new Font("Segoe UI", 10F) };
            card.Controls.Add(txtSupplier);

            Lbl(card, "Keterangan (Opsional)", 20, 214);
            txtKeterangan = new TextBox
            {
                Location = new Point(20, 234), Size = new Size(540, 68),
                Multiline = true, Font = new Font("Segoe UI", 10F)
            };
            card.Controls.Add(txtKeterangan);

            btnSimpan = new Button
            {
                Text = "\u2714  Simpan", Location = new Point(20, 320), Size = new Size(130, 36),
                BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Cursor = Cursors.Hand
            };
            btnSimpan.FlatAppearance.BorderSize = 0;
            btnSimpan.MouseEnter += (_, _) => btnSimpan.BackColor = CCrimson;
            btnSimpan.MouseLeave += (_, _) => btnSimpan.BackColor = Color.FromArgb(39, 174, 96);
            btnSimpan.Click += btnSimpan_Click;
            card.Controls.Add(btnSimpan);

            Controls.Add(card);
            Controls.Add(pnlHeader);
        }

        private static void Lbl(Panel p, string text, int x, int y)
            => p.Controls.Add(new Label
            {
                Text = text, Location = new Point(x, y), AutoSize = true,
                Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(80, 80, 80)
            });

        private void LoadBarang()
        {
            try
            {
                var barangs = _barangService.GetAllBarang();
                cmbBarang.DataSource = barangs;
                cmbBarang.DisplayMember = "NamaBarang";
                cmbBarang.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                Logger.LogError("Error loading barang", ex);
            }
        }

        private void btnSimpan_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbBarang.SelectedItem == null)
                {
                    Validator.ShowError("Pilih barang terlebih dahulu");
                    return;
                }

                if (!Validator.IsValidInteger(txtJumlah.Text, out int jumlah) || jumlah <= 0)
                {
                    Validator.ShowError("Jumlah tidak valid");
                    return;
                }

                int barangId = (int)cmbBarang.SelectedValue!;
                string? supplier = string.IsNullOrWhiteSpace(txtSupplier.Text) ? null : txtSupplier.Text.Trim();
                string? keterangan = string.IsNullOrWhiteSpace(txtKeterangan.Text) ? null : txtKeterangan.Text.Trim();

                if (_barangMasukService.AddBarangMasuk(barangId, jumlah, supplier, keterangan))
                {
                    Validator.ShowSuccess("Barang masuk berhasil disimpan");
                    txtJumlah.Clear();
                    txtSupplier.Clear();
                    txtKeterangan.Clear();
                    LoadBarang();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error saving barang masuk", ex);
                Validator.ShowError(ex.Message);
            }
        }

        private ComboBox cmbBarang     = null!;
        private TextBox  txtJumlah     = null!, txtSupplier = null!, txtKeterangan = null!;
        private Button   btnSimpan     = null!;
    }
}
