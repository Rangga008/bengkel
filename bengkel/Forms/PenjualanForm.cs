using bengkel.Helpers;
using bengkel.Models;
using bengkel.Services;

namespace bengkel.Forms
{
    public partial class PenjualanForm : Form
    {
        private readonly PenjualanService _penjualanService;
        private readonly SparepartService _sparepartService;
        private readonly JasaService _jasaService;
        private readonly List<DetailPenjualanSparepart> _cartSparepart = new();
        private readonly List<DetailPenjualanService> _cartJasa = new();

        private TabControl tabMain = null!;
        private TextBox txtNoPenjualan = null!, txtNamaCustomer = null!, txtTelepon = null!, txtNomorPlat = null!, txtDiskon = null!, txtKeterangan = null!;
        private TextBox txtSubSparepart = null!, txtSubJasa = null!, txtTotal = null!;
        private DateTimePicker dtpTanggal = null!;
        private ComboBox cmbSparepart = null!;
        private TextBox txtJmlSP = null!, txtHargaJualSP = null!;
        private ComboBox cmbJasa = null!;
        private TextBox txtJmlJasa = null!;
        private DataGridView dgvCartSP = null!, dgvCartJasa = null!;
        private DateTimePicker dtpStart = null!, dtpEnd = null!;
        private DataGridView dgvRiwayat = null!, dgvDetailSP = null!, dgvDetailJasa = null!;

        public PenjualanForm()
        {
            _penjualanService = new PenjualanService();
            _sparepartService = new SparepartService();
            _jasaService = new JasaService();
            InitializeFormComponents();
            LoadComboboxes();
            GenerateNomor();
        }

        private void InitializeFormComponents()
        {
            this.Text = "Manajemen Penjualan";
            this.ClientSize = new Size(1060, 660);
            this.BackColor = Color.FromArgb(240, 244, 250);

            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.White };
            pnlHeader.Controls.Add(new Label { Text = "\U0001f4b0 Manajemen Penjualan", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 32, 65), Location = new Point(20, 18), AutoSize = true });
            pnlHeader.Controls.Add(new Panel { BackColor = Color.FromArgb(214, 40, 57), Dock = DockStyle.Bottom, Height = 3 });

            tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F) };
            this.Controls.Add(tabMain);
            this.Controls.Add(pnlHeader);

            var tabBaru = new TabPage("Penjualan Baru") { BackColor = Color.White };
            tabMain.TabPages.Add(tabBaru);
            BuildTabBaru(tabBaru);

            var tabRiwayat = new TabPage("Riwayat Penjualan") { BackColor = Color.White };
            tabMain.TabPages.Add(tabRiwayat);
            BuildTabRiwayat(tabRiwayat);

            tabMain.SelectedIndexChanged += (s, e) => { if (tabMain.SelectedIndex == 1) LoadRiwayat(); };
        }

        private void BuildTabBaru(TabPage tab)
        {
            // Customer info
            AL(tab, "No Penjualan", 15, 15); txtNoPenjualan = AT(tab, 130, 12, 180, "", true); txtNoPenjualan.BackColor = Color.FromArgb(236, 240, 241);
            AL(tab, "Tanggal", 325, 15); dtpTanggal = new DateTimePicker { Font = new Font("Segoe UI", 10F), Location = new Point(395, 12), Size = new Size(165, 28), Format = DateTimePickerFormat.Short }; tab.Controls.Add(dtpTanggal);
            AL(tab, "Customer", 15, 50); txtNamaCustomer = AT(tab, 130, 47, 200);
            AL(tab, "Telepon", 350, 50); txtTelepon = AT(tab, 430, 47, 155);
            AL(tab, "No Plat", 600, 50); txtNomorPlat = AT(tab, 660, 47, 130);
            AL(tab, "Keterangan", 15, 85); txtKeterangan = AT(tab, 130, 82, 660);
            var sep = new Panel { Location = new Point(15, 118), Size = new Size(1005, 2), BackColor = Color.FromArgb(200, 200, 200) }; tab.Controls.Add(sep);

            // SPAREPART CART
            tab.Controls.Add(new Label { Text = "\u2022 Tambah Sparepart:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(15, 128), AutoSize = true });
            AL(tab, "Sparepart", 15, 155); cmbSparepart = new ComboBox { Font = new Font("Segoe UI", 9.5F), DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(90, 152), Size = new Size(165, 27) }; tab.Controls.Add(cmbSparepart);
            cmbSparepart.SelectedIndexChanged += (s, e) => { if (cmbSparepart.SelectedItem is Sparepart sp) txtHargaJualSP.Text = sp.HargaJual.ToString("F0"); };
            AL(tab, "Jml", 263, 155); txtJmlSP = AT(tab, 290, 152, 45, "1");
            AL(tab, "Harga", 343, 155); txtHargaJualSP = AT(tab, 388, 152, 82);
            var btnAddSP = MB("+ Sparepart", Color.FromArgb(52, 152, 219), new Point(477, 150));
            btnAddSP.Click += (s, e) => AddSparepart();
            tab.Controls.Add(btnAddSP);

            dgvCartSP = BG(new Point(15, 185), new Size(500, 145));
            tab.Controls.Add(dgvCartSP);
            dgvCartSP.Columns.Add(new DataGridViewTextBoxColumn { Name = "Idx", Visible = false });
            dgvCartSP.Columns.Add(new DataGridViewTextBoxColumn { Name = "NamaSP", HeaderText = "Sparepart", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCartSP.Columns.Add(new DataGridViewTextBoxColumn { Name = "JmlSP", HeaderText = "Jml", Width = 55 });
            dgvCartSP.Columns.Add(new DataGridViewTextBoxColumn { Name = "HargaJualSP", HeaderText = "Harga Jual", Width = 105, DefaultCellStyle = { Format = "N0" } });
            dgvCartSP.Columns.Add(new DataGridViewTextBoxColumn { Name = "SubSP", HeaderText = "Subtotal", Width = 105, DefaultCellStyle = { Format = "N0" } });
            dgvCartSP.Columns.Add(new DataGridViewButtonColumn { Name = "HapusSP", HeaderText = "", Text = "X", UseColumnTextForButtonValue = true, Width = 40 });
            dgvCartSP.CellClick += (s, e) => { if (e.RowIndex >= 0 && dgvCartSP.Columns[e.ColumnIndex].Name == "HapusSP") { _cartSparepart.RemoveAt(e.RowIndex); RefreshCarts(); } };

            // JASA CART
            tab.Controls.Add(new Label { Text = "\u2022 Tambah Jasa:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(530, 128), AutoSize = true });
            AL(tab, "Jasa", 530, 155); cmbJasa = new ComboBox { Font = new Font("Segoe UI", 9.5F), DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(575, 152), Size = new Size(260, 27) }; tab.Controls.Add(cmbJasa);
            AL(tab, "Jml", 850, 155); txtJmlJasa = AT(tab, 878, 152, 50, "1");
            var btnAddJasa = MB("+ Jasa", Color.FromArgb(155, 89, 182), new Point(940, 150));
            btnAddJasa.Click += (s, e) => AddJasa();
            tab.Controls.Add(btnAddJasa);

            dgvCartJasa = BG(new Point(530, 185), new Size(490, 145));
            tab.Controls.Add(dgvCartJasa);
            dgvCartJasa.Columns.Add(new DataGridViewTextBoxColumn { Name = "IdxJ", Visible = false });
            dgvCartJasa.Columns.Add(new DataGridViewTextBoxColumn { Name = "NamaJasa", HeaderText = "Jasa/Service", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCartJasa.Columns.Add(new DataGridViewTextBoxColumn { Name = "JmlJ", HeaderText = "Jml", Width = 55 });
            dgvCartJasa.Columns.Add(new DataGridViewTextBoxColumn { Name = "HargaJasa", HeaderText = "Biaya", Width = 105, DefaultCellStyle = { Format = "N0" } });
            dgvCartJasa.Columns.Add(new DataGridViewTextBoxColumn { Name = "SubJasa", HeaderText = "Subtotal", Width = 100, DefaultCellStyle = { Format = "N0" } });
            dgvCartJasa.Columns.Add(new DataGridViewButtonColumn { Name = "HapusJ", HeaderText = "", Text = "X", UseColumnTextForButtonValue = true, Width = 40 });
            dgvCartJasa.CellClick += (s, e) => { if (e.RowIndex >= 0 && dgvCartJasa.Columns[e.ColumnIndex].Name == "HapusJ") { _cartJasa.RemoveAt(e.RowIndex); RefreshCarts(); } };

            // Summary
            int sy = 340;
            AL(tab, "Sub Sparepart:", 700, sy); txtSubSparepart = AT(tab, 815, sy - 3, 150, "0", true); txtSubSparepart.BackColor = Color.FromArgb(236, 240, 241);
            sy += 35;
            AL(tab, "Sub Jasa:", 700, sy); txtSubJasa = AT(tab, 815, sy - 3, 150, "0", true); txtSubJasa.BackColor = Color.FromArgb(236, 240, 241);
            sy += 35;
            AL(tab, "Diskon (Rp):", 700, sy); txtDiskon = AT(tab, 815, sy - 3, 150, "0");
            txtDiskon.TextChanged += (s, e) => UpdateTotal();
            sy += 35;
            AL(tab, "TOTAL:", 700, sy);
            txtTotal = AT(tab, 815, sy - 3, 150, "0", true);
            txtTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtTotal.BackColor = Color.FromArgb(236, 240, 241);

            var btnSimpan = MB("Simpan", Color.FromArgb(46, 204, 113), new Point(700, sy + 40), 160);
            btnSimpan.Click += BtnSimpan_Click;
            tab.Controls.Add(btnSimpan);

            var btnBersih = MB("Bersihkan", Color.FromArgb(231, 76, 60), new Point(875, sy + 40), 110);
            btnBersih.Click += (s, e) => BersihkanForm();
            tab.Controls.Add(btnBersih);
        }

        private void BuildTabRiwayat(TabPage tab)
        {
            tab.Controls.Add(new Label { Text = "Dari:", Font = new Font("Segoe UI", 10F), Location = new Point(15, 18), AutoSize = true });
            dtpStart = new DateTimePicker { Font = new Font("Segoe UI", 10F), Location = new Point(60, 14), Size = new Size(160, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) }; tab.Controls.Add(dtpStart);
            tab.Controls.Add(new Label { Text = "s/d:", Font = new Font("Segoe UI", 10F), Location = new Point(235, 18), AutoSize = true });
            dtpEnd = new DateTimePicker { Font = new Font("Segoe UI", 10F), Location = new Point(265, 14), Size = new Size(160, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Today }; tab.Controls.Add(dtpEnd);
            tab.Controls.Add(MB("Tampilkan", Color.FromArgb(52, 152, 219), new Point(440, 12), 110, (s, e) => LoadRiwayat()));
            tab.Controls.Add(MB("🖨 Print", Color.FromArgb(52, 73, 94), new Point(565, 12), 100, (s, e) => PrintSelectedPenjualan()));
            tab.Controls.Add(MB("📊 Export", Color.FromArgb(39, 174, 96), new Point(675, 12), 110, (s, e) => ExportHelper.ExportGridToCsv(dgvRiwayat, "Riwayat_Penjualan")));
            if (SessionManager.IsAdmin)
                tab.Controls.Add(MB("🗑 Hapus", Color.FromArgb(192, 0, 0), new Point(795, 12), 95, (s, e) => HapusSelectedPenjualan()));
            else
                tab.Controls.Add(MB("❌ Batalkan", Color.FromArgb(192, 80, 0), new Point(795, 12), 100, (s, e) => BatalkanSelectedPenjualan()));

            dgvRiwayat = BG(new Point(15, 55), new Size(1005, 180)); tab.Controls.Add(dgvRiwayat);
            dgvRiwayat.SelectionChanged += (s, e) => LoadDetailRiwayat();

            tab.Controls.Add(new Label { Text = "Detail Sparepart:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(15, 248), AutoSize = true });
            dgvDetailSP = BG(new Point(15, 270), new Size(490, 220)); tab.Controls.Add(dgvDetailSP);
            tab.Controls.Add(new Label { Text = "Detail Jasa:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(520, 248), AutoSize = true });
            dgvDetailJasa = BG(new Point(520, 270), new Size(500, 220)); tab.Controls.Add(dgvDetailJasa);
        }

        // Shortcut helpers
        private Label AL(Control p, string t, int x, int y) { var l = new Label { Text = t, Font = new Font("Segoe UI", 9.5F), Location = new Point(x, y + 3), AutoSize = true }; p.Controls.Add(l); return l; }
        private TextBox AT(Control p, int x, int y, int w, string v = "", bool ro = false) { var t = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(x, y), Size = new Size(w, 27), Text = v, ReadOnly = ro }; p.Controls.Add(t); return t; }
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

        private void GenerateNomor() => txtNoPenjualan.Text = _penjualanService.GenerateNoPenjualan();

        private void AddSparepart()
        {
            if (cmbSparepart.SelectedItem is not Sparepart sp) { Validator.ShowError("Pilih sparepart."); return; }
            if (!int.TryParse(txtJmlSP.Text, out int jml) || jml <= 0) { Validator.ShowError("Jumlah harus positif."); return; }
            if (!decimal.TryParse(txtHargaJualSP.Text, out decimal hargaJual) || hargaJual <= 0) { Validator.ShowError("Harga jual tidak valid."); return; }

            // Merge if same sparepart already in cart
            var existing = _cartSparepart.FirstOrDefault(c => c.IdSparepart == sp.IdSparepart);
            if (existing != null)
            {
                existing.Jumlah += jml;
                existing.HargaJual = hargaJual;
                existing.Subtotal = existing.Jumlah * hargaJual;
                existing.Profit = existing.Jumlah * (hargaJual - sp.HargaBeli);
            }
            else
            {
                _cartSparepart.Add(new DetailPenjualanSparepart { IdSparepart = sp.IdSparepart, NamaSparepart = sp.NamaSparepart, Jumlah = jml, HargaBeli = sp.HargaBeli, HargaJual = hargaJual, Subtotal = jml * hargaJual, Profit = jml * (hargaJual - sp.HargaBeli) });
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
                _cartJasa.Add(new DetailPenjualanService { IdService = svc.IdService, NamaService = svc.NamaService, Jumlah = jml, BiayaJasa = svc.BiayaJasa, Subtotal = jml * svc.BiayaJasa });
            }
            RefreshCarts();
        }

        private void RefreshCarts()
        {
            dgvCartSP.Rows.Clear();
            decimal subSP = 0;
            for (int i = 0; i < _cartSparepart.Count; i++) { var d = _cartSparepart[i]; dgvCartSP.Rows.Add(i, d.NamaSparepart, d.Jumlah, d.HargaJual, d.Subtotal, "X"); subSP += d.Subtotal; }
            txtSubSparepart.Text = subSP.ToString("N0");

            dgvCartJasa.Rows.Clear();
            decimal subJasa = 0;
            for (int i = 0; i < _cartJasa.Count; i++) { var d = _cartJasa[i]; dgvCartJasa.Rows.Add(i, d.NamaService, d.Jumlah, d.BiayaJasa, d.Subtotal, "X"); subJasa += d.Subtotal; }
            txtSubJasa.Text = subJasa.ToString("N0");
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal.TryParse(txtSubSparepart.Text.Replace(",", ""), out decimal sp);
            decimal.TryParse(txtSubJasa.Text.Replace(",", ""), out decimal jasa);
            decimal.TryParse(txtDiskon.Text, out decimal diskon);
            txtTotal.Text = (sp + jasa - diskon).ToString("N0");
        }

        private void BtnSimpan_Click(object? sender, EventArgs e)
        {
            if (_cartSparepart.Count == 0 && _cartJasa.Count == 0) { Validator.ShowError("Tambahkan minimal satu item."); return; }
            decimal.TryParse(txtDiskon.Text, out decimal diskon);
            var penjualan = new Penjualan
            {
                NoPenjualan = txtNoPenjualan.Text,
                TanggalPenjualan = dtpTanggal.Value,
                NamaCustomer = txtNamaCustomer.Text.Trim(),
                TeleponCustomer = txtTelepon.Text.Trim(),
                NomorPlat = txtNomorPlat.Text.Trim(),
                Diskon = diskon,
                Keterangan = txtKeterangan.Text.Trim()
            };
            var (ok, msg) = _penjualanService.Simpan(penjualan, _cartSparepart, _cartJasa);
            if (ok) { Validator.ShowSuccess("Penjualan berhasil disimpan.\n" + msg); BersihkanForm(); }
            else Validator.ShowError(msg);
        }

        private void BersihkanForm()
        {
            _cartSparepart.Clear(); _cartJasa.Clear();
            dgvCartSP.Rows.Clear(); dgvCartJasa.Rows.Clear();
            txtNamaCustomer.Text = ""; txtTelepon.Text = ""; txtNomorPlat.Text = "";
            txtJmlSP.Text = "1"; txtHargaJualSP.Text = "";
            txtJmlJasa.Text = "1";
            txtDiskon.Text = "0"; txtSubSparepart.Text = "0"; txtSubJasa.Text = "0"; txtTotal.Text = "0";
            cmbSparepart.SelectedIndex = -1; cmbJasa.SelectedIndex = -1;
            GenerateNomor();
        }

        private void LoadRiwayat()
        {
            try
            {
                var data = _penjualanService.GetAll(dtpStart.Value.Date, dtpEnd.Value.Date.AddDays(1).AddSeconds(-1));
                var dt = new System.Data.DataTable();
                dt.Columns.Add("IdPenjualan", typeof(int));
                dt.Columns.Add("No Penjualan"); dt.Columns.Add("Tanggal"); dt.Columns.Add("Customer"); dt.Columns.Add("No Plat");
                dt.Columns.Add("Total", typeof(decimal)); dt.Columns.Add("Profit", typeof(decimal)); dt.Columns.Add("Status");
                foreach (var p in data) dt.Rows.Add(p.IdPenjualan, p.NoPenjualan, p.TanggalPenjualan.ToString("dd/MM/yyyy"), p.NamaCustomer, p.NomorPlat, p.TotalBiaya, p.TotalProfit, p.StatusPenjualan.ToString());
                dgvRiwayat.DataSource = dt;
                dgvRiwayat.Columns["IdPenjualan"].Visible = false;
                foreach (DataGridViewColumn c in dgvRiwayat.Columns)
                    if (c.Name is "Total" or "Profit") c.DefaultCellStyle.Format = "N0";
                foreach (DataGridViewRow row in dgvRiwayat.Rows)
                {
                    string? st = row.Cells["Status"].Value?.ToString();
                    row.DefaultCellStyle.ForeColor = st == "Cancelled" ? Color.FromArgb(192, 57, 43)
                        : st == "Completed" ? Color.FromArgb(39, 174, 96) : Color.Black;
                }
            }
            catch (Exception ex) { Logger.LogError("Error load riwayat penjualan", ex); Validator.ShowError(ex.Message); }
        }

        private void PrintSelectedPenjualan()
        {
            if (dgvRiwayat.SelectedRows.Count == 0) { Validator.ShowError("Pilih baris penjualan yang ingin dicetak."); return; }
            try
            {
                int id = Convert.ToInt32(dgvRiwayat.SelectedRows[0].Cells["IdPenjualan"].Value);
                var pj = _penjualanService.GetById(id);
                if (pj == null) { Validator.ShowError("Data penjualan tidak ditemukan."); return; }
                var spList = _penjualanService.GetDetailSpareparts(id);
                var jsList = _penjualanService.GetDetailServices(id);
                Helpers.PrintHelper.PrintPenjualan(pj, spList, jsList);
            }
            catch (Exception ex) { Logger.LogError("Error print penjualan", ex); Validator.ShowError(ex.Message); }
        }

        private void LoadDetailRiwayat()
        {
            if (dgvRiwayat.SelectedRows.Count == 0) return;
            try
            {
                int id = Convert.ToInt32(dgvRiwayat.SelectedRows[0].Cells["IdPenjualan"].Value);
                var spList = _penjualanService.GetDetailSpareparts(id);
                var dtSP = new System.Data.DataTable();
                dtSP.Columns.Add("Sparepart"); dtSP.Columns.Add("Jml", typeof(int)); dtSP.Columns.Add("Harga Jual", typeof(decimal)); dtSP.Columns.Add("Subtotal", typeof(decimal));
                foreach (var d in spList) dtSP.Rows.Add(d.NamaSparepart, d.Jumlah, d.HargaJual, d.Subtotal);
                dgvDetailSP.DataSource = dtSP;
                foreach (DataGridViewColumn c in dgvDetailSP.Columns) if (c.Name is "Harga Jual" or "Subtotal") c.DefaultCellStyle.Format = "N0";

                var jsList = _penjualanService.GetDetailServices(id);
                var dtJS = new System.Data.DataTable();
                dtJS.Columns.Add("Jasa"); dtJS.Columns.Add("Jml", typeof(int)); dtJS.Columns.Add("Biaya", typeof(decimal)); dtJS.Columns.Add("Subtotal", typeof(decimal));
                foreach (var d in jsList) dtJS.Rows.Add(d.NamaService, d.Jumlah, d.BiayaJasa, d.Subtotal);
                dgvDetailJasa.DataSource = dtJS;
                foreach (DataGridViewColumn c in dgvDetailJasa.Columns) if (c.Name is "Biaya" or "Subtotal") c.DefaultCellStyle.Format = "N0";
            }
            catch (Exception ex) { Logger.LogError("Error load detail penjualan", ex); }
        }

        private void BatalkanSelectedPenjualan()
        {
            if (dgvRiwayat.SelectedRows.Count == 0) { Validator.ShowError("Pilih baris penjualan yang ingin dibatalkan."); return; }
            try
            {
                int id = Convert.ToInt32(dgvRiwayat.SelectedRows[0].Cells["IdPenjualan"].Value);
                string no = dgvRiwayat.SelectedRows[0].Cells["No Penjualan"]?.Value?.ToString() ?? $"#{id}";
                if (MessageBox.Show($"Batalkan penjualan {no}?\nStok sparepart akan dikembalikan.\nData tetap tersimpan dengan status Cancelled.",
                    "Konfirmasi Batalkan", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                var (ok, msg) = _penjualanService.Cancel(id);
                if (ok) { Validator.ShowSuccess(msg); LoadRiwayat(); }
                else Validator.ShowError(msg);
            }
            catch (Exception ex) { Logger.LogError("Error batalkan penjualan", ex); Validator.ShowError(ex.Message); }
        }

        private void HapusSelectedPenjualan()
        {
            if (dgvRiwayat.SelectedRows.Count == 0) { Validator.ShowError("Pilih baris penjualan yang ingin dibatalkan."); return; }
            try
            {
                int id = Convert.ToInt32(dgvRiwayat.SelectedRows[0].Cells["IdPenjualan"].Value);
                string no = dgvRiwayat.SelectedRows[0].Cells["No Penjualan"]?.Value?.ToString() ?? $"#{id}";
                if (MessageBox.Show($"Hapus PERMANEN penjualan {no}?\nStok sparepart akan dikembalikan.\nData tidak dapat dipulihkan!",
                    "Konfirmasi Hapus Permanen", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                var (ok, msg) = _penjualanService.Delete(id);
                if (ok) { Validator.ShowSuccess(msg); LoadRiwayat(); }
                else Validator.ShowError(msg);
            }
            catch (Exception ex) { Logger.LogError("Error hapus penjualan", ex); Validator.ShowError(ex.Message); }
        }
    }
}
