using bengkel.Helpers;
using bengkel.Services;
using System.Linq;

namespace bengkel.Forms
{
    public partial class LaporanForm : Form
    {
        private readonly PenjualanService _penjualanService;
        private readonly PembelianService _pembelianService;
        private readonly SparepartService _sparepartService;
        private readonly ReturnService _returnService;
        private readonly EstimasiService _estimasiService;

        private TabControl tabMain = null!;

        // Tab Penjualan
        private DateTimePicker dtpPjStart = null!, dtpPjEnd = null!;
        private DataGridView dgvPenjualan = null!;
        private Label lblPjCount = null!, lblPjTotal = null!, lblPjProfit = null!;

        // Tab Pembelian
        private DateTimePicker dtpPbStart = null!, dtpPbEnd = null!;
        private DataGridView dgvPembelian = null!;
        private Label lblPbCount = null!, lblPbTotal = null!;

        // Tab Stok
        private DataGridView dgvStok = null!;
        private Label lblStokInfo = null!;
        private TextBox txtStokCari = null!;
        private readonly System.Data.DataTable _dtStok = new System.Data.DataTable();

        // Tab Return
        private DateTimePicker dtpRtStart = null!, dtpRtEnd = null!;
        private DataGridView dgvReturnPb = null!, dgvReturnPj = null!;
        private Label lblReturnPbCount = null!, lblReturnPjCount = null!;

        // Tab Profit
        private DateTimePicker dtpProfitStart = null!, dtpProfitEnd = null!;
        private DataGridView dgvProfit = null!;
        private Label lblProfitTotal = null!, lblProfitMargin = null!;

        // Tab Rekap Bulanan
        private NumericUpDown nudYear = null!;
        private DataGridView dgvBulanan = null!;
        private Label lblBulananSummary = null!;

        // Tab Estimasi
        private DateTimePicker dtpEstStart = null!, dtpEstEnd = null!;
        private DataGridView dgvEstimasi = null!;
        private Label lblEstSummary = null!;

        public LaporanForm()
        {
            _penjualanService = new PenjualanService();
            _pembelianService = new PembelianService();
            _sparepartService = new SparepartService();
            _returnService = new ReturnService();
            _estimasiService = new EstimasiService();
            InitializeFormComponents();
        }

        private void InitializeFormComponents()
        {
            this.Text = "Laporan";
            this.ClientSize = new Size(1060, 680);
            this.BackColor = Color.FromArgb(240, 244, 250);

            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.White };
            pnlHeader.Controls.Add(new Label { Text = "\U0001f4ca Laporan", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 32, 65), Location = new Point(20, 18), AutoSize = true });
            pnlHeader.Controls.Add(new Panel { BackColor = Color.FromArgb(214, 40, 57), Dock = DockStyle.Bottom, Height = 3 });

            tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F) };
            this.Controls.Add(tabMain);
            this.Controls.Add(pnlHeader);

            var tabPj = new TabPage("Laporan Penjualan") { BackColor = Color.White };
            tabMain.TabPages.Add(tabPj);
            BuildTabPenjualan(tabPj);

            var tabPb = new TabPage("Laporan Pembelian") { BackColor = Color.White };
            tabMain.TabPages.Add(tabPb);
            BuildTabPembelian(tabPb);

            var tabStok = new TabPage("Laporan Stok") { BackColor = Color.White };
            tabMain.TabPages.Add(tabStok);
            BuildTabStok(tabStok);

            var tabReturn = new TabPage("Laporan Return") { BackColor = Color.White };
            tabMain.TabPages.Add(tabReturn);
            BuildTabReturn(tabReturn);

            var tabProfit = new TabPage("Laporan Profit 💰") { BackColor = Color.White };
            tabMain.TabPages.Add(tabProfit);
            BuildTabProfit(tabProfit);

            var tabBulanan = new TabPage("📅 Rekap Bulanan") { BackColor = Color.White };
            tabMain.TabPages.Add(tabBulanan);
            BuildTabBulanan(tabBulanan);

            var tabEstimasi = new TabPage("📋 Estimasi") { BackColor = Color.White };
            tabMain.TabPages.Add(tabEstimasi);
            BuildTabEstimasi(tabEstimasi);

            tabMain.SelectedIndexChanged += (s, e) =>
            {
                if (tabMain.SelectedIndex == 2) LoadStok();
                if (tabMain.SelectedIndex == 5) LoadBulanan();
            };
        }

        // ───────────────── TAB PENJUALAN ─────────────────

        private void BuildTabPenjualan(TabPage tab)
        {
            tab.Controls.Add(L("Dari:", 15, 18));
            dtpPjStart = DTP(tab, 65, 14, DateTime.Today.AddMonths(-1));
            tab.Controls.Add(L("s/d:", 235, 18));
            dtpPjEnd = DTP(tab, 268, 14, DateTime.Today);
            tab.Controls.Add(MB("Tampilkan", Color.FromArgb(52, 152, 219), new Point(438, 12), 105, (s, e) => LoadPenjualan()));
            tab.Controls.Add(MB("📊 Export", Color.FromArgb(39, 174, 96), new Point(558, 12), 110, (s, e) => ExportPenjualan()));
            tab.Controls.Add(MB("🖨️ Print",  Color.FromArgb(52, 73, 94),   new Point(678, 12), 95,  (s, e) => PrintPenjualan()));

            dgvPenjualan = BG(new Point(15, 55), new Size(1005, 430));
            tab.Controls.Add(dgvPenjualan);

            int sy = 500;
            lblPjCount = SL(tab, "Total Transaksi: -", 15, sy);
            lblPjTotal = SL(tab, "Total Penjualan: -", 250, sy);
            lblPjProfit = SL(tab, "Total Profit: -", 570, sy);
            lblPjProfit.ForeColor = Color.FromArgb(39, 174, 96);
        }

        private void LoadPenjualan()
        {
            try
            {
                var data = _penjualanService.GetAll(dtpPjStart.Value.Date, dtpPjEnd.Value.Date.AddDays(1).AddSeconds(-1));
                var dt = new System.Data.DataTable();
                dt.Columns.Add("No Penjualan"); dt.Columns.Add("Tanggal"); dt.Columns.Add("Customer");
                dt.Columns.Add("No Plat"); dt.Columns.Add("Sub SP", typeof(decimal)); dt.Columns.Add("Sub Jasa", typeof(decimal));
                dt.Columns.Add("Total", typeof(decimal)); dt.Columns.Add("Profit", typeof(decimal)); dt.Columns.Add("Status");
                foreach (var p in data)
                    dt.Rows.Add(p.NoPenjualan, p.TanggalPenjualan.ToString("dd/MM/yyyy"),
                        p.NamaCustomer ?? "-", p.NomorPlat ?? "-",
                        p.SubtotalSparepart, p.SubtotalJasa, p.TotalBiaya, p.TotalProfit,
                        p.StatusPenjualan.ToString());
                dgvPenjualan.DataSource = dt;
                foreach (var col in new[] { "Sub SP", "Sub Jasa", "Total", "Profit" })
                    if (dgvPenjualan.Columns.Contains(col)) dgvPenjualan.Columns[col].DefaultCellStyle.Format = "N0";
                foreach (DataGridViewRow row in dgvPenjualan.Rows)
                {
                    decimal profit = Convert.ToDecimal(row.Cells["Profit"].Value);
                    row.Cells["Profit"].Style.ForeColor = profit > 0 ? Color.FromArgb(39, 174, 96) : Color.FromArgb(192, 57, 43);
                }
                lblPjCount.Text = $"Total Transaksi: {data.Count}";
                lblPjTotal.Text = $"Total Penjualan: Rp {data.Sum(p => p.TotalBiaya):N0}";
                lblPjProfit.Text = $"Total Profit: Rp {data.Sum(p => p.TotalProfit):N0}";
            }
            catch (Exception ex) { Logger.LogError("Error load laporan penjualan", ex); Validator.ShowError(ex.Message); }
        }

        // ───────────────── TAB PEMBELIAN ─────────────────

        private void BuildTabPembelian(TabPage tab)
        {
            tab.Controls.Add(L("Dari:", 15, 18));
            dtpPbStart = DTP(tab, 65, 14, DateTime.Today.AddMonths(-1));
            tab.Controls.Add(L("s/d:", 235, 18));
            dtpPbEnd = DTP(tab, 268, 14, DateTime.Today);
            tab.Controls.Add(MB("Tampilkan", Color.FromArgb(52, 152, 219), new Point(438, 12), 105, (s, e) => LoadPembelian()));
            tab.Controls.Add(MB("📊 Export", Color.FromArgb(39, 174, 96), new Point(558, 12), 110, (s, e) => ExportPembelian()));
            tab.Controls.Add(MB("🖨️ Print",  Color.FromArgb(52, 73, 94),   new Point(678, 12), 95,  (s, e) => PrintPembelian()));

            dgvPembelian = BG(new Point(15, 55), new Size(1005, 430));
            tab.Controls.Add(dgvPembelian);

            int sy = 500;
            lblPbCount = SL(tab, "Total Pembelian: -", 15, sy);
            lblPbTotal = SL(tab, "Total Pengeluaran: -", 250, sy);
        }

        private void LoadPembelian()
        {
            try
            {
                var data = _pembelianService.GetAll(dtpPbStart.Value.Date, dtpPbEnd.Value.Date.AddDays(1).AddSeconds(-1));
                var dt = new System.Data.DataTable();
                dt.Columns.Add("No Pembelian"); dt.Columns.Add("Tanggal"); dt.Columns.Add("Supplier");
                dt.Columns.Add("Subtotal", typeof(decimal)); dt.Columns.Add("Diskon", typeof(decimal));
                dt.Columns.Add("PPN", typeof(decimal)); dt.Columns.Add("Total", typeof(decimal)); dt.Columns.Add("Status");
                foreach (var p in data)
                    dt.Rows.Add(p.NoPembelian, p.TanggalPembelian.ToString("dd/MM/yyyy"),
                        p.NamaSupplier ?? "-", p.Subtotal, p.Diskon, p.PPN, p.TotalBiaya,
                        p.StatusPembelian.ToString());
                dgvPembelian.DataSource = dt;
                foreach (var col in new[] { "Subtotal", "Diskon", "PPN", "Total" })
                    if (dgvPembelian.Columns.Contains(col)) dgvPembelian.Columns[col].DefaultCellStyle.Format = "N0";
                lblPbCount.Text = $"Total Pembelian: {data.Count}";
                lblPbTotal.Text = $"Total Pengeluaran: Rp {data.Sum(p => p.TotalBiaya):N0}";
            }
            catch (Exception ex) { Logger.LogError("Error load laporan pembelian", ex); Validator.ShowError(ex.Message); }
        }

        // ───────────────── TAB STOK ─────────────────

        private void BuildTabStok(TabPage tab)
        {
            tab.Controls.Add(MB("Refresh",    Color.FromArgb(52, 152, 219), new Point(15, 12),  90, (s, e) => LoadStok()));
            tab.Controls.Add(MB("📊 Export",  Color.FromArgb(39, 174, 96),  new Point(120, 12), 110, (s, e) => ExportStok()));
            tab.Controls.Add(MB("\U0001f5a8\ufe0f Print", Color.FromArgb(52, 73, 94), new Point(240, 12), 95, (s, e) => PrintStok()));
            lblStokInfo = SL(tab, "Barang stok menipis / habis:", 350, 18);

            // Search box
            tab.Controls.Add(new Label { Text = "Cari:", Font = new Font("Segoe UI", 9.5F), Location = new Point(680, 17), AutoSize = true });
            txtStokCari = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(715, 13), Size = new Size(200, 27), PlaceholderText = "nama / kode sparepart..." };
            txtStokCari.TextChanged += (s, e) =>
            {
                string q = txtStokCari.Text.Trim().Replace("'", "''");
                _dtStok.DefaultView.RowFilter = string.IsNullOrWhiteSpace(q) ? "" :
                    $"Kode LIKE '%{q}%' OR [Nama Sparepart] LIKE '%{q}%'";
            };
            tab.Controls.Add(txtStokCari);

            dgvStok = BG(new Point(15, 55), new Size(1005, 490));
            tab.Controls.Add(dgvStok);
        }

        private void LoadStok()
        {
            try
            {
                var data = _sparepartService.GetAll();
                _dtStok.Rows.Clear();
                if (_dtStok.Columns.Count == 0)
                {
                    _dtStok.Columns.Add("Kode"); _dtStok.Columns.Add("Nama Sparepart"); _dtStok.Columns.Add("Kategori");
                    _dtStok.Columns.Add("Stok", typeof(int)); _dtStok.Columns.Add("Min Stok", typeof(int));
                    _dtStok.Columns.Add("Harga Beli", typeof(decimal)); _dtStok.Columns.Add("Nilai Stok", typeof(decimal));
                    _dtStok.Columns.Add("Status Stok");
                }
                decimal totalNilai = 0;
                foreach (var sp in data)
                {
                    string status = sp.Stok == 0 ? "Habis" : sp.Stok <= sp.MinimumStok ? "Menipis" : "Normal";
                    decimal nilaiStok = sp.HargaBeli * sp.Stok;
                    _dtStok.Rows.Add(sp.KodeSparepart, sp.NamaSparepart, sp.Kategori ?? "-", sp.Stok, sp.MinimumStok, sp.HargaBeli, nilaiStok, status);
                    totalNilai += nilaiStok;
                }
                _dtStok.DefaultView.RowFilter = "";
                if (txtStokCari != null) txtStokCari.Text = "";
                dgvStok.DataSource = _dtStok;
                foreach (var col in new[] { "Harga Beli", "Nilai Stok" })
                    if (dgvStok.Columns.Contains(col)) dgvStok.Columns[col].DefaultCellStyle.Format = "N0";
                foreach (DataGridViewRow row in dgvStok.Rows)
                {
                    string? status = row.Cells["Status Stok"].Value?.ToString();
                    row.DefaultCellStyle.BackColor = status == "Habis" ? Color.FromArgb(253, 237, 236)
                        : status == "Menipis" ? Color.FromArgb(254, 249, 219) : Color.White;
                }
                int habis = data.Count(s => s.Stok == 0);
                int menipis = data.Count(s => s.Stok > 0 && s.Stok <= s.MinimumStok);
                lblStokInfo.Text = $"Total: {data.Count} item  |  Habis: {habis}  |  Menipis: {menipis}  |  Nilai Stok: Rp {totalNilai:N0}";
            }
            catch (Exception ex) { Logger.LogError("Error load laporan stok", ex); Validator.ShowError(ex.Message); }
        }

        // ───────────────── TAB RETURN ─────────────────

        private void BuildTabReturn(TabPage tab)
        {
            tab.Controls.Add(L("Dari:", 15, 18));
            dtpRtStart = DTP(tab, 65, 14, DateTime.Today.AddMonths(-1));
            tab.Controls.Add(L("s/d:", 235, 18));
            dtpRtEnd = DTP(tab, 268, 14, DateTime.Today);
            tab.Controls.Add(MB("Tampilkan", Color.FromArgb(52, 152, 219), new Point(438, 12), 105, (s, e) => LoadReturn()));
            tab.Controls.Add(MB("📊 Export", Color.FromArgb(39, 174, 96), new Point(558, 12), 110, (s, e) => ExportReturn()));
            tab.Controls.Add(MB("🖨️ Print",  Color.FromArgb(52, 73, 94),   new Point(678, 12), 95,  (s, e) => PrintReturn()));

            tab.Controls.Add(new Label { Text = "Return Pembelian (ke Supplier):", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(15, 52), AutoSize = true });
            dgvReturnPb = BG(new Point(15, 78), new Size(1005, 200));
            tab.Controls.Add(dgvReturnPb);
            lblReturnPbCount = SL(tab, "Total Return Pembelian: -", 15, 286);

            tab.Controls.Add(new Label { Text = "Return Penjualan (dari Customer):", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(15, 312), AutoSize = true });
            dgvReturnPj = BG(new Point(15, 338), new Size(1005, 195));
            tab.Controls.Add(dgvReturnPj);
            lblReturnPjCount = SL(tab, "Total Return Penjualan: -", 15, 540);
        }

        private void LoadReturn()
        {
            try
            {
                var rtPb = _returnService.GetAllReturnPembelian(dtpRtStart.Value.Date, dtpRtEnd.Value.Date.AddDays(1).AddSeconds(-1));
                var dtPb = new System.Data.DataTable();
                dtPb.Columns.Add("No Return"); dtPb.Columns.Add("No Pembelian"); dtPb.Columns.Add("Tanggal");
                dtPb.Columns.Add("Alasan"); dtPb.Columns.Add("Status");
                foreach (var r in rtPb)
                    dtPb.Rows.Add(r.NoReturn, r.NoPembelian, r.TanggalReturn.ToString("dd/MM/yyyy"), r.Alasan ?? "-", r.StatusReturn.ToString());
                dgvReturnPb.DataSource = dtPb;
                lblReturnPbCount.Text = $"Total Return Pembelian: {rtPb.Count}";

                var rtPj = _returnService.GetAllReturnPenjualan(dtpRtStart.Value.Date, dtpRtEnd.Value.Date.AddDays(1).AddSeconds(-1));
                var dtPj = new System.Data.DataTable();
                dtPj.Columns.Add("No Return"); dtPj.Columns.Add("No Penjualan"); dtPj.Columns.Add("Tanggal");
                dtPj.Columns.Add("Alasan"); dtPj.Columns.Add("Status");
                foreach (var r in rtPj)
                    dtPj.Rows.Add(r.NoReturn, r.NoPenjualan, r.TanggalReturn.ToString("dd/MM/yyyy"), r.Alasan ?? "-", r.StatusReturn.ToString());
                dgvReturnPj.DataSource = dtPj;
                lblReturnPjCount.Text = $"Total Return Penjualan: {rtPj.Count}";
            }
            catch (Exception ex) { Logger.LogError("Error load laporan return", ex); Validator.ShowError(ex.Message); }
        }

        // ───────────────── EXPORT / PRINT METHODS ─────────────────

        private void ExportPenjualan() => ExportHelper.ExportGridToCsv(dgvPenjualan, "Laporan_Penjualan");
        private void PrintPenjualan()
        {
            if (dgvPenjualan.DataSource is System.Data.DataTable dt)
                Helpers.PrintHelper.PrintReport("Laporan Penjualan",
                    $"Periode: {dtpPjStart.Value:dd/MM/yyyy} s/d {dtpPjEnd.Value:dd/MM/yyyy}", dt);
            else Validator.ShowError("Tampilkan data terlebih dahulu.");
        }

        private void ExportPembelian() => ExportHelper.ExportGridToCsv(dgvPembelian, "Laporan_Pembelian");
        private void PrintPembelian()
        {
            if (dgvPembelian.DataSource is System.Data.DataTable dt)
                Helpers.PrintHelper.PrintReport("Laporan Pembelian",
                    $"Periode: {dtpPbStart.Value:dd/MM/yyyy} s/d {dtpPbEnd.Value:dd/MM/yyyy}", dt);
            else Validator.ShowError("Tampilkan data terlebih dahulu.");
        }

        private void ExportStok() => ExportHelper.ExportGridToCsv(dgvStok, "Laporan_Stok");
        private void PrintStok()
        {
            if (dgvStok.DataSource is System.Data.DataTable dt)
                Helpers.PrintHelper.PrintReport("Laporan Stok Menipis / Habis",
                    $"Dicetak: {DateTime.Now:dd/MM/yyyy HH:mm}", dt);
            else Validator.ShowError("Muat data stok terlebih dahulu.");
        }

        private void ExportReturn() => ExportHelper.ExportGridToCsv(dgvReturnPb, "Laporan_Return_Pembelian");
        private void PrintReturn()
        {
            if (dgvReturnPb.DataSource is System.Data.DataTable dt)
                Helpers.PrintHelper.PrintReport("Laporan Return Pembelian",
                    $"Periode: {dtpRtStart.Value:dd/MM/yyyy} s/d {dtpRtEnd.Value:dd/MM/yyyy}", dt);
            else Validator.ShowError("Tampilkan data terlebih dahulu.");
        }

        // ───────────────── TAB PROFIT ─────────────────

        private void BuildTabProfit(TabPage tab)
        {
            tab.Controls.Add(L("Dari:", 15, 18));
            dtpProfitStart = DTP(tab, 65, 14, DateTime.Today.AddMonths(-1));
            tab.Controls.Add(L("s/d:", 235, 18));
            dtpProfitEnd = DTP(tab, 268, 14, DateTime.Today);
            tab.Controls.Add(MB("Tampilkan",  Color.FromArgb(52, 152, 219), new Point(438, 12), 105, (s, e) => LoadProfit()));
            tab.Controls.Add(MB("📊 Export",   Color.FromArgb(39, 174, 96),  new Point(558, 12), 110, (s, e) => ExportHelper.ExportGridToCsv(dgvProfit, "Laporan_Profit")));
            tab.Controls.Add(MB("🖨️ Print",    Color.FromArgb(52, 73, 94),   new Point(678, 12), 95, (s, e) =>
            {
                if (dgvProfit.DataSource is System.Data.DataTable dt)
                    Helpers.PrintHelper.PrintReport("Laporan Profit",
                        $"Periode: {dtpProfitStart.Value:dd/MM/yyyy} s/d {dtpProfitEnd.Value:dd/MM/yyyy}", dt);
                else Validator.ShowError("Tampilkan data terlebih dahulu.");
            }));

            dgvProfit = BG(new Point(15, 55), new Size(1005, 450));
            tab.Controls.Add(dgvProfit);

            lblProfitTotal  = SL(tab, "Total Revenue: -", 15, 515);
            lblProfitMargin = SL(tab, "Avg Margin: -", 480, 515);
            lblProfitMargin.ForeColor = Color.FromArgb(39, 174, 96);
        }

        private void LoadProfit()
        {
            try
            {
                var from = dtpProfitStart.Value.Date;
                var to   = dtpProfitEnd.Value.Date.AddDays(1).AddSeconds(-1);
                var data = _penjualanService.GetAll(from, to);

                var dt = new System.Data.DataTable();
                dt.Columns.Add("Tanggal");
                dt.Columns.Add("Jml Transaksi",    typeof(int));
                dt.Columns.Add("Total Penjualan",  typeof(decimal));
                dt.Columns.Add("Total Profit",     typeof(decimal));
                dt.Columns.Add("Margin (%)",        typeof(decimal));

                decimal grandRevenue = 0, grandProfit = 0;
                foreach (var g in data.GroupBy(p => p.TanggalPenjualan.Date).OrderBy(g => g.Key))
                {
                    decimal rev    = g.Sum(p => p.TotalBiaya);
                    decimal profit = g.Sum(p => p.TotalProfit);
                    decimal margin = rev > 0 ? Math.Round(profit / rev * 100, 1) : 0;
                    dt.Rows.Add(g.Key.ToString("dd/MM/yyyy"), g.Count(), rev, profit, margin);
                    grandRevenue += rev;
                    grandProfit  += profit;
                }

                dgvProfit.DataSource = dt;
                foreach (var col in new[] { "Total Penjualan", "Total Profit" })
                    if (dgvProfit.Columns.Contains(col)) dgvProfit.Columns[col].DefaultCellStyle.Format = "N0";
                foreach (DataGridViewRow row in dgvProfit.Rows)
                {
                    decimal prf = Convert.ToDecimal(row.Cells["Total Profit"].Value);
                    row.Cells["Total Profit"].Style.ForeColor = prf > 0 ? Color.FromArgb(39, 174, 96) : Color.Gray;
                }

                decimal avgMargin = grandRevenue > 0 ? Math.Round(grandProfit / grandRevenue * 100, 1) : 0;
                lblProfitTotal.Text  = $"Total Revenue: Rp {grandRevenue:N0}   |   Total Profit: Rp {grandProfit:N0}";
                lblProfitMargin.Text = $"Avg Margin: {avgMargin}%";
            }
            catch (Exception ex) { Logger.LogError("Error load laporan profit", ex); Validator.ShowError(ex.Message); }
        }

        // ───────────────── TAB REKAP BULANAN ─────────────────

        private void BuildTabBulanan(TabPage tab)
        {
            tab.Controls.Add(L("Tahun:", 15, 18));
            nudYear = new NumericUpDown
            {
                Minimum = 2020, Maximum = DateTime.Today.Year + 1,
                Value = DateTime.Today.Year,
                Font = new Font("Segoe UI", 10F), Location = new Point(72, 14), Size = new Size(80, 28)
            };
            tab.Controls.Add(nudYear);
            tab.Controls.Add(MB("Tampilkan", Color.FromArgb(52, 152, 219), new Point(165, 12), 105, (s, e) => LoadBulanan()));
            tab.Controls.Add(MB("📊 Export",  Color.FromArgb(39, 174, 96),  new Point(280, 12), 110, (s, e) => ExportHelper.ExportGridToCsv(dgvBulanan, "Rekap_Bulanan")));
            tab.Controls.Add(MB("🖨️ Print",   Color.FromArgb(52, 73, 94),   new Point(400, 12),  95, (s, e) =>
            {
                if (dgvBulanan.DataSource is System.Data.DataTable dtt)
                    Helpers.PrintHelper.PrintReport($"Rekap Bulanan Penjualan Tahun {(int)nudYear.Value}",
                        $"Dicetak: {DateTime.Now:dd/MM/yyyy HH:mm}", dtt);
                else Validator.ShowError("Tampilkan data terlebih dahulu.");
            }));

            dgvBulanan = BG(new Point(15, 55), new Size(1005, 465));
            tab.Controls.Add(dgvBulanan);
            lblBulananSummary = SL(tab, "Total: -", 15, 528);
        }

        private void LoadBulanan()
        {
            try
            {
                int year = (int)nudYear.Value;
                var from = new DateTime(year, 1, 1);
                var to   = new DateTime(year, 12, 31, 23, 59, 59);
                var pjData = _penjualanService.GetAll(from, to);
                var pbData = _pembelianService.GetAll(from, to);

                var dt = new System.Data.DataTable();
                dt.Columns.Add("Bulan");
                dt.Columns.Add("Trx PJ",         typeof(int));
                dt.Columns.Add("Revenue",         typeof(decimal));
                dt.Columns.Add("Trx PB",         typeof(int));
                dt.Columns.Add("Total Pembelian", typeof(decimal));
                dt.Columns.Add("Profit",          typeof(decimal));
                dt.Columns.Add("Margin (%)",      typeof(decimal));

                decimal grandRev = 0, grandProfit = 0, grandPembelian = 0;
                for (int m = 1; m <= 12; m++)
                {
                    var pjGrp = pjData.Where(p => p.TanggalPenjualan.Month == m).ToList();
                    var pbGrp = pbData.Where(p => p.TanggalPembelian.Month == m).ToList();
                    decimal rev        = pjGrp.Sum(p => p.TotalBiaya);
                    decimal profit     = pjGrp.Sum(p => p.TotalProfit);
                    decimal pembelian  = pbGrp.Sum(p => p.TotalBiaya);
                    decimal margin     = rev > 0 ? Math.Round(profit / rev * 100, 1) : 0;
                    string bulanLabel  = new DateTime(year, m, 1).ToString("MMMM",
                        new System.Globalization.CultureInfo("id-ID"));
                    dt.Rows.Add($"{m:D2}. {bulanLabel}", pjGrp.Count, rev, pbGrp.Count, pembelian, profit, margin);
                    grandRev       += rev;
                    grandProfit    += profit;
                    grandPembelian += pembelian;
                }

                dgvBulanan.DataSource = dt;
                foreach (var col in new[] { "Revenue", "Total Pembelian", "Profit" })
                    if (dgvBulanan.Columns.Contains(col))
                        dgvBulanan.Columns[col].DefaultCellStyle.Format = "N0";
                foreach (DataGridViewRow row in dgvBulanan.Rows)
                {
                    decimal prf = Convert.ToDecimal(row.Cells["Profit"].Value);
                    row.Cells["Profit"].Style.ForeColor = prf > 0 ? Color.FromArgb(39, 174, 96) : Color.Gray;
                    if (Convert.ToInt32(row.Cells["Trx PJ"].Value) == 0 && Convert.ToInt32(row.Cells["Trx PB"].Value) == 0)
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(180, 180, 180);
                }

                decimal avgMargin = grandRev > 0 ? Math.Round(grandProfit / grandRev * 100, 1) : 0;
                lblBulananSummary.Text =
                    $"Revenue: Rp {grandRev:N0}   |   Pembelian: Rp {grandPembelian:N0}   |   Profit: Rp {grandProfit:N0}   |   Avg Margin: {avgMargin}%";
            }
            catch (Exception ex) { Logger.LogError("Error load rekap bulanan", ex); Validator.ShowError(ex.Message); }
        }

        // ───────────────── TAB ESTIMASI ─────────────────

        private void BuildTabEstimasi(TabPage tab)
        {
            tab.Controls.Add(L("Dari:", 15, 18));
            dtpEstStart = DTP(tab, 65, 14, DateTime.Today.AddMonths(-1));
            tab.Controls.Add(L("s/d:", 235, 18));
            dtpEstEnd = DTP(tab, 268, 14, DateTime.Today);
            tab.Controls.Add(MB("Tampilkan",  Color.FromArgb(52, 152, 219), new Point(438, 12), 105, (s, e) => LoadEstimasi()));
            tab.Controls.Add(MB("📊 Export",   Color.FromArgb(39, 174,  96), new Point(558, 12), 110, (s, e) => ExportHelper.ExportGridToCsv(dgvEstimasi, "Laporan_Estimasi")));
            tab.Controls.Add(MB("🖨️ Print",    Color.FromArgb(52,  73,  94), new Point(678, 12),  95, (s, e) =>
            {
                if (dgvEstimasi.DataSource is System.Data.DataTable dtt)
                    Helpers.PrintHelper.PrintReport("Laporan Estimasi Biaya",
                        $"Periode: {dtpEstStart.Value:dd/MM/yyyy} s/d {dtpEstEnd.Value:dd/MM/yyyy}", dtt);
                else Validator.ShowError("Tampilkan data terlebih dahulu.");
            }));

            dgvEstimasi = BG(new Point(15, 55), new Size(1005, 465));
            tab.Controls.Add(dgvEstimasi);
            lblEstSummary = SL(tab, "Total: -", 15, 528);
        }

        private void LoadEstimasi()
        {
            try
            {
                var from = dtpEstStart.Value.Date;
                var to   = dtpEstEnd.Value.Date.AddDays(1).AddSeconds(-1);
                var data = _estimasiService.GetAll(from, to);

                var dt = new System.Data.DataTable();
                dt.Columns.Add("No Estimasi");
                dt.Columns.Add("Tanggal");
                dt.Columns.Add("Customer");
                dt.Columns.Add("No Plat");
                dt.Columns.Add("Sub Sparepart",  typeof(decimal));
                dt.Columns.Add("Sub Jasa",       typeof(decimal));
                dt.Columns.Add("Grand Total",    typeof(decimal));
                dt.Columns.Add("Status");
                dt.Columns.Add("Converted?");

                foreach (var e in data)
                    dt.Rows.Add(
                        e.NoEstimasi,
                        e.TanggalEstimasi.ToString("dd/MM/yyyy"),
                        e.NamaCustomer ?? "-",
                        e.NomorPlat ?? "-",
                        e.SubtotalSparepart,
                        e.SubtotalJasa,
                        e.GrandTotal,
                        e.StatusText,
                        e.IdPenjualan.HasValue ? "Ya" : "-");

                dgvEstimasi.DataSource = dt;
                foreach (var col in new[] { "Sub Sparepart", "Sub Jasa", "Grand Total" })
                    if (dgvEstimasi.Columns.Contains(col))
                        dgvEstimasi.Columns[col].DefaultCellStyle.Format = "N0";

                foreach (DataGridViewRow row in dgvEstimasi.Rows)
                {
                    var status = row.Cells["Status"].Value?.ToString();
                    row.DefaultCellStyle.ForeColor = status switch
                    {
                        "Approved"  => Color.FromArgb(39, 174, 96),
                        "Rejected"  => Color.FromArgb(192, 57, 43),
                        "Converted" => Color.FromArgb(52, 152, 219),
                        _           => Color.FromArgb(15, 32, 65),
                    };
                }

                decimal grandTotal = data.Sum(e => e.GrandTotal);
                lblEstSummary.Text = $"Total Estimasi: {data.Count}   |   Grand Total: Rp {grandTotal:N0}   |   "  +
                    $"Approved: {data.Count(e => e.IsApproved)}   Converted: {data.Count(e => e.IsConverted)}   Rejected: {data.Count(e => e.IsRejected)}";
            }
            catch (Exception ex) { Logger.LogError("Error load laporan estimasi", ex); Validator.ShowError(ex.Message); }
        }

        // ───────────────── HELPERS ─────────────────

        private static Label L(string text, int x, int y) => new Label { Text = text, Font = new Font("Segoe UI", 10F), Location = new Point(x, y + 4), AutoSize = true };
        private static Label SL(TabPage p, string text, int x, int y) { var l = new Label { Text = text, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), Location = new Point(x, y), AutoSize = true }; p.Controls.Add(l); return l; }
        private static DateTimePicker DTP(TabPage p, int x, int y, DateTime val) { var d = new DateTimePicker { Font = new Font("Segoe UI", 10F), Location = new Point(x, y), Size = new Size(160, 28), Format = DateTimePickerFormat.Short, Value = val }; p.Controls.Add(d); return d; }
        private static Button MB(string text, Color back, Point loc, int w = 105, EventHandler? click = null) { var b = new Button { Text = text, BackColor = back, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = loc, Size = new Size(w, 31), Cursor = Cursors.Hand }; b.FlatAppearance.BorderSize = 0; b.MouseEnter += (s, e) => b.BackColor = Color.FromArgb(214, 40, 57); b.MouseLeave += (s, e) => b.BackColor = back; if (click != null) b.Click += click; return b; }
        private static DataGridView BG(Point loc, Size size) { var g = new DataGridView { Location = loc, Size = size, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle, RowHeadersVisible = false, Font = new Font("Segoe UI", 9F), MultiSelect = false, EnableHeadersVisualStyles = false, AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(245, 248, 250) } }; g.RowTemplate.Height = 30; g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 32, 65); g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); return g; }
    }
}
