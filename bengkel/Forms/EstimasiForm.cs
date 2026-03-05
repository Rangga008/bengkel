using bengkel.Helpers;
using bengkel.Models;
using bengkel.Models.Enums;
using bengkel.Services;

namespace bengkel.Forms
{
    public partial class EstimasiForm : Form
    {
        private readonly EstimasiService _estimasiService;
        private readonly SparepartService _sparepartService;
        private readonly JasaService _jasaService;
        private readonly PenjualanService _penjualanService;
        private readonly List<DetailEstimasiSparepart> _cartSP = new();
        private readonly List<DetailEstimasiService> _cartJasa = new();

        private TabControl tabMain = null!;
        // Tab Baru
        private TextBox txtNoEstimasi = null!, txtNamaCustomer = null!, txtTelepon = null!, txtNomorPlat = null!, txtKeluhan = null!, txtKeterangan = null!;
        private TextBox txtSubSP = null!, txtSubJasa = null!, txtTotal = null!;
        private DateTimePicker dtpTanggal = null!;
        private ComboBox cmbSparepart = null!, cmbJasa = null!;
        private TextBox txtJmlSP = null!, txtJmlJasa = null!, txtHargaJualSP = null!;
        private DataGridView dgvCartSP = null!, dgvCartJasa = null!;
        // Tab Daftar
        private DataGridView dgvEstimasi = null!;
        private DateTimePicker dtpStart = null!, dtpEnd = null!;

        public EstimasiForm()
        {
            _estimasiService = new EstimasiService();
            _sparepartService = new SparepartService();
            _jasaService = new JasaService();
            _penjualanService = new PenjualanService();
            InitializeFormComponents();
            LoadComboboxes();
            GenerateNomor();
        }

        private void InitializeFormComponents()
        {
            this.Text = "Estimasi Biaya";
            this.ClientSize = new Size(1060, 660);
            this.BackColor = Color.FromArgb(240, 244, 250);

            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.White };
            pnlHeader.Controls.Add(new Label { Text = "\U0001f4cb Estimasi Biaya", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 32, 65), Location = new Point(20, 18), AutoSize = true });
            pnlHeader.Controls.Add(new Panel { BackColor = Color.FromArgb(214, 40, 57), Dock = DockStyle.Bottom, Height = 3 });

            tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F) };
            this.Controls.Add(tabMain);
            this.Controls.Add(pnlHeader);

            var tabBaru = new TabPage("Buat Estimasi") { BackColor = Color.White };
            tabMain.TabPages.Add(tabBaru);
            BuildTabBaru(tabBaru);

            var tabDaftar = new TabPage("Daftar Estimasi") { BackColor = Color.White };
            tabMain.TabPages.Add(tabDaftar);
            BuildTabDaftar(tabDaftar);

            tabMain.SelectedIndexChanged += (s, e) => { if (tabMain.SelectedIndex == 1) LoadDaftar(); };
        }

        private void BuildTabBaru(TabPage tab)
        {
            AL(tab, "No Estimasi", 15, 15); txtNoEstimasi = AT(tab, 120, 12, 180, true); txtNoEstimasi.BackColor = Color.FromArgb(236, 240, 241);
            AL(tab, "Tanggal", 310, 15); dtpTanggal = new DateTimePicker { Font = new Font("Segoe UI", 10F), Location = new Point(380, 12), Size = new Size(160, 28), Format = DateTimePickerFormat.Short }; tab.Controls.Add(dtpTanggal);
            AL(tab, "Customer", 15, 50); txtNamaCustomer = AT(tab, 120, 47, 200);
            AL(tab, "Telepon", 335, 50); txtTelepon = AT(tab, 405, 47, 150);
            AL(tab, "No Plat", 570, 50); txtNomorPlat = AT(tab, 628, 47, 130);
            AL(tab, "Keluhan", 15, 85); txtKeluhan = AT(tab, 120, 82, 650);
            AL(tab, "Keterangan", 15, 120); txtKeterangan = AT(tab, 120, 117, 650);
            tab.Controls.Add(new Panel { Location = new Point(15, 155), Size = new Size(1005, 2), BackColor = Color.FromArgb(200, 200, 200) });

            // Sparepart cart
            tab.Controls.Add(new Label { Text = "\u2022 Tambah Sparepart:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(15, 165), AutoSize = true });
            AL(tab, "Sparepart", 15, 188); cmbSparepart = CB(tab, 90, 185, 155);
            cmbSparepart.SelectedIndexChanged += (s, e) => { if (cmbSparepart.SelectedItem is Sparepart sp) txtHargaJualSP.Text = sp.HargaJual.ToString("F0"); };
            AL(tab, "Jml", 253, 188); txtJmlSP = AT(tab, 280, 185, 45, false, "1");
            AL(tab, "Harga", 333, 188); txtHargaJualSP = AT(tab, 380, 185, 78);
            var btnAddSP = MB("+ Sparepart", Color.FromArgb(52, 152, 219), new Point(463, 183), 90);
            btnAddSP.Click += (s, e) => AddSparepart();
            tab.Controls.Add(btnAddSP);

            dgvCartSP = BG(new Point(15, 218), new Size(490, 150)); tab.Controls.Add(dgvCartSP);
            dgvCartSP.Columns.Add(new DataGridViewTextBoxColumn { Name = "Idx", Visible = false });
            dgvCartSP.Columns.Add(new DataGridViewTextBoxColumn { Name = "NSP", HeaderText = "Sparepart", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCartSP.Columns.Add(new DataGridViewTextBoxColumn { Name = "JmlSP", HeaderText = "Jml", Width = 55 });
            dgvCartSP.Columns.Add(new DataGridViewTextBoxColumn { Name = "HSP", HeaderText = "Harga Jual", Width = 105, DefaultCellStyle = { Format = "N0" } });
            dgvCartSP.Columns.Add(new DataGridViewTextBoxColumn { Name = "SubSP", HeaderText = "Subtotal", Width = 105, DefaultCellStyle = { Format = "N0" } });
            dgvCartSP.Columns.Add(new DataGridViewButtonColumn { Name = "DelSP", HeaderText = "", Text = "X", UseColumnTextForButtonValue = true, Width = 35 });
            dgvCartSP.CellClick += (s, e) => { if (e.RowIndex >= 0 && dgvCartSP.Columns[e.ColumnIndex].Name == "DelSP") { _cartSP.RemoveAt(e.RowIndex); RefreshCarts(); } };

            // Jasa cart
            tab.Controls.Add(new Label { Text = "\u2022 Tambah Jasa:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(525, 165), AutoSize = true });
            AL(tab, "Jasa", 525, 188); cmbJasa = CB(tab, 560, 185, 260);
            AL(tab, "Jml", 835, 188); txtJmlJasa = AT(tab, 862, 185, 50, false, "1");
            var btnAddJasa = MB("+ Jasa", Color.FromArgb(155, 89, 182), new Point(928, 183));
            btnAddJasa.Click += (s, e) => AddJasa();
            tab.Controls.Add(btnAddJasa);

            dgvCartJasa = BG(new Point(525, 218), new Size(490, 150)); tab.Controls.Add(dgvCartJasa);
            dgvCartJasa.Columns.Add(new DataGridViewTextBoxColumn { Name = "IdxJ", Visible = false });
            dgvCartJasa.Columns.Add(new DataGridViewTextBoxColumn { Name = "NJ", HeaderText = "Jasa/Service", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCartJasa.Columns.Add(new DataGridViewTextBoxColumn { Name = "JmlJ", HeaderText = "Jml", Width = 55 });
            dgvCartJasa.Columns.Add(new DataGridViewTextBoxColumn { Name = "HJ", HeaderText = "Biaya", Width = 105, DefaultCellStyle = { Format = "N0" } });
            dgvCartJasa.Columns.Add(new DataGridViewTextBoxColumn { Name = "SubJ", HeaderText = "Subtotal", Width = 100, DefaultCellStyle = { Format = "N0" } });
            dgvCartJasa.Columns.Add(new DataGridViewButtonColumn { Name = "DelJ", HeaderText = "", Text = "X", UseColumnTextForButtonValue = true, Width = 35 });
            dgvCartJasa.CellClick += (s, e) => { if (e.RowIndex >= 0 && dgvCartJasa.Columns[e.ColumnIndex].Name == "DelJ") { _cartJasa.RemoveAt(e.RowIndex); RefreshCarts(); } };

            // Summary
            int sy = 377;
            AL(tab, "Sub Sparepart:", 700, sy); txtSubSP = AT(tab, 812, sy - 3, 155, true); txtSubSP.BackColor = Color.FromArgb(236, 240, 241);
            sy += 35; AL(tab, "Sub Jasa:", 700, sy); txtSubJasa = AT(tab, 812, sy - 3, 155, true); txtSubJasa.BackColor = Color.FromArgb(236, 240, 241);
            sy += 35; AL(tab, "ESTIMASI TOTAL:", 700, sy);
            txtTotal = AT(tab, 812, sy - 3, 155, true); txtTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold); txtTotal.BackColor = Color.FromArgb(236, 240, 241);

            var btnSimpan = MB("Simpan Draft", Color.FromArgb(52, 152, 219), new Point(700, sy + 45), 140);
            btnSimpan.Click += (s, e) => SimpanEstimasi();
            tab.Controls.Add(btnSimpan);

            var btnBersih = MB("Bersihkan", Color.FromArgb(149, 165, 166), new Point(855, sy + 45), 110);
            btnBersih.Click += (s, e) => BersihkanForm();
            tab.Controls.Add(btnBersih);
        }

        private void BuildTabDaftar(TabPage tab)
        {
            tab.Controls.Add(new Label { Text = "Dari:", Font = new Font("Segoe UI", 10F), Location = new Point(15, 18), AutoSize = true });
            dtpStart = new DateTimePicker { Font = new Font("Segoe UI", 10F), Location = new Point(60, 14), Size = new Size(155, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) }; tab.Controls.Add(dtpStart);
            tab.Controls.Add(new Label { Text = "s/d:", Font = new Font("Segoe UI", 10F), Location = new Point(228, 18), AutoSize = true });
            dtpEnd = new DateTimePicker { Font = new Font("Segoe UI", 10F), Location = new Point(258, 14), Size = new Size(155, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Today }; tab.Controls.Add(dtpEnd);
            tab.Controls.Add(MB("Tampilkan",   Color.FromArgb(52, 152, 219), new Point(428, 12), 100, (s, e) => LoadDaftar()));
            tab.Controls.Add(MB("Approve",     Color.FromArgb(46, 204, 113), new Point(538, 12),  85, (s, e) => UbahStatus(EstimationStatus.Approved)));
            tab.Controls.Add(MB("Tolak",       Color.FromArgb(231, 76,  60), new Point(633, 12),  70, (s, e) => UbahStatus(EstimationStatus.Rejected)));
            tab.Controls.Add(MB("→ Penjualan", Color.FromArgb(155, 89, 182), new Point(713, 12), 125, (s, e) => ConvertToPenjualan()));
            tab.Controls.Add(MB("📊 Export",   Color.FromArgb(39, 174,  96), new Point(848, 12),  90, (s, e) => ExportHelper.ExportGridToCsv(dgvEstimasi, "Laporan_Estimasi")));
            tab.Controls.Add(MB("🖨 Print",    Color.FromArgb(52,  73,  94), new Point(948, 12),  88, (s, e) => PrintSelectedEstimasi()));
            if (SessionManager.IsAdmin)
                tab.Controls.Add(MB("🗑 Hapus", Color.FromArgb(192, 0, 0), new Point(848, 48), 110, (s, e) => HapusSelectedEstimasi()));

            dgvEstimasi = BG(new Point(15, 90), new Size(1005, 435)); tab.Controls.Add(dgvEstimasi);
        }

        // Helpers
        private Label AL(Control p, string t, int x, int y) { var l = new Label { Text = t, Font = new Font("Segoe UI", 9.5F), Location = new Point(x, y + 3), AutoSize = true }; p.Controls.Add(l); return l; }
        private TextBox AT(Control p, int x, int y, int w, bool ro = false, string v = "") { var t = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(x, y), Size = new Size(w, 27), ReadOnly = ro, Text = v }; p.Controls.Add(t); return t; }
        private ComboBox CB(Control p, int x, int y, int w) { var c = new ComboBox { Font = new Font("Segoe UI", 9.5F), DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(x, y), Size = new Size(w, 27) }; p.Controls.Add(c); return c; }
        private Button MB(string text, Color back, Point loc, int w = 95, EventHandler? click = null) { var b = new Button { Text = text, BackColor = back, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = loc, Size = new Size(w, 31), Cursor = Cursors.Hand }; b.FlatAppearance.BorderSize = 0; b.MouseEnter += (s, e) => b.BackColor = Color.FromArgb(214, 40, 57); b.MouseLeave += (s, e) => b.BackColor = back; if (click != null) b.Click += click; return b; }
        private Button MB(string text, Color back, Point loc) => MB(text, back, loc, 95);
        private DataGridView BG(Point loc, Size size) { var g = new DataGridView { Location = loc, Size = size, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle, RowHeadersVisible = false, Font = new Font("Segoe UI", 9F), MultiSelect = false, EnableHeadersVisualStyles = false, AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(245, 248, 250) } }; g.RowTemplate.Height = 30; g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 32, 65); g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); return g; }

        private void LoadComboboxes()
        {
            cmbSparepart.DataSource = _sparepartService.GetAll();
            cmbSparepart.DisplayMember = "NamaSparepart";
            cmbSparepart.ValueMember = "IdSparepart";
            cmbSparepart.SelectedIndex = -1;
            cmbJasa.DataSource = _jasaService.GetAll();
            cmbJasa.DisplayMember = "NamaService";
            cmbJasa.ValueMember = "IdService";
            cmbJasa.SelectedIndex = -1;
        }

        private void GenerateNomor() => txtNoEstimasi.Text = _estimasiService.GenerateNoEstimasi();

        private void AddSparepart()
        {
            if (cmbSparepart.SelectedItem is not Sparepart sp) { Validator.ShowError("Pilih sparepart."); return; }
            if (!int.TryParse(txtJmlSP.Text, out int jml) || jml <= 0) { Validator.ShowError("Jumlah harus positif."); return; }
            if (!decimal.TryParse(txtHargaJualSP.Text, out decimal hj) || hj <= 0) { Validator.ShowError("Harga jual tidak valid."); return; }

            // Merge if same sparepart already in cart
            var existing = _cartSP.FirstOrDefault(c => c.IdSparepart == sp.IdSparepart);
            if (existing != null)
            {
                existing.Jumlah += jml;
                existing.HargaJual = hj;
                existing.Subtotal = existing.Jumlah * hj;
            }
            else
            {
                _cartSP.Add(new DetailEstimasiSparepart { IdSparepart = sp.IdSparepart, NamaSparepart = sp.NamaSparepart, Jumlah = jml, HargaJual = hj, Subtotal = jml * hj });
            }
            RefreshCarts();
        }

        private void AddJasa()
        {
            if (cmbJasa.SelectedItem is not Models.Service svc) { Validator.ShowError("Pilih jasa."); return; }
            if (!int.TryParse(txtJmlJasa.Text, out int jml) || jml <= 0) { Validator.ShowError("Jumlah harus positif."); return; }

            // Merge if same jasa already in cart
            var existingJasa = _cartJasa.FirstOrDefault(c => c.IdService == svc.IdService);
            if (existingJasa != null)
            {
                existingJasa.Jumlah += jml;
                existingJasa.Subtotal = existingJasa.Jumlah * svc.BiayaJasa;
            }
            else
            {
                _cartJasa.Add(new DetailEstimasiService { IdService = svc.IdService, NamaService = svc.NamaService, Jumlah = jml, BiayaJasa = svc.BiayaJasa, Subtotal = jml * svc.BiayaJasa });
            }
            RefreshCarts();
        }

        private void RefreshCarts()
        {
            dgvCartSP.Rows.Clear();
            decimal subSP = 0;
            for (int i = 0; i < _cartSP.Count; i++) { var d = _cartSP[i]; dgvCartSP.Rows.Add(i, d.NamaSparepart, d.Jumlah, d.HargaJual, d.Subtotal, "X"); subSP += d.Subtotal; }
            txtSubSP.Text = subSP.ToString("N0");

            dgvCartJasa.Rows.Clear();
            decimal subJasa = 0;
            for (int i = 0; i < _cartJasa.Count; i++) { var d = _cartJasa[i]; dgvCartJasa.Rows.Add(i, d.NamaService, d.Jumlah, d.BiayaJasa, d.Subtotal, "X"); subJasa += d.Subtotal; }
            txtSubJasa.Text = subJasa.ToString("N0");
            txtTotal.Text = (subSP + subJasa).ToString("N0");
        }

        private void SimpanEstimasi()
        {
            if (_cartSP.Count == 0 && _cartJasa.Count == 0) { Validator.ShowError("Tambahkan minimal satu item."); return; }
            var estimasi = new Estimasi
            {
                NoEstimasi = txtNoEstimasi.Text,
                TanggalEstimasi = dtpTanggal.Value,
                NamaCustomer = txtNamaCustomer.Text.Trim(),
                TeleponCustomer = txtTelepon.Text.Trim(),
                NomorPlat = txtNomorPlat.Text.Trim(),
                Keluhan = txtKeluhan.Text.Trim(),
                Keterangan = txtKeterangan.Text.Trim()
            };
            var (ok, msg) = _estimasiService.Simpan(estimasi, _cartSP, _cartJasa);
            if (ok) { Validator.ShowSuccess("Estimasi berhasil disimpan.\n" + msg); BersihkanForm(); tabMain.SelectedIndex = 1; LoadDaftar(); }
            else Validator.ShowError(msg);
        }

        private void BersihkanForm()
        {
            _cartSP.Clear(); _cartJasa.Clear();
            dgvCartSP.Rows.Clear(); dgvCartJasa.Rows.Clear();
            txtNamaCustomer.Text = ""; txtTelepon.Text = ""; txtNomorPlat.Text = "";
            txtKeluhan.Text = ""; txtKeterangan.Text = "";
            txtJmlSP.Text = "1"; txtJmlJasa.Text = "1"; txtHargaJualSP.Text = "";
            txtSubSP.Text = "0"; txtSubJasa.Text = "0"; txtTotal.Text = "0";
            cmbSparepart.SelectedIndex = -1; cmbJasa.SelectedIndex = -1;
            GenerateNomor();
        }

        private void LoadDaftar()
        {
            try
            {
                var data = _estimasiService.GetAll(dtpStart.Value.Date, dtpEnd.Value.Date.AddDays(1).AddSeconds(-1));
                var dt = new System.Data.DataTable();
                dt.Columns.Add("IdEstimasi", typeof(int)); dt.Columns.Add("No Estimasi"); dt.Columns.Add("Tanggal");
                dt.Columns.Add("Customer"); dt.Columns.Add("No Plat"); dt.Columns.Add("Total", typeof(decimal)); dt.Columns.Add("Status");
                foreach (var e in data) dt.Rows.Add(e.IdEstimasi, e.NoEstimasi, e.TanggalEstimasi.ToString("dd/MM/yyyy"), e.NamaCustomer, e.NomorPlat, e.EstimasiTotal, e.StatusText);
                dgvEstimasi.DataSource = dt;
                dgvEstimasi.Columns["IdEstimasi"].Visible = false;
                if (dgvEstimasi.Columns.Contains("Total")) dgvEstimasi.Columns["Total"].DefaultCellStyle.Format = "N0";
            }
            catch (Exception ex) { Logger.LogError("Error load daftar estimasi", ex); Validator.ShowError(ex.Message); }
        }

        private Estimasi? GetSelectedEstimasi()
        {
            if (dgvEstimasi.SelectedRows.Count == 0) { Validator.ShowError("Pilih estimasi terlebih dahulu."); return null; }
            int id = Convert.ToInt32(dgvEstimasi.SelectedRows[0].Cells["IdEstimasi"].Value);
            return _estimasiService.GetById(id);
        }

        private void UbahStatus(EstimationStatus status)
        {
            var est = GetSelectedEstimasi();
            if (est == null) return;
            if (est.StatusEstimasi == status) { Validator.ShowWarning($"Status estimasi sudah {status}."); return; }
            if (!Validator.ConfirmAction($"Ubah status estimasi '{est.NoEstimasi}' menjadi {status}?")) return;
            var (ok, msg) = _estimasiService.UpdateStatus(est.IdEstimasi, status);
            if (ok) { Validator.ShowSuccess(msg); LoadDaftar(); }
            else Validator.ShowError(msg);
        }

        private void PrintSelectedEstimasi()
        {
            var est = GetSelectedEstimasi();
            if (est == null) { Validator.ShowError("Pilih baris estimasi yang ingin dicetak."); return; }
            try
            {
                var (spareparts, services) = _estimasiService.GetDetails(est.IdEstimasi);
                Helpers.PrintHelper.PrintEstimasi(est, spareparts, services);
            }
            catch (Exception ex) { Logger.LogError("Error print estimasi", ex); Validator.ShowError(ex.Message); }
        }

        private void ConvertToPenjualan()
        {
            var est = GetSelectedEstimasi();
            if (est == null) return;
            if (!est.CanConvert) { Validator.ShowError("Hanya estimasi dengan status 'Approved' dan belum dikonvert yang dapat diproses."); return; }
            if (!Validator.ConfirmAction($"Convert estimasi '{est.NoEstimasi}' menjadi transaksi penjualan?")) return;
            try
            {
                var (cOk, cMsg, penjualan, spareparts, services) = _estimasiService.ConvertToPenjualan(est.IdEstimasi);
                if (!cOk) { Validator.ShowError(cMsg); return; }
                var (ok, msg) = _penjualanService.Simpan(penjualan!, spareparts ?? new(), services ?? new());
                if (ok)
                {
                    _estimasiService.MarkConverted(est.IdEstimasi, penjualan!.IdPenjualan);
                    Validator.ShowSuccess($"Berhasil dikonvert ke penjualan!\n{msg}");
                    LoadDaftar();
                }
                else Validator.ShowError(msg);
            }
            catch (Exception ex) { Logger.LogError("Error convert estimasi", ex); Validator.ShowError(ex.Message); }
        }

        private void HapusSelectedEstimasi()
        {
            if (dgvEstimasi.SelectedRows.Count == 0) { Validator.ShowError("Pilih baris estimasi yang ingin dibatalkan."); return; }
            try
            {
                int id = Convert.ToInt32(dgvEstimasi.SelectedRows[0].Cells["IdEstimasi"].Value);
                string no = dgvEstimasi.SelectedRows[0].Cells["No Estimasi"]?.Value?.ToString() ?? $"#{id}";
                if (MessageBox.Show($"Hapus PERMANEN estimasi {no}?\nData tidak dapat dipulihkan!",
                    "Konfirmasi Hapus Permanen", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                var (ok, msg) = _estimasiService.Delete(id);
                if (ok) { Validator.ShowSuccess(msg); LoadDaftar(); }
                else Validator.ShowError(msg);
            }
            catch (Exception ex) { Logger.LogError("Error hapus estimasi", ex); Validator.ShowError(ex.Message); }
        }
    }
}
