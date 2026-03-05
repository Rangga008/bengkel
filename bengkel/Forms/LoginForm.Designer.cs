namespace bengkel.Forms
{
    partial class LoginForm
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
            // ── Controls ──
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin    = new System.Windows.Forms.Button();
            this.lblTitle    = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // ─────────────────────────────────────────────────
            //  LEFT BRANDING PANEL
            // ─────────────────────────────────────────────────
            var panelLeft = new System.Windows.Forms.Panel();
            panelLeft.BackColor = System.Drawing.Color.FromArgb(15, 32, 65);
            panelLeft.Dock      = System.Windows.Forms.DockStyle.Left;
            panelLeft.Width     = 390;

            var lIcon = new System.Windows.Forms.Label {
                Text      = "🔧",
                Font      = new System.Drawing.Font("Segoe UI Emoji", 52F),
                AutoSize  = true,
                Location  = new System.Drawing.Point(150, 145),
                BackColor = System.Drawing.Color.Transparent
            };

            var lblBrand = new System.Windows.Forms.Label {
                Text      = "NUSANTARA MTR",
                Font      = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                AutoSize  = false, Size = new System.Drawing.Size(350, 50),
                Location  = new System.Drawing.Point(20, 270),
                BackColor = System.Drawing.Color.Transparent
            };

            var lblTagline = new System.Windows.Forms.Label {
                Text      = "Sistem Manajemen Workshop Profesional",
                Font      = new System.Drawing.Font("Segoe UI", 9.5F),
                ForeColor = System.Drawing.Color.FromArgb(155, 195, 235),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                AutoSize  = false, Size = new System.Drawing.Size(350, 26),
                Location  = new System.Drawing.Point(20, 325),
                BackColor = System.Drawing.Color.Transparent
            };

            var pnlAccent = new System.Windows.Forms.Panel {
                BackColor = System.Drawing.Color.FromArgb(214, 40, 57),
                Size      = new System.Drawing.Size(60, 4),
                Location  = new System.Drawing.Point(165, 362)
            };

            var lblFeatures = new System.Windows.Forms.Label {
                Text      = "✔ Stok & Sparepart   ✔ Penjualan & Pembelian\n✔ Estimasi Biaya       ✔ Laporan & Audit",
                Font      = new System.Drawing.Font("Segoe UI", 8.5F),
                ForeColor = System.Drawing.Color.FromArgb(120, 165, 210),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                AutoSize  = false, Size = new System.Drawing.Size(350, 50),
                Location  = new System.Drawing.Point(20, 385),
                BackColor = System.Drawing.Color.Transparent
            };

            var lblCopy = new System.Windows.Forms.Label {
                Text      = "© 2026 Nusantara MTR. All rights reserved.",
                Font      = new System.Drawing.Font("Segoe UI", 8F),
                ForeColor = System.Drawing.Color.FromArgb(90, 130, 175),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                AutoSize  = false, Size = new System.Drawing.Size(390, 24),
                Location  = new System.Drawing.Point(0, 555),
                BackColor = System.Drawing.Color.Transparent
            };

            panelLeft.Controls.AddRange(new System.Windows.Forms.Control[] {
                lIcon, lblBrand, lblTagline, pnlAccent, lblFeatures, lblCopy
            });

            // ─────────────────────────────────────────────────
            //  RIGHT LOGIN PANEL
            // ─────────────────────────────────────────────────
            var panelRight = new System.Windows.Forms.Panel();
            panelRight.BackColor = System.Drawing.Color.White;
            panelRight.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.panelMain       = panelRight; // compat alias

            this.lblTitle.Text      = "Selamat Datang 👋";
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 32, 65);
            this.lblTitle.AutoSize  = true;
            this.lblTitle.Location  = new System.Drawing.Point(65, 105);
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;

            var lblSub = new System.Windows.Forms.Label {
                Text      = "Masuk ke akun Anda untuk melanjutkan",
                Font      = new System.Drawing.Font("Segoe UI", 9.5F),
                ForeColor = System.Drawing.Color.FromArgb(107, 114, 128),
                AutoSize  = true, Location = new System.Drawing.Point(65, 155),
                BackColor = System.Drawing.Color.Transparent
            };

            // Divider under subtitle
            var pnlDiv = new System.Windows.Forms.Panel {
                BackColor = System.Drawing.Color.FromArgb(230, 234, 240),
                Size      = new System.Drawing.Size(330, 1),
                Location  = new System.Drawing.Point(65, 195)
            };

            this.lblUsername.Text      = "USERNAME";
            this.lblUsername.Font      = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblUsername.AutoSize  = true;
            this.lblUsername.Location  = new System.Drawing.Point(65, 215);
            this.lblUsername.BackColor = System.Drawing.Color.Transparent;

            this.txtUsername.Font          = new System.Drawing.Font("Segoe UI", 11F);
            this.txtUsername.Location      = new System.Drawing.Point(65, 238);
            this.txtUsername.Size          = new System.Drawing.Size(330, 32);
            this.txtUsername.BorderStyle   = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.PlaceholderText = "Masukkan username";
            this.txtUsername.TabIndex      = 1;

            this.lblPassword.Text      = "PASSWORD";
            this.lblPassword.Font      = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPassword.AutoSize  = true;
            this.lblPassword.Location  = new System.Drawing.Point(65, 294);
            this.lblPassword.BackColor = System.Drawing.Color.Transparent;

            this.txtPassword.Font          = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPassword.Location      = new System.Drawing.Point(65, 317);
            this.txtPassword.Size          = new System.Drawing.Size(330, 32);
            this.txtPassword.PasswordChar  = '●';
            this.txtPassword.BorderStyle   = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.PlaceholderText = "Masukkan password";
            this.txtPassword.TabIndex      = 2;

            this.btnLogin.Text      = "  MASUK →";
            this.btnLogin.Font      = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(15, 32, 65);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Location  = new System.Drawing.Point(65, 378);
            this.btnLogin.Size      = new System.Drawing.Size(330, 50);
            this.btnLogin.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.TabIndex  = 3;
            this.btnLogin.Click    += new System.EventHandler(this.btnLogin_Click);
            this.btnLogin.MouseEnter += (s, e) => this.btnLogin.BackColor = System.Drawing.Color.FromArgb(214, 40, 57);
            this.btnLogin.MouseLeave += (s, e) => this.btnLogin.BackColor = System.Drawing.Color.FromArgb(15, 32, 65);

            var lblHint = new System.Windows.Forms.Label {
                Text      = "Tekan Enter dari field Password untuk login",
                Font      = new System.Drawing.Font("Segoe UI", 8F),
                ForeColor = System.Drawing.Color.FromArgb(180, 188, 200),
                AutoSize  = true, Location = new System.Drawing.Point(65, 438),
                BackColor = System.Drawing.Color.Transparent
            };

            var lblVer = new System.Windows.Forms.Label {
                Text      = "v2.0 · Nusantara MTR Workshop System",
                Font      = new System.Drawing.Font("Segoe UI", 8F),
                ForeColor = System.Drawing.Color.FromArgb(190, 195, 205),
                AutoSize  = true, Location = new System.Drawing.Point(115, 556),
                BackColor = System.Drawing.Color.Transparent
            };

            panelRight.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle, lblSub, pnlDiv,
                this.lblUsername, this.txtUsername,
                this.lblPassword, this.txtPassword,
                this.btnLogin, lblHint, lblVer
            });

            // ─────────────────────────────────────────────────
            //  FORM
            // ─────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor     = System.Drawing.Color.FromArgb(15, 32, 65);
            this.ClientSize    = new System.Drawing.Size(860, 590);
            this.Controls.Add(panelRight);
            this.Controls.Add(panelLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox   = false;
            this.MinimizeBox   = true;
            this.Name          = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text          = "Login — Nusantara MTR";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelMain; // alias to panelRight for compat
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblTitle;
    }
}
