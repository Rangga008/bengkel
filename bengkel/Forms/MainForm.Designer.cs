namespace bengkel.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.panelSidebarScroll = new System.Windows.Forms.Panel();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.lblAppName = new System.Windows.Forms.Label();
            // Nav buttons
            this.btnDashboard = new System.Windows.Forms.Button();
            this.lblGroupMaster = new System.Windows.Forms.Label();
            this.btnSparepart = new System.Windows.Forms.Button();
            this.btnService = new System.Windows.Forms.Button();
            this.btnSupplier = new System.Windows.Forms.Button();
            this.lblGroupTransaksi = new System.Windows.Forms.Label();
            this.btnPembelian = new System.Windows.Forms.Button();
            this.btnPenjualan = new System.Windows.Forms.Button();
            this.lblGroupReturn = new System.Windows.Forms.Label();
            this.btnReturnPembelian = new System.Windows.Forms.Button();
            this.btnReturnPenjualan = new System.Windows.Forms.Button();
            this.lblGroupEstimasi = new System.Windows.Forms.Label();
            this.btnEstimasi = new System.Windows.Forms.Button();
            this.lblGroupLaporan = new System.Windows.Forms.Label();
            this.btnLaporan = new System.Windows.Forms.Button();
            this.lblGroupAdmin = new System.Windows.Forms.Label();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnAuditLog = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            // Top bar
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnGantiPassword = new System.Windows.Forms.Button();
            this.panelContent = new System.Windows.Forms.Panel();

            this.panelSidebar.SuspendLayout();
            this.panelSidebarScroll.SuspendLayout();
            this.panelLogo.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();

            // panelSidebar
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(15, 32, 65);
            this.panelSidebar.Controls.Add(this.panelSidebarScroll);
            this.panelSidebar.Controls.Add(this.panelLogo);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(220, 780);
            this.panelSidebar.TabIndex = 0;

            // panelLogo
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(8, 18, 42);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(220, 88);
            this.panelLogo.TabIndex = 0;

            // lblAppName (brand)
            this.lblAppName.AutoSize = false;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.Location = new System.Drawing.Point(0, 14);
            this.lblAppName.Size = new System.Drawing.Size(220, 26);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Text = "🔧  NUSANTARA MTR";
            this.lblAppName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // subtitle under brand
            this.lblAppSubtitle = new System.Windows.Forms.Label();
            this.lblAppSubtitle.AutoSize = false;
            this.lblAppSubtitle.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblAppSubtitle.ForeColor = System.Drawing.Color.FromArgb(120, 165, 210);
            this.lblAppSubtitle.Location = new System.Drawing.Point(0, 42);
            this.lblAppSubtitle.Size = new System.Drawing.Size(220, 18);
            this.lblAppSubtitle.Text = "Workshop Management System";
            this.lblAppSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // accent strip at bottom of logo panel
            var pnlLogoAccent = new System.Windows.Forms.Panel();
            pnlLogoAccent.BackColor = System.Drawing.Color.FromArgb(214, 40, 57);
            pnlLogoAccent.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlLogoAccent.Height = 3;

            this.panelLogo.Controls.Add(this.lblAppSubtitle);
            this.panelLogo.Controls.Add(this.lblAppName);
            this.panelLogo.Controls.Add(pnlLogoAccent);

            // panelSidebarScroll
            this.panelSidebarScroll.AutoScroll = true;
            this.panelSidebarScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSidebarScroll.Name = "panelSidebarScroll";
            this.panelSidebarScroll.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnSettings, this.btnAuditLog, this.btnUsers, this.lblGroupAdmin,
                this.btnLaporan, this.lblGroupLaporan,
                this.btnEstimasi, this.lblGroupEstimasi,
                this.btnReturnPenjualan, this.btnReturnPembelian, this.lblGroupReturn,
                this.btnPenjualan, this.btnPembelian, this.lblGroupTransaksi,
                this.btnSupplier, this.btnService, this.btnSparepart, this.lblGroupMaster,
                this.btnDashboard
            });

            // Helper to create a nav button
            System.Action<System.Windows.Forms.Button, string> setupBtn = (btn, text) => {
                btn.Dock = System.Windows.Forms.DockStyle.Top;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                btn.Font = new System.Drawing.Font("Segoe UI", 10F);
                btn.ForeColor = System.Drawing.Color.White;
                btn.Height = 44;
                btn.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
                btn.Text = text;
                btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
                btn.UseVisualStyleBackColor = false;
                btn.BackColor = System.Drawing.Color.Transparent;
                btn.Cursor = System.Windows.Forms.Cursors.Hand;
                btn.MouseEnter += (s2, e2) => { if (btn.BackColor == System.Drawing.Color.Transparent) btn.BackColor = System.Drawing.Color.FromArgb(30, 55, 100); };
                btn.MouseLeave += (s2, e2) => { if (btn.BackColor != System.Drawing.Color.FromArgb(214, 40, 57)) btn.BackColor = System.Drawing.Color.Transparent; };
            };

            System.Action<System.Windows.Forms.Label, string> setupLabel = (lbl, text) => {
                lbl.Dock = System.Windows.Forms.DockStyle.Top;
                lbl.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
                lbl.ForeColor = System.Drawing.Color.FromArgb(149, 165, 166);
                lbl.Height = 26;
                lbl.Padding = new System.Windows.Forms.Padding(12, 6, 0, 0);
                lbl.Text = text.ToUpper();
            };

            setupBtn(this.btnDashboard, "🏠 Dashboard");
            setupLabel(this.lblGroupMaster, "Master Data");
            setupBtn(this.btnSparepart, "  📦 Sparepart");
            setupBtn(this.btnService, "  🔩 Service/Jasa");
            setupBtn(this.btnSupplier, "  🏭 Supplier");
            setupLabel(this.lblGroupTransaksi, "Transaksi");
            setupBtn(this.btnPembelian, "  🛒 Pembelian");
            setupBtn(this.btnPenjualan, "  💰 Penjualan");
            setupLabel(this.lblGroupReturn, "Return");
            setupBtn(this.btnReturnPembelian, "  ↩ Return Pembelian");
            setupBtn(this.btnReturnPenjualan, "  ↪ Return Penjualan");
            setupLabel(this.lblGroupEstimasi, "Estimasi");
            setupBtn(this.btnEstimasi, "  📋 Estimasi Biaya");
            setupLabel(this.lblGroupLaporan, "Laporan");
            setupBtn(this.btnLaporan, "  📊 Laporan");
            setupLabel(this.lblGroupAdmin, "Administrasi");
            setupBtn(this.btnUsers, "  👤 Manajemen User");
            setupBtn(this.btnAuditLog, "  🔍 Audit Log");            setupBtn(this.btnSettings,    "  ⚙️  Pengaturan");
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            this.btnSparepart.Click += new System.EventHandler(this.btnSparepart_Click);
            this.btnService.Click += new System.EventHandler(this.btnService_Click);
            this.btnSupplier.Click += new System.EventHandler(this.btnSupplier_Click);
            this.btnPembelian.Click += new System.EventHandler(this.btnPembelian_Click);
            this.btnPenjualan.Click += new System.EventHandler(this.btnPenjualan_Click);
            this.btnReturnPembelian.Click += new System.EventHandler(this.btnReturnPembelian_Click);
            this.btnReturnPenjualan.Click += new System.EventHandler(this.btnReturnPenjualan_Click);
            this.btnEstimasi.Click += new System.EventHandler(this.btnEstimasi_Click);
            this.btnLaporan.Click += new System.EventHandler(this.btnLaporan_Click);
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            this.btnAuditLog.Click += new System.EventHandler(this.btnAuditLog_Click);
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);

            // panelTop
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1080, 58);
            this.panelTop.TabIndex = 1;

            // Bottom shadow strip on topbar
            var pnlTopShadow = new System.Windows.Forms.Panel();
            pnlTopShadow.BackColor = System.Drawing.Color.FromArgb(220, 225, 235);
            pnlTopShadow.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlTopShadow.Height = 1;
            this.panelTop.Controls.Add(pnlTopShadow);

            // DateTime label
            this.lblDateTime = new System.Windows.Forms.Label();
            this.lblDateTime.AutoSize = true;
            this.lblDateTime.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDateTime.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblDateTime.Location = new System.Drawing.Point(340, 20);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Text = "";

            this.panelTop.Controls.Add(this.btnLogout);
            this.panelTop.Controls.Add(this.btnGantiPassword);
            this.panelTop.Controls.Add(this.lblDateTime);
            this.panelTop.Controls.Add(this.lblUserInfo);

            this.btnLogout.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(965, 13);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 32);
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.btnGantiPassword.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnGantiPassword.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.btnGantiPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGantiPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnGantiPassword.ForeColor = System.Drawing.Color.White;
            this.btnGantiPassword.Location = new System.Drawing.Point(840, 13);
            this.btnGantiPassword.Name = "btnGantiPassword";
            this.btnGantiPassword.Size = new System.Drawing.Size(115, 32);
            this.btnGantiPassword.Text = "\U0001f511 Ganti Password";
            this.btnGantiPassword.UseVisualStyleBackColor = false;
            this.btnGantiPassword.Click += new System.EventHandler(this.btnGantiPassword_Click);

            this.lblUserInfo.AutoSize = true;
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(15, 32, 65);
            this.lblUserInfo.Location = new System.Drawing.Point(20, 17);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Text = "User: N/A";

            // panelContent
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(240, 244, 250);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(15);
            this.panelContent.TabIndex = 2;

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1300, 780);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelSidebar);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nusantara MTR — Sistem Workshop";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;

            this.panelSidebar.ResumeLayout(false);
            this.panelSidebarScroll.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);
        }

        // Field declarations
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelSidebarScroll;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Label lblAppSubtitle;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Label lblGroupMaster;
        private System.Windows.Forms.Button btnSparepart;
        private System.Windows.Forms.Button btnService;
        private System.Windows.Forms.Button btnSupplier;
        private System.Windows.Forms.Label lblGroupTransaksi;
        private System.Windows.Forms.Button btnPembelian;
        private System.Windows.Forms.Button btnPenjualan;
        private System.Windows.Forms.Label lblGroupReturn;
        private System.Windows.Forms.Button btnReturnPembelian;
        private System.Windows.Forms.Button btnReturnPenjualan;
        private System.Windows.Forms.Label lblGroupEstimasi;
        private System.Windows.Forms.Button btnEstimasi;
        private System.Windows.Forms.Label lblGroupLaporan;
        private System.Windows.Forms.Button btnLaporan;
        private System.Windows.Forms.Label lblGroupAdmin;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnAuditLog;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnGantiPassword;
        private System.Windows.Forms.Panel panelContent;
    }
}
