using bengkel.Helpers;
using bengkel.Models.Enums;
using bengkel.Services;
using System.Linq;

namespace bengkel.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly SparepartService _sparepartService;
        private readonly PenjualanService _penjualanService;
        private readonly EstimasiService _estimasiService;
        private readonly ReturnService _returnService;

        // Stat labels
        private Label lblSpCount = null!, lblStokAlert = null!;
        private Label lblPjCount = null!, lblProfit = null!;
        private Label lblEstCount = null!, lblRetCount = null!;

        // Tables
        private DataGridView dgvLowStock = null!, dgvRecentPj = null!;

        // Alert panel
        private Panel pnlAlert = null!;
        private Label lblAlertMsg = null!;

        // 7-day chart
        private Panel pnlChart = null!;
        private (string Label, decimal Total)[]? _chartData;

        // Top-selling spareparts
        private DataGridView dgvTopSp = null!;
        // Top-selling jasa
        private DataGridView dgvTopJasa = null!;

        public DashboardForm()
        {
            _sparepartService = new SparepartService();
            _penjualanService = new PenjualanService();
            _estimasiService = new EstimasiService();
            _returnService = new ReturnService();
            BuildUI();
            LoadDashboardData();
        }

        private void BuildUI()
        {
            this.Text = "Dashboard";
            this.ClientSize = new Size(1060, 660);
            this.BackColor = Color.FromArgb(240, 244, 250);

            // ── Header ──
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.White };

            // Title
            pnlHeader.Controls.Add(new Label {
                Text = "\U0001f3e0 Dashboard",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 32, 65),
                Location = new Point(20, 12), AutoSize = true
            });

            // Greeting + company line
            int hr = DateTime.Now.Hour;
            string greeting = hr < 12 ? "Selamat Pagi ☀️" : hr < 15 ? "Selamat Siang 🌤" : hr < 19 ? "Selamat Sore 🌇" : "Selamat Malam 🌙";
            string uname = SessionManager.CurrentUser?.NamaLengkap ?? "User";
            pnlHeader.Controls.Add(new Label {
                Text = $"{greeting}, {uname}  ·  Nusantara MTR",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(21, 44), AutoSize = true
            });

            // Accent strip at bottom of header
            var pnlHAccent = new Panel { BackColor = Color.FromArgb(214, 40, 57), Dock = DockStyle.Bottom, Height = 3 };
            pnlHeader.Controls.Add(pnlHAccent);

            var btnRefresh = new Button { Text = "\u21bb Refresh", Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(15, 32, 65), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = new Point(930, 19), Size = new Size(110, 34), Cursor = Cursors.Hand, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.MouseEnter += (s, e) => btnRefresh.BackColor = Color.FromArgb(214, 40, 57);
            btnRefresh.MouseLeave += (s, e) => btnRefresh.BackColor = Color.FromArgb(15, 32, 65);
            btnRefresh.Click += (s, e) => LoadDashboardData();
            pnlHeader.Controls.Add(btnRefresh);

            // ── 6 Stat Cards (2 rows × 3) ──
            var cards = new (string Icon, string Label, Color Back, string FieldName)[]
            {
                ("\U0001f4e6", "Total Sparepart", Color.FromArgb(52, 152, 219), "SP"),
                ("\u26a0\ufe0f", "Stok Menipis/Habis", Color.FromArgb(231, 76, 60), "SK"),
                ("\U0001f6d2", "Penjualan Hari Ini", Color.FromArgb(46, 204, 113), "PJ"),
                ("\U0001f4b0", "Profit Hari Ini", Color.FromArgb(241, 196, 15), "PR"),
                ("\U0001f4cb", "Estimasi Pending", Color.FromArgb(155, 89, 182), "ES"),
                ("\U0001f504", "Return Pending", Color.FromArgb(230, 126, 34), "RT"),
            };

            int cx = 20, cy = 80, cw = 325, ch = 110, gap = 18;
            for (int i = 0; i < cards.Length; i++)
            {
                var (icon, label, back, field) = cards[i];
                int col = i % 3, row = i / 3;
                int x = cx + col * (cw + gap), y = cy + row * (ch + gap);

                var pnl = new Panel { Location = new Point(x, y), Size = new Size(cw, ch), BackColor = back, Cursor = Cursors.Default };
                pnl.Controls.Add(new Label { Text = icon + " " + label, Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(220, 255, 255), Location = new Point(15, 12), AutoSize = true });

                var valLbl = new Label { Text = "-", Font = new Font("Segoe UI", 26F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(15, 45), AutoSize = true, Name = "stat_" + field };
                pnl.Controls.Add(valLbl);
                this.Controls.Add(pnl);

                switch (field)
                {
                    case "SP": lblSpCount = valLbl; break;
                    case "SK": lblStokAlert = valLbl; break;
                    case "PJ": lblPjCount = valLbl; break;
                    case "PR": lblProfit = valLbl; break;
                    case "ES": lblEstCount = valLbl; break;
                    case "RT": lblRetCount = valLbl; break;
                }
            }

            // ── Greeting under cards ──
            cy += 2 * (ch + gap) + 8;

            // ── Low-stock Alert Banner (hidden by default) ──
            pnlAlert = new Panel
            {
                Location = new Point(20, cy - 10), Size = new Size(1020, 36),
                BackColor = Color.FromArgb(231, 76, 60), Visible = false, Cursor = Cursors.Hand
            };
            lblAlertMsg = new Label { Text = "", Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), ForeColor = Color.White, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0) };
            pnlAlert.Controls.Add(lblAlertMsg);
            this.Controls.Add(pnlAlert);
            cy += 44;

            // ── Low Stock Table ──
            int tableY = cy;
            this.Controls.Add(new Label { Text = "\u26a0\ufe0f  Stok Menipis / Habis", Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 32, 65), Location = new Point(20, tableY), AutoSize = true });
            dgvLowStock = BuildGrid(new Point(20, tableY + 28), new Size(490, 160));
            this.Controls.Add(dgvLowStock);

            // ── Recent Penjualan Table ──
            this.Controls.Add(new Label { Text = "\U0001f6d2  Transaksi Penjualan Terbaru", Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 32, 65), Location = new Point(540, tableY), AutoSize = true });
            dgvRecentPj = BuildGrid(new Point(540, tableY + 28), new Size(495, 160));
            this.Controls.Add(dgvRecentPj);

            // ── 7-Day Sales Chart + Top Sellers ──
            int chartY = tableY + 28 + 160 + 16;
            this.Controls.Add(new Label { Text = "\ud83d\udcc8  Penjualan 7 Hari Terakhir", Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 32, 65), Location = new Point(20, chartY), AutoSize = true });
            pnlChart = new Panel { Location = new Point(20, chartY + 26), Size = new Size(630, 108), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            pnlChart.Paint += PnlChart_Paint;
            this.Controls.Add(pnlChart);

            this.Controls.Add(new Label { Text = "\U0001f3c6  Sparepart Terlaris (30 Hari)", Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 32, 65), Location = new Point(668, chartY), AutoSize = true });
            dgvTopSp = BuildGrid(new Point(668, chartY + 26), new Size(372, 78));
            this.Controls.Add(dgvTopSp);

            this.Controls.Add(new Label { Text = "\U0001f528  Jasa Terlaris (30 Hari)", Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 32, 65), Location = new Point(668, chartY + 112), AutoSize = true });
            dgvTopJasa = BuildGrid(new Point(668, chartY + 134), new Size(372, 78));
            this.Controls.Add(dgvTopJasa);

            this.Controls.Add(pnlHeader); // Top, added last
        }

        private DataGridView BuildGrid(Point loc, Size size)
        {
            var g = new DataGridView
            {
                Location = loc, Size = size, AllowUserToAddRows = false, ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, Font = new Font("Segoe UI", 9F),
                MultiSelect = false, EnableHeadersVisualStyles = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(245, 248, 250) }
            };
            g.RowTemplate.Height = 30;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 32, 65);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            return g;
        }

        private void LoadDashboardData()
        {
            try
            {
                // Sparepart stats
                var allSP = _sparepartService.GetAll();
                lblSpCount.Text = allSP.Count.ToString();
                var lowStock = _sparepartService.GetLowStock();
                lblStokAlert.Text = lowStock.Count.ToString();

                // Alert banner: only for out-of-stock items
                var outOfStock = lowStock.Where(s => s.Stok == 0).ToList();
                if (outOfStock.Count > 0)
                {
                    lblAlertMsg.Text = $"⚠️  {outOfStock.Count} sparepart HABIS stok! Segera lakukan pembelian.";
                    pnlAlert.Visible = true;
                }
                else
                {
                    pnlAlert.Visible = false;
                }

                // Today's penjualan
                var today = DateTime.Today;
                var todayEnd = today.AddDays(1).AddSeconds(-1);
                var pjHariIni = _penjualanService.GetAll(today, todayEnd);
                lblPjCount.Text = pjHariIni.Count.ToString();
                decimal profit = pjHariIni.Sum(p => p.TotalProfit);
                lblProfit.Text = $"Rp {profit:N0}";

                // Estimasi pending (Draft or Approved not yet converted)
                var allEst = _estimasiService.GetAll();
                int estPending = allEst.Count(e => e.IsDraft || e.IsApproved);
                lblEstCount.Text = estPending.ToString();

                // Return pending
                var rtPb = _returnService.GetAllReturnPembelian();
                var rtPj = _returnService.GetAllReturnPenjualan();
                int retPending = rtPb.Count(r => r.StatusReturn == ReturnStatus.Pending)
                               + rtPj.Count(r => r.StatusReturn == ReturnStatus.Pending);
                lblRetCount.Text = retPending.ToString();

                // Low stock table
                BindLowStock(lowStock);

                // Recent penjualan (last 10)
                var recentPj = _penjualanService.GetAll(today.AddDays(-30), todayEnd)
                                                .OrderByDescending(p => p.TanggalPenjualan)
                                                .Take(10).ToList();
                BindRecentPj(recentPj);

                // Top-selling spareparts (30 days)
                var topSp = _penjualanService.GetTopSellingSpareparts(5, 30);
                var dtTop = new System.Data.DataTable();
                dtTop.Columns.Add("Sparepart"); dtTop.Columns.Add("Qty", typeof(int)); dtTop.Columns.Add("Revenue", typeof(decimal));
                foreach (var (spName, qty, rev) in topSp)
                    dtTop.Rows.Add(spName, qty, rev);
                dgvTopSp.DataSource = dtTop;
                if (dgvTopSp.Columns.Contains("Revenue")) dgvTopSp.Columns["Revenue"].DefaultCellStyle.Format = "N0";

                // Top-selling jasa (30 days)
                var topJasa = _penjualanService.GetTopSellingServices(5, 30);
                var dtTopJ = new System.Data.DataTable();
                dtTopJ.Columns.Add("Jasa"); dtTopJ.Columns.Add("Qty", typeof(int)); dtTopJ.Columns.Add("Revenue", typeof(decimal));
                foreach (var (jasaName, qty, rev) in topJasa)
                    dtTopJ.Rows.Add(jasaName, qty, rev);
                dgvTopJasa.DataSource = dtTopJ;
                if (dgvTopJasa.Columns.Contains("Revenue")) dgvTopJasa.Columns["Revenue"].DefaultCellStyle.Format = "N0";

                // 7-day chart data
                var weekStart = today.AddDays(-6);
                var weekSales = _penjualanService.GetAll(weekStart, todayEnd);
                _chartData = Enumerable.Range(0, 7).Select(i =>
                {
                    var d = weekStart.AddDays(i);
                    decimal total = weekSales.Where(p => p.TanggalPenjualan.Date == d).Sum(p => p.TotalBiaya);
                    return (d.ToString("ddd") + "\n" + d.ToString("dd/M"), total);
                }).ToArray();
                pnlChart?.Invalidate();
            }
            catch (Exception ex)
            {
                Logger.LogError("Error loading dashboard data", ex);
                Validator.ShowError("Gagal memuat data dashboard: " + ex.Message);
            }
        }

        private void BindLowStock(List<bengkel.Models.Sparepart> data)
        {
            var dt = new System.Data.DataTable();
            dt.Columns.Add("Nama Sparepart"); dt.Columns.Add("Stok", typeof(int)); dt.Columns.Add("Min", typeof(int)); dt.Columns.Add("Status");
            foreach (var s in data)
                dt.Rows.Add(s.NamaSparepart, s.Stok, s.MinimumStok, s.Stok == 0 ? "Habis" : "Menipis");
            dgvLowStock.DataSource = dt;
            foreach (DataGridViewRow row in dgvLowStock.Rows)
            {
                string? status = row.Cells["Status"].Value?.ToString();
                row.DefaultCellStyle.BackColor = status == "Habis" ? Color.FromArgb(253, 237, 236) : Color.FromArgb(254, 249, 219);
            }
        }

        private void BindRecentPj(List<bengkel.Models.Penjualan> data)
        {
            var dt = new System.Data.DataTable();
            dt.Columns.Add("No Penjualan"); dt.Columns.Add("Customer"); dt.Columns.Add("Total", typeof(decimal)); dt.Columns.Add("Profit", typeof(decimal));
            foreach (var p in data)
                dt.Rows.Add(p.NoPenjualan, p.NamaCustomer ?? "-", p.TotalBiaya, p.TotalProfit);
            dgvRecentPj.DataSource = dt;
            if (dgvRecentPj.Columns.Contains("Total")) dgvRecentPj.Columns["Total"].DefaultCellStyle.Format = "N0";
            if (dgvRecentPj.Columns.Contains("Profit")) dgvRecentPj.Columns["Profit"].DefaultCellStyle.Format = "N0";
            foreach (DataGridViewRow row in dgvRecentPj.Rows)
            {
                decimal pr = Convert.ToDecimal(row.Cells["Profit"].Value);
                row.Cells["Profit"].Style.ForeColor = pr > 0 ? Color.FromArgb(39, 174, 96) : Color.Gray;
            }
        }

        private void PnlChart_Paint(object? sender, PaintEventArgs e)
        {
            if (_chartData == null || _chartData.Length == 0) { e.Graphics.Clear(Color.White); return; }
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var panel = (Panel)sender!;
            int pw = panel.Width - 4, ph = panel.Height - 4;
            int barCount = _chartData.Length;
            decimal maxVal = _chartData.Max(d => d.Total);
            if (maxVal == 0) maxVal = 1m;
            int spacing = (pw - 20) / barCount;
            int barW = Math.Max(18, spacing - 14);
            int maxBarH = ph - 46;

            g.Clear(Color.White);
            using var barBrush  = new SolidBrush(Color.FromArgb(52, 152, 219));
            using var todayB    = new SolidBrush(Color.FromArgb(46, 204, 113));
            using var subBrush  = new SolidBrush(Color.FromArgb(230, 240, 250));
            using var lblFont   = new Font("Segoe UI", 7.5F);
            using var valFont   = new Font("Segoe UI", 7F);
            using var lblBrush  = new SolidBrush(Color.FromArgb(80, 80, 80));
            using var fmtC      = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            for (int i = 0; i < barCount; i++)
            {
                bool isToday = (i == barCount - 1);
                int x = 10 + i * spacing + (spacing - barW) / 2;
                int barH = Math.Max(2, (int)(maxBarH * (_chartData[i].Total / maxVal)));
                int y = maxBarH - barH + 5;

                g.FillRectangle(subBrush, new Rectangle(x, 5, barW, maxBarH));
                g.FillRectangle(isToday ? todayB : barBrush, new Rectangle(x, y, barW, barH));

                if (_chartData[i].Total > 0)
                {
                    string val = _chartData[i].Total >= 1_000_000
                        ? $"Rp{_chartData[i].Total / 1_000_000:F1}jt"
                        : $"Rp{_chartData[i].Total / 1_000:F0}rb";
                    g.DrawString(val, valFont, lblBrush, new RectangleF(x - 4, y - 14, spacing + 4, 13), fmtC);
                }

                g.DrawString(_chartData[i].Label, lblFont, lblBrush,
                    new RectangleF(x - 4, maxBarH + 7, spacing + 4, 36), fmtC);
            }
        }
    }
}
