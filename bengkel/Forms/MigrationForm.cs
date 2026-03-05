using bengkel.Helpers;

namespace bengkel.Forms
{
    public partial class MigrationForm : Form
    {
        private DataGridView dgvStatus = null!;
        private RichTextBox rtbLog = null!;
        private Button btnMigrate = null!;
        private Button btnFresh = null!;
        private Button btnSeed = null!;
        private Button btnSkip = null!;
        private Label lblSummary = null!;
        private ProgressBar pbProgress = null!;

        public MigrationForm()
        {
            BuildUI();
            RefreshStatus();
        }

        private void BuildUI()
        {
            this.Text = "Database Migration — Sistem Bengkel";
            this.ClientSize = new Size(860, 620);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 246, 250);

            // ── Header ──────────────────────────────────────────────────────
            var pnlHeader = new Panel
            {
                Location = new Point(0, 0), Size = new Size(860, 64),
                BackColor = Color.FromArgb(15, 32, 65)
            };
            pnlHeader.Controls.Add(new Label
            {
                Text = "⚙️  Database Migration Manager",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(18, 15), AutoSize = true
            });
            this.Controls.Add(pnlHeader);

            // ── Summary label ────────────────────────────────────────────────
            lblSummary = new Label
            {
                Text = "Memuat status migrasi...",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(15, 32, 65),
                Location = new Point(18, 76), AutoSize = true
            };
            this.Controls.Add(lblSummary);

            // ── Migration status grid ────────────────────────────────────────
            dgvStatus = new DataGridView
            {
                Location = new Point(16, 102), Size = new Size(828, 186),
                AllowUserToAddRows = false, ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, Font = new Font("Segoe UI", 9.5F),
                MultiSelect = false, EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(15, 32, 65), ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
                }
            };
            dgvStatus.RowTemplate.Height = 30;
            this.Controls.Add(dgvStatus);

            // ── Progress bar ─────────────────────────────────────────────────
            pbProgress = new ProgressBar
            {
                Location = new Point(16, 296), Size = new Size(828, 8),
                Style = ProgressBarStyle.Marquee, MarqueeAnimationSpeed = 30, Visible = false
            };
            this.Controls.Add(pbProgress);

            // ── Log textbox ───────────────────────────────────────────────────
            this.Controls.Add(new Label
            {
                Text = "Log Output:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 80, 80),
                Location = new Point(16, 310), AutoSize = true
            });
            rtbLog = new RichTextBox
            {
                Location = new Point(16, 330), Size = new Size(828, 196),
                ReadOnly = true, BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.FromArgb(220, 220, 220),
                Font = new Font("Consolas", 9.5F),
                ScrollBars = RichTextBoxScrollBars.Vertical,
                BorderStyle = BorderStyle.None
            };
            this.Controls.Add(rtbLog);

            // ── Buttons ───────────────────────────────────────────────────────
            var pnlBtns = new Panel
            {
                Location = new Point(0, 536), Size = new Size(860, 84),
                BackColor = Color.White
            };
            this.Controls.Add(pnlBtns);

            btnMigrate = MakeBtn("▶  Migrate", Color.FromArgb(52, 152, 219), new Point(16, 22), 150);
            btnMigrate.Click += BtnMigrate_Click;
            pnlBtns.Controls.Add(btnMigrate);

            btnFresh = MakeBtn("🔄  Fresh", Color.FromArgb(231, 76, 60), new Point(182, 22), 130);
            btnFresh.Click += BtnFresh_Click;
            pnlBtns.Controls.Add(btnFresh);

            btnSeed = MakeBtn("🌱  Seed", Color.FromArgb(39, 174, 96), new Point(328, 22), 130);
            btnSeed.Click += BtnSeed_Click;
            pnlBtns.Controls.Add(btnSeed);

