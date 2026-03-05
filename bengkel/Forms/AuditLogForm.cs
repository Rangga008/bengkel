using bengkel.DataAccess;
using bengkel.Helpers;
using bengkel.Models;

namespace bengkel.Forms
{
    public partial class AuditLogForm : Form
    {
        private readonly AuditLogRepository _repo;

        private DateTimePicker dtpStart = null!, dtpEnd = null!;
        private TextBox txtUsername = null!;
        private DataGridView dgv = null!;
        private Label lblSummary = null!;
        private Button btnPrev = null!, btnNext = null!;
        private Label lblPage = null!;

        private int _currentPage = 1;
        private const int PageSize = 100;

        public AuditLogForm()
        {
            _repo = new AuditLogRepository();
            BuildUI();
            LoadPage();
        }

        private void BuildUI()
        {
            this.Text = "Audit Log";
            this.ClientSize = new Size(1060, 640);
            this.BackColor = Color.FromArgb(240, 244, 250);

            // Header
            var pnlH = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.White };
            pnlH.Controls.Add(new Label { Text = "🔍 Audit Log", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 32, 65), Location = new Point(20, 18), AutoSize = true });
            pnlH.Controls.Add(new Panel { BackColor = Color.FromArgb(214, 40, 57), Dock = DockStyle.Bottom, Height = 3 });

