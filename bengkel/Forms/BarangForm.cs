using bengkel.Helpers;
using bengkel.Models;
using bengkel.Services;

namespace bengkel.Forms
{
    public class BarangForm : Form
    {
        private readonly BarangService _barangService;
        private Barang? _selectedBarang;

        private static readonly Color CNavy    = Color.FromArgb(15,  32,  65);
        private static readonly Color CCrimson = Color.FromArgb(214, 40,  57);
        private static readonly Color CBg      = Color.FromArgb(240, 244, 250);

        public BarangForm()
        {
            _barangService = new BarangService();
            Build();
            LoadBarangData();
        }

        private void Build()
        {
            Text          = "Data Barang";
            ClientSize    = new Size(1060, 640);
            MinimumSize   = new Size(820, 500);
            BackColor     = CBg;
            Font          = new Font("Segoe UI", 10F);
            AutoScaleMode = AutoScaleMode.Font;

            // ── Header ───────────────────────────────────────────────────────
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = CNavy };
            lblTitle = new Label
            {
                Text      = "📦  Data Barang",
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 16F, FontStyle.Bold),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(16, 0, 0, 0)
            };
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 3, BackColor = CCrimson });

            // ── Input form panel ─────────────────────────────────────────────
            var panelForm = new Panel { Dock = DockStyle.Top, Height = 192, BackColor = Color.White };
            panelForm.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(215, 220, 230) });

            // Row 1: labels y=14, inputs y=34
            AddLbl(panelForm, "Kode Barang",  16, 14);
            AddLbl(panelForm, "Nama Barang", 180, 14);
            AddLbl(panelForm, "Harga Beli",  450, 14);
            AddLbl(panelForm, "Harga Jual",  620, 14);
            AddLbl(panelForm, "Stok",        790, 14);
            txtKodeBarang = AddTxt(panelForm,  16, 34, 150);
            txtNamaBarang = AddTxt(panelForm, 180, 34, 255);
            txtHargaBeli  = AddTxt(panelForm, 450, 34, 155);
            txtHargaJual  = AddTxt(panelForm, 620, 34, 155);
            txtStok       = AddTxt(panelForm, 790, 34, 110);

            // Row 2: labels y=88, inputs y=108
            AddLbl(panelForm, "Satuan",   16, 88);
            AddLbl(panelForm, "Kategori", 180, 88);
            txtSatuan   = AddTxt(panelForm,  16, 108, 150);
            txtKategori = AddTxt(panelForm, 180, 108, 150);

            // Action buttons aligned with row-2 inputs
            btnTambah = AddBtn(panelForm, "+ Tambah", Color.FromArgb(39, 174,  96), Color.FromArgb(30, 132,  73), 355, 106);
            btnUpdate = AddBtn(panelForm, "✎ Update",  Color.FromArgb(41, 128, 185), Color.FromArgb(31,  97, 141), 475, 106);
            btnHapus  = AddBtn(panelForm, "✕ Hapus",   CCrimson,                     Color.FromArgb(160,  20,  30), 595, 106);
            btnBatal  = AddBtn(panelForm, "↩ Batal",   Color.FromArgb(110, 110, 110), Color.FromArgb(70,  70,  70), 715, 106);
            btnUpdate.Enabled = false;
            btnHapus.Enabled  = false;
            btnTambah.Click += btnTambah_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnHapus.Click  += btnHapus_Click;
            btnBatal.Click  += btnBatal_Click;

            // ── Search bar ───────────────────────────────────────────────────
            var panelSearch = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = CBg };
            txtSearch = new TextBox
            {
                Location        = new Point(16, 12),
                Size            = new Size(320, 30),
                Font            = new Font("Segoe UI", 11F),
                PlaceholderText = "🔍  Cari nama / kode barang..."
            };
            txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) btnSearch_Click(txtSearch, e); };
            btnSearch = new Button
            {
                Text      = "Cari",
                Location  = new Point(346, 11),
                Size      = new Size(90, 30),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.MouseEnter += (_, _) => btnSearch.BackColor = Color.FromArgb(31, 97, 141);
            btnSearch.MouseLeave += (_, _) => btnSearch.BackColor = Color.FromArgb(41, 128, 185);
            btnSearch.Click += btnSearch_Click;
            panelSearch.Controls.AddRange(new Control[] { txtSearch, btnSearch });

            // ── DataGridView ─────────────────────────────────────────────────
            dgvBarang = new DataGridView
            {
                Dock                            = DockStyle.Fill,
                AllowUserToAddRows              = false,
                AllowUserToDeleteRows           = false,
                AutoSizeColumnsMode             = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor                 = Color.White,
                BorderStyle                     = BorderStyle.None,
                ColumnHeadersHeightSizeMode     = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                ReadOnly                        = true,
                RowHeadersVisible               = false,
                SelectionMode                   = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles       = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(245, 248, 250) }
            };
            dgvBarang.RowTemplate.Height = 36;
            dgvBarang.ColumnHeadersDefaultCellStyle.BackColor = CNavy;
            dgvBarang.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBarang.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvBarang.SelectionChanged += dgvBarang_SelectionChanged;

            // Dock order: Fill first, then Top panels last→first
            Controls.Add(dgvBarang);
            Controls.Add(panelSearch);
            Controls.Add(panelForm);
            Controls.Add(pnlHeader);
        }

        // ── Factory helpers ──────────────────────────────────────────────────
        private static void AddLbl(Panel p, string text, int x, int y)
            => p.Controls.Add(new Label
            {
                Text = text, Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(80, 80, 80),
                Location = new Point(x, y), AutoSize = true
            });

        private static TextBox AddTxt(Panel p, int x, int y, int w)
        {
            var tb = new TextBox { Location = new Point(x, y), Size = new Size(w, 30), Font = new Font("Segoe UI", 10F) };
            p.Controls.Add(tb);
            return tb;
        }

        private static Button AddBtn(Panel p, string text, Color back, Color hover, int x, int y)
        {
            var btn = new Button
            {
                Text = text, Location = new Point(x, y), Size = new Size(110, 30),
                BackColor = back, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (_, _) => btn.BackColor = hover;
            btn.MouseLeave += (_, _) => btn.BackColor = back;
            p.Controls.Add(btn);
            return btn;
        }

        private void LoadBarangData()
        {
            try
            {
                var barangs = _barangService.GetAllBarang();
                dgvBarang.DataSource = null;
                dgvBarang.DataSource = barangs;
                
                if (dgvBarang.Columns.Contains("CreatedAt"))
                    dgvBarang.Columns["CreatedAt"]!.Visible = false;
                if (dgvBarang.Columns.Contains("UpdatedAt"))
                    dgvBarang.Columns["UpdatedAt"]!.Visible = false;
            }
            catch (Exception ex)
            {
                Logger.LogError("Error loading barang data", ex);
                Validator.ShowError("Gagal memuat data barang");
            }
        }

        private void ClearForm()
        {
            txtKodeBarang.Clear();
            txtNamaBarang.Clear();
            txtHargaBeli.Clear();
            txtHargaJual.Clear();
            txtStok.Clear();
            txtSatuan.Clear();
            txtKategori.Clear();
            _selectedBarang = null;
            btnTambah.Enabled = true;
            btnUpdate.Enabled = false;
            btnHapus.Enabled = false;
        }

        private void btnTambah_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                var barang = new Barang
                {
                    KodeBarang = txtKodeBarang.Text.Trim(),
                    NamaBarang = txtNamaBarang.Text.Trim(),
                    HargaBeli = decimal.Parse(txtHargaBeli.Text),
                    HargaJual = decimal.Parse(txtHargaJual.Text),
                    Stok = int.Parse(txtStok.Text),
                    Satuan = string.IsNullOrWhiteSpace(txtSatuan.Text) ? null : txtSatuan.Text.Trim(),
                    Kategori = string.IsNullOrWhiteSpace(txtKategori.Text) ? null : txtKategori.Text.Trim()
                };

                if (_barangService.AddBarang(barang))
                {
                    Validator.ShowSuccess("Barang berhasil ditambahkan");
                    ClearForm();
                    LoadBarangData();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error adding barang", ex);
                Validator.ShowError(ex.Message);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_selectedBarang == null) return;
                if (!ValidateInput()) return;

                _selectedBarang.KodeBarang = txtKodeBarang.Text.Trim();
                _selectedBarang.NamaBarang = txtNamaBarang.Text.Trim();
                _selectedBarang.HargaBeli = decimal.Parse(txtHargaBeli.Text);
                _selectedBarang.HargaJual = decimal.Parse(txtHargaJual.Text);
                _selectedBarang.Stok = int.Parse(txtStok.Text);
                _selectedBarang.Satuan = string.IsNullOrWhiteSpace(txtSatuan.Text) ? null : txtSatuan.Text.Trim();
                _selectedBarang.Kategori = string.IsNullOrWhiteSpace(txtKategori.Text) ? null : txtKategori.Text.Trim();

                if (_barangService.UpdateBarang(_selectedBarang))
                {
                    Validator.ShowSuccess("Barang berhasil diupdate");
                    ClearForm();
                    LoadBarangData();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error updating barang", ex);
                Validator.ShowError(ex.Message);
            }
        }

        private void btnHapus_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_selectedBarang == null) return;

                if (!Validator.ConfirmAction($"Apakah Anda yakin ingin menghapus barang '{_selectedBarang.NamaBarang}'?"))
                    return;

                if (_barangService.DeleteBarang(_selectedBarang.Id))
                {
                    Validator.ShowSuccess("Barang berhasil dihapus");
                    ClearForm();
                    LoadBarangData();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error deleting barang", ex);
                Validator.ShowError(ex.Message);
            }
        }

        private void btnBatal_Click(object? sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    LoadBarangData();
                    return;
                }

                var barangs = _barangService.SearchBarang(keyword);
                dgvBarang.DataSource = null;
                dgvBarang.DataSource = barangs;
            }
            catch (Exception ex)
            {
                Logger.LogError("Error searching barang", ex);
                Validator.ShowError("Gagal mencari barang");
            }
        }

        private void dgvBarang_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvBarang.SelectedRows.Count > 0)
            {
                _selectedBarang = (Barang)dgvBarang.SelectedRows[0].DataBoundItem;
                txtKodeBarang.Text = _selectedBarang.KodeBarang;
                txtNamaBarang.Text = _selectedBarang.NamaBarang;
                txtHargaBeli.Text = _selectedBarang.HargaBeli.ToString();
                txtHargaJual.Text = _selectedBarang.HargaJual.ToString();
                txtStok.Text = _selectedBarang.Stok.ToString();
                txtSatuan.Text = _selectedBarang.Satuan ?? "";
                txtKategori.Text = _selectedBarang.Kategori ?? "";
                
                btnTambah.Enabled = false;
                btnUpdate.Enabled = true;
                btnHapus.Enabled = true;
            }
        }

        private bool ValidateInput()
        {
            if (!Validator.IsValidString(txtKodeBarang.Text))
            {
                Validator.ShowError("Kode barang harus diisi");
                txtKodeBarang.Focus();
                return false;
            }

            if (!Validator.IsValidString(txtNamaBarang.Text, 3))
            {
                Validator.ShowError("Nama barang minimal 3 karakter");
                txtNamaBarang.Focus();
                return false;
            }

            if (!Validator.IsValidNumber(txtHargaBeli.Text, out decimal hargaBeli) || hargaBeli <= 0)
            {
                Validator.ShowError("Harga beli tidak valid");
                txtHargaBeli.Focus();
                return false;
            }

            if (!Validator.IsValidNumber(txtHargaJual.Text, out decimal hargaJual) || hargaJual <= 0)
            {
                Validator.ShowError("Harga jual tidak valid");
                txtHargaJual.Focus();
                return false;
            }

            if (hargaJual <= hargaBeli)
            {
                Validator.ShowError("Harga jual harus lebih tinggi dari harga beli");
                txtHargaJual.Focus();
                return false;
            }

            if (!Validator.IsValidInteger(txtStok.Text, out int stok) || stok < 0)
            {
                Validator.ShowError("Stok tidak valid");
                txtStok.Focus();
                return false;
            }

            return true;
        }

        private Label       lblTitle      = null!;
        private TextBox     txtKodeBarang = null!, txtNamaBarang = null!,
                            txtHargaBeli  = null!, txtHargaJual  = null!,
                            txtStok       = null!, txtSatuan     = null!,
                            txtKategori   = null!, txtSearch     = null!;
        private Button      btnTambah     = null!, btnUpdate     = null!,
                            btnHapus      = null!, btnBatal      = null!,
                            btnSearch     = null!;
        private DataGridView dgvBarang    = null!;
    }
}
