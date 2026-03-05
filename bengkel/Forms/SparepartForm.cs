using bengkel.Helpers;
using bengkel.Models;
using bengkel.Services;

namespace bengkel.Forms
{
    public partial class SparepartForm : Form
    {
        private readonly SparepartService _sparepartService;
        private int _currentPage = 1;
        private int _pageSize = 15;
        private string _searchQuery = "";

        // Controls
        private Label lblTitle = null!;
        private TextBox txtSearch = null!;
        private Button btnSearch = null!;
        private Button btnTambah = null!;
        private Button btnEdit = null!;
        private Button btnHapus = null!;
        private Button btnRefresh = null!;
        private DataGridView dgvSparepart = null!;
        private Label lblPage = null!;
        private Button btnPrev = null!;
        private Button btnNext = null!;
        private Panel panelTop = null!;
        private Panel panelBottom = null!;

        public SparepartForm()
        {
            _sparepartService = new SparepartService();
            InitializeFormComponents();
            LoadData();
        }

        private void InitializeFormComponents()
        {
            this.Text = "Manajemen Sparepart";
            this.ClientSize = new Size(1050, 620);
            this.BackColor = Color.FromArgb(240, 244, 250);

            // Header Panel
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.White };
            lblTitle = new Label
            {
                Text = "\U0001f527 Manajemen Sparepart",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 32, 65),
                Location = new Point(20, 18),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(new Panel { BackColor = Color.FromArgb(214, 40, 57), Dock = DockStyle.Bottom, Height = 3 });

            // Top Panel (toolbar)
            panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.FromArgb(240, 244, 250)
            };