            // Filter bar
            var pnlF = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.White };

            int fx = 15;
            pnlF.Controls.Add(new Label { Text = "Dari:", Font = new Font("Segoe UI", 9.5F), Location = new Point(fx, 16), AutoSize = true });
            fx += 38;
            dtpStart = new DateTimePicker { Font = new Font("Segoe UI", 9.5F), Location = new Point(fx, 12), Size = new Size(140, 27), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-7) };
            pnlF.Controls.Add(dtpStart); fx += 150;

            pnlF.Controls.Add(new Label { Text = "s/d:", Font = new Font("Segoe UI", 9.5F), Location = new Point(fx, 16), AutoSize = true });
            fx += 32;
            dtpEnd = new DateTimePicker { Font = new Font("Segoe UI", 9.5F), Location = new Point(fx, 12), Size = new Size(140, 27), Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            pnlF.Controls.Add(dtpEnd); fx += 155;

            pnlF.Controls.Add(new Label { Text = "User:", Font = new Font("Segoe UI", 9.5F), Location = new Point(fx, 16), AutoSize = true });
            fx += 38;
            txtUsername = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(fx, 12), Size = new Size(140, 27), PlaceholderText = "semua user" };
            pnlF.Controls.Add(txtUsername); fx += 155;

            var btnShow = MkBtn("🔍 Tampilkan", Color.FromArgb(52, 152, 219), new Point(fx, 10), 130);
            btnShow.Click += (s, e) => { _currentPage = 1; LoadPage(); };
            pnlF.Controls.Add(btnShow); fx += 140;

            var btnExport = MkBtn("📊 Export CSV", Color.FromArgb(39, 174, 96), new Point(fx, 10), 120);
            btnExport.Click += (s, e) => ExportHelper.ExportGridToCsv(dgv, "Audit_Log");
            pnlF.Controls.Add(btnExport);

            // Grid
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false, ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, Font = new Font("Segoe UI", 9F),
                MultiSelect = false, EnableHeadersVisualStyles = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(245, 248, 250) }
            };
            dgv.RowTemplate.Height = 28;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 32, 65);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            // Paging bar
            var pnlPg = new Panel { Dock = DockStyle.Bottom, Height = 44, BackColor = Color.White };

            btnPrev = MkBtn("◀ Sebelumnya", Color.FromArgb(149, 165, 166), new Point(15, 7), 120);
            btnPrev.Click += (s, e) => { if (_currentPage > 1) { _currentPage--; LoadPage(); } };
            pnlPg.Controls.Add(btnPrev);

            lblPage  = new Label { Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 32, 65), Location = new Point(155, 12), AutoSize = true, Text = "Halaman 1" };
            pnlPg.Controls.Add(lblPage);

            btnNext = MkBtn("Selanjutnya ▶", Color.FromArgb(52, 152, 219), new Point(290, 7), 120);
            btnNext.Click += (s, e) => { _currentPage++; LoadPage(); };
            pnlPg.Controls.Add(btnNext);

            lblSummary = new Label { Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(100, 100, 100), Location = new Point(450, 12), AutoSize = true };
            pnlPg.Controls.Add(lblSummary);

            // Dock order: Fill first, Bottom, Top (filter), Top (header) last
            this.Controls.Add(dgv);
            this.Controls.Add(pnlPg);
            this.Controls.Add(pnlF);
            this.Controls.Add(pnlH);
        }

        private void LoadPage()
        {
            try
            {
                // Pull from GetAll — filter in memory for username (simple approach, log size bounded by PageSize)
                var all = _repo.GetAll(pageSize: PageSize * 10, pageNumber: 1); // broad fetch, filter below

                // Apply filters
                var from = dtpStart.Value.Date;
                var to   = dtpEnd.Value.Date.AddDays(1).AddSeconds(-1);
                var filtered = all.Where(a => a.CreatedAt >= from && a.CreatedAt <= to).ToList();

                if (!string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    string q = txtUsername.Text.Trim().ToLowerInvariant();
                    filtered = filtered.Where(a =>
                        (a.Username ?? "").ToLowerInvariant().Contains(q)).ToList();
                }

                int totalCount = filtered.Count;
                int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
                _currentPage = Math.Max(1, Math.Min(_currentPage, totalPages));

                var page = filtered.Skip((_currentPage - 1) * PageSize).Take(PageSize).ToList();

                var dt = new System.Data.DataTable();
                dt.Columns.Add("Waktu");
                dt.Columns.Add("User");
                dt.Columns.Add("Aksi");
                dt.Columns.Add("Tabel");
                dt.Columns.Add("Record ID", typeof(int));
                dt.Columns.Add("Perubahan");

                foreach (var log in page)
                {
                    string changes = string.Empty;
                    if (!string.IsNullOrEmpty(log.NewValue))
                        changes = log.NewValue.Length > 60 ? log.NewValue[..60] + "…" : log.NewValue;
                    dt.Rows.Add(
                        log.CreatedAt.ToString("dd/MM/yyyy HH:mm:ss"),
                        log.Username ?? "-",
                        log.ActionText,
                        log.TableName,
                        log.RecordId,
                        changes);
                }

                dgv.DataSource = dt;

                // Color rows by action
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    string? action = row.Cells["Aksi"].Value?.ToString();
                    row.DefaultCellStyle.BackColor = action switch
                    {
                        "INSERT" => Color.FromArgb(235, 252, 240),
                        "DELETE" => Color.FromArgb(253, 237, 236),
                        "UPDATE" => Color.FromArgb(254, 249, 219),
                        _        => Color.White
                    };
                }

                lblPage.Text    = $"Halaman {_currentPage} / {totalPages}";
                lblSummary.Text = $"Total: {totalCount} log  |  Halaman ini: {page.Count}";
                btnPrev.Enabled = _currentPage > 1;
                btnNext.Enabled = _currentPage < totalPages;
            }
            catch (Exception ex)
            {
                Logger.LogError("Error load audit log", ex);
                Validator.ShowError("Gagal memuat audit log: " + ex.Message);
            }
        }

        private static Button MkBtn(string text, Color back, Point loc, int w)
        {
            var b = new Button
            {
                Text = text, BackColor = back, FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = loc, Size = new Size(w, 30), Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.MouseEnter += (s, e) => b.BackColor = Color.FromArgb(214, 40, 57);
            b.MouseLeave += (s, e) => b.BackColor = back;
            return b;
        }
    }
}