            btnSkip = MakeBtn("⏭  Lewati / Login", Color.FromArgb(149, 165, 166), new Point(608, 22), 170);
            btnSkip.Click += BtnSkip_Click;
            pnlBtns.Controls.Add(btnSkip);
        }

        private Button MakeBtn(string text, Color back, Point loc, int width)
        {
            var btn = new Button
            {
                Text = text, BackColor = back, FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = loc, Size = new Size(width, 40), Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // ── RefreshStatus ──────────────────────────────────────────────────
        private void RefreshStatus()
        {
            try
            {
                var statuses = MigrationRunner.GetStatus();
                var dt = new System.Data.DataTable();
                dt.Columns.Add("Ver", typeof(int));
                dt.Columns.Add("Nama Migrasi");
                dt.Columns.Add("Status");
                dt.Columns.Add("Diterapkan Pada");

                foreach (var s in statuses)
                    dt.Rows.Add(s.Version, s.Name,
                        s.IsApplied ? "✅ Applied" : "⏳ Pending",
                        s.AppliedAt.HasValue ? s.AppliedAt.Value.ToString("dd/MM/yyyy HH:mm") : "-");

                dgvStatus.DataSource = dt;
                dgvStatus.Columns["Ver"].Width = 45;
                dgvStatus.Columns["Status"].Width = 100;
                dgvStatus.Columns["Diterapkan Pada"].Width = 145;

                foreach (DataGridViewRow row in dgvStatus.Rows)
                {
                    bool applied = row.Cells["Status"].Value?.ToString()?.StartsWith("✅") == true;
                    row.DefaultCellStyle.BackColor = applied
                        ? Color.FromArgb(232, 249, 240)
                        : Color.FromArgb(255, 249, 219);
                }

                int pending = statuses.Count(s => !s.IsApplied);
                int total = statuses.Count;
                lblSummary.Text = pending == 0
                    ? $"✅ Semua {total} migrasi sudah diterapkan."
                    : $"⏳ {pending} dari {total} migrasi belum diterapkan.";

                btnMigrate.Text = pending == 0 ? "✅  Login" : "▶  Migrate";
                btnMigrate.BackColor = pending == 0
                    ? Color.FromArgb(39, 174, 96)
                    : Color.FromArgb(52, 152, 219);
            }
            catch (Exception ex)
            {
                lblSummary.Text = "❌ Gagal memeriksa status: " + ex.Message;
                AppendLog("❌ " + ex.Message, Color.FromArgb(255, 100, 100));
            }
        }

        // ── Button handlers ────────────────────────────────────────────────
        private void BtnMigrate_Click(object? sender, EventArgs e)
        {
            // If already all applied, act as "go to login"
            var pending = MigrationRunner.GetPendingMigrations();
            if (pending.Count == 0) { ProceedToLogin(); return; }

            SetBusy(true);
            AppendLog("▶ Menjalankan migrasi...", Color.FromArgb(100, 180, 255));
            Task.Run(() =>
            {
                try { MigrationRunner.Migrate(line => AppendLog(line)); }
                catch (Exception ex) { AppendLog("❌ " + ex.Message, Color.FromArgb(255, 100, 100)); }
            }).ContinueWith(_ => this.Invoke(() => { SetBusy(false); RefreshStatus(); }));
        }

        private void BtnFresh_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show(
                    "⚠️ FRESH MIGRATION akan MENGHAPUS SEMUA DATA di database!\n\n" +
                    "Semua tabel akan di-drop lalu dibuat ulang.\n\n" +
                    "Lanjutkan?",
                    "Konfirmasi Fresh Migration",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            SetBusy(true);
            AppendLog("🔄 Memulai fresh migration...", Color.FromArgb(255, 160, 80));
            Task.Run(() =>
            {
                try { MigrationRunner.Fresh(line => AppendLog(line)); }
                catch (Exception ex) { AppendLog("❌ " + ex.Message, Color.FromArgb(255, 100, 100)); }
            }).ContinueWith(_ => this.Invoke(() => { SetBusy(false); RefreshStatus(); }));
        }

        private void BtnSeed_Click(object? sender, EventArgs e)
        {
            SetBusy(true);
            AppendLog("🌱 Menjalankan seeder...", Color.FromArgb(100, 220, 130));
            Task.Run(() =>
            {
                try { MigrationRunner.Seed(line => AppendLog(line)); }
                catch (Exception ex) { AppendLog("❌ " + ex.Message, Color.FromArgb(255, 100, 100)); }
            }).ContinueWith(_ => this.Invoke(() => SetBusy(false)));
        }

        private void BtnSkip_Click(object? sender, EventArgs e) => ProceedToLogin();

        private void ProceedToLogin()
        {
            this.Hide();
            var login = new LoginForm();
            login.ShowDialog();
            this.Close();
        }

        // ── Helpers ────────────────────────────────────────────────────────
        private void SetBusy(bool busy)
        {
            btnMigrate.Enabled = !busy;
            btnFresh.Enabled   = !busy;
            btnSeed.Enabled    = !busy;
            btnSkip.Enabled    = !busy;
            pbProgress.Visible = busy;
        }

        private void AppendLog(string? line, Color? color = null)
        {
            if (line == null) return;
            if (rtbLog.InvokeRequired)
            {
                rtbLog.Invoke(() => AppendLog(line, color));
                return;
            }
            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = color ?? (line.StartsWith("✅") || line.StartsWith("🌱")
                ? Color.FromArgb(100, 220, 130)
                : line.StartsWith("❌")
                    ? Color.FromArgb(255, 100, 100)
                    : line.StartsWith("⚠")
                        ? Color.FromArgb(255, 200, 80)
                        : Color.FromArgb(220, 220, 220));
            rtbLog.AppendText(line + "\n");
            rtbLog.ScrollToCaret();
        }
    }
}