            txtSearch = new TextBox
            {
                PlaceholderText = "Cari nama/kode sparepart...",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(0, 8),
                Size = new Size(280, 30)
            };
            panelTop.Controls.Add(txtSearch);
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { _currentPage = 1; _searchQuery = txtSearch.Text; LoadData(); } };

            btnSearch = CreateButton("Cari", Color.FromArgb(52, 152, 219), new Point(290, 5));
            btnSearch.Click += (s, e) => { _currentPage = 1; _searchQuery = txtSearch.Text; LoadData(); };
            panelTop.Controls.Add(btnSearch);

            btnRefresh = CreateButton("Refresh", Color.FromArgb(149, 165, 166), new Point(390, 5));
            btnRefresh.Click += (s, e) => { _currentPage = 1; _searchQuery = ""; txtSearch.Text = ""; LoadData(); };
            panelTop.Controls.Add(btnRefresh);

            var btnExport = CreateButton("📊 Export", Color.FromArgb(39, 174, 96), new Point(490, 5));
            btnExport.Click += (s, e) => ExportAllSparepart();
            panelTop.Controls.Add(btnExport);

            var btnKoreksi = new Button { Text = "🔧 Koreksi Stok", BackColor = Color.FromArgb(230, 126, 34), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(600, 5), Size = new Size(140, 35), Cursor = Cursors.Hand };
            btnKoreksi.FlatAppearance.BorderSize = 0;
            btnKoreksi.MouseEnter += (s, e) => btnKoreksi.BackColor = Color.FromArgb(214, 40, 57);
            btnKoreksi.MouseLeave += (s, e) => btnKoreksi.BackColor = Color.FromArgb(230, 126, 34);
            btnKoreksi.Click += BtnKoreksiStok_Click;
            panelTop.Controls.Add(btnKoreksi);

            btnTambah = CreateButton("+ Tambah", Color.FromArgb(46, 204, 113), new Point(750, 5));
            btnTambah.Click += btnTambah_Click;
            panelTop.Controls.Add(btnTambah);

            btnEdit = CreateButton("Edit", Color.FromArgb(241, 196, 15), new Point(860, 5));
            btnEdit.Click += btnEdit_Click;
            panelTop.Controls.Add(btnEdit);

            btnHapus = CreateButton("Hapus", Color.FromArgb(231, 76, 60), new Point(950, 5));
            btnHapus.Click += btnHapus_Click;
            panelTop.Controls.Add(btnHapus);

            // DataGridView
            dgvSparepart = new DataGridView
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
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(15, 32, 65),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    Padding = new Padding(5, 0, 0, 0)
                },
                EnableHeadersVisualStyles = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(245, 248, 250) }
            };
            dgvSparepart.RowTemplate.Height = 36;

            // Bottom Panel (pagination)
            panelBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 46,
                BackColor = Color.FromArgb(240, 244, 250)
            };

            btnPrev = CreateSmallButton("< Prev", new Point(0, 5));
            btnPrev.Click += (s, e) => { if (_currentPage > 1) { _currentPage--; LoadData(); } };
            panelBottom.Controls.Add(btnPrev);

            lblPage = new Label
            {
                Text = "Halaman 1",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(115, 10),
                AutoSize = true
            };
            panelBottom.Controls.Add(lblPage);

            btnNext = CreateSmallButton("Next >", new Point(280, 5));
            btnNext.Click += (s, e) => { _currentPage++; LoadData(); };
            panelBottom.Controls.Add(btnNext);

            // Dock order: Fill first, Bottom, Top panels, Header last
            this.Controls.Add(dgvSparepart);
            this.Controls.Add(panelBottom);
            this.Controls.Add(panelTop);
            this.Controls.Add(pnlHeader);
        }

        private Button CreateButton(string text, Color back, Point loc)
        {
            var btn = new Button
            {
                Text = text,
                BackColor = back,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = loc,
                Size = new Size(90, 34),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(214, 40, 57);
            btn.MouseLeave += (s, e) => btn.BackColor = back;
            return btn;
        }

        private Button CreateSmallButton(string text, Point loc)
        {
            var btn = new Button
            {
                Text = text,
                BackColor = Color.FromArgb(52, 73, 94),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                Location = loc,
                Size = new Size(105, 30),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(214, 40, 57);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(52, 73, 94);
            return btn;
        }

        // Export ALL data (ignores current page – bypasses pagination)
        private void ExportAllSparepart()
        {
            try
            {
                var data = string.IsNullOrWhiteSpace(_searchQuery)
                    ? _sparepartService.GetAll()
                    : _sparepartService.Search(_searchQuery);

                var dt = new System.Data.DataTable();
                dt.Columns.Add("Kode");
                dt.Columns.Add("Nama Sparepart");
                dt.Columns.Add("Kategori");
                dt.Columns.Add("Harga Beli");
                dt.Columns.Add("Harga Jual");
                dt.Columns.Add("Stok");
                dt.Columns.Add("Min Stok");
                dt.Columns.Add("Status Stok");

                foreach (var s in data)
                    dt.Rows.Add(s.KodeSparepart, s.NamaSparepart, s.Kategori ?? "",
                        s.HargaBeli.ToString("N0"), s.HargaJual.ToString("N0"),
                        s.Stok, s.MinimumStok,
                        s.IsOutOfStock ? "Habis" : s.IsLowStock ? "Menipis" : "Aman");

                ExportHelper.ExportToCsv(dt, "Daftar_Sparepart");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error export sparepart", ex);
                Validator.ShowError("Gagal export: " + ex.Message);
            }
        }

        private void LoadData()
        {
            try
            {
                List<Sparepart> data;
                if (string.IsNullOrWhiteSpace(_searchQuery))
                    data = _sparepartService.GetAll();
                else
                    data = _sparepartService.Search(_searchQuery);

                int total = data.Count;
                int totalPages = (int)Math.Ceiling(total / (double)_pageSize);
                if (totalPages < 1) totalPages = 1;
                if (_currentPage > totalPages) _currentPage = totalPages;

                var paged = data.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
                BindGrid(paged);
                lblPage.Text = $"Halaman {_currentPage} / {totalPages}  (Total: {total})";
                btnPrev.Enabled = _currentPage > 1;
                btnNext.Enabled = _currentPage < totalPages;
            }
            catch (Exception ex)
            {
                Logger.LogError("Error loading sparepart data", ex);
                Validator.ShowError("Gagal memuat data: " + ex.Message);
            }
        }

        private void BindGrid(List<Sparepart> data)
        {
            dgvSparepart.Columns.Clear();
            dgvSparepart.DataSource = null;

            var dt = new System.Data.DataTable();
            dt.Columns.Add("IdSparepart", typeof(int));
            dt.Columns.Add("Kode");
            dt.Columns.Add("Nama Sparepart");
            dt.Columns.Add("Kategori");
            dt.Columns.Add("Harga Beli", typeof(decimal));
            dt.Columns.Add("Harga Jual", typeof(decimal));
            dt.Columns.Add("Stok", typeof(int));
            dt.Columns.Add("Min Stok", typeof(int));
            dt.Columns.Add("Status Stok");

            foreach (var s in data)
            {
                dt.Rows.Add(s.IdSparepart, s.KodeSparepart, s.NamaSparepart, s.Kategori,
                    s.HargaBeli, s.HargaJual, s.Stok, s.MinimumStok,
                    s.IsOutOfStock ? "Habis" : s.IsLowStock ? "Menipis" : "Aman");
            }

            dgvSparepart.DataSource = dt;
            dgvSparepart.Columns["IdSparepart"].Visible = false;

            // Color rows by status (apply once per load, avoids stacking CellFormatting handlers)
            foreach (DataGridViewRow row in dgvSparepart.Rows)
            {
                var status = row.Cells["Status Stok"].Value?.ToString();
                if (status == "Habis") row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 238);
                else if (status == "Menipis") row.DefaultCellStyle.BackColor = Color.FromArgb(255, 249, 230);
            }

            // Format currency
            if (dgvSparepart.Columns.Contains("Harga Beli"))
                dgvSparepart.Columns["Harga Beli"].DefaultCellStyle.Format = "N0";
            if (dgvSparepart.Columns.Contains("Harga Jual"))
                dgvSparepart.Columns["Harga Jual"].DefaultCellStyle.Format = "N0";
        }

        private Sparepart? GetSelectedSparepart()
        {
            if (dgvSparepart.SelectedRows.Count == 0)
            {
                Validator.ShowError("Pilih sparepart terlebih dahulu.", "Tidak Ada Pilihan");
                return null;
            }
            int id = Convert.ToInt32(dgvSparepart.SelectedRows[0].Cells["IdSparepart"].Value);
            return _sparepartService.GetById(id);
        }

        private void btnTambah_Click(object? sender, EventArgs e)
        {
            using var dialog = new SparepartDialog();
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                var (ok1, msg1) = _sparepartService.Tambah(dialog.Result!);
                if (ok1) { Validator.ShowSuccess("Sparepart berhasil ditambahkan."); LoadData(); }
                else Validator.ShowError(msg1);
            }
        }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            var sp = GetSelectedSparepart();
            if (sp == null) return;
            using var dialog = new SparepartDialog(sp);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                var (ok2, msg2) = _sparepartService.Update(dialog.Result!);
                if (ok2) { Validator.ShowSuccess("Sparepart berhasil diperbarui."); LoadData(); }
                else Validator.ShowError(msg2);
            }
        }

        private void btnHapus_Click(object? sender, EventArgs e)
        {
            var sp = GetSelectedSparepart();
            if (sp == null) return;
            if (!Validator.ConfirmAction($"Hapus sparepart '{sp.NamaSparepart}'?")) return;
            var (ok3, msg3) = _sparepartService.Delete(sp.IdSparepart);
            if (ok3) { Validator.ShowSuccess("Sparepart berhasil dihapus."); LoadData(); }
            else Validator.ShowError(msg3);
        }

        private void BtnKoreksiStok_Click(object? sender, EventArgs e)
        {
            var sp = GetSelectedSparepart();
            if (sp == null) return;
            using var dlg = new QuantityInputDialog($"Koreksi stok '{sp.NamaSparepart}' (stok saat ini: {sp.Stok}):", 99999);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            var (ok, msg) = _sparepartService.KoreksiStok(sp.IdSparepart, dlg.Quantity);
            if (ok) { Validator.ShowSuccess(msg); LoadData(); }
            else Validator.ShowError(msg);
        }
    }
}
