using bengkel.Helpers;

namespace bengkel.Forms
{
    public partial class SettingsForm : Form
    {
        private TextBox txtName = null!, txtAddress = null!, txtCity = null!;
        private TextBox txtPhone = null!, txtEmail = null!;

        public SettingsForm()
        {
            BuildUI();
            LoadCurrentSettings();
        }

        private void BuildUI()
        {
            this.Text = "Pengaturan Aplikasi";
            this.ClientSize = new Size(720, 480);
            this.BackColor = Color.FromArgb(240, 244, 250);
            this.FormBorderStyle = FormBorderStyle.None;

            // ── Header ──────────────────────────────────────────────────────
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top, Height = 72,
                BackColor = Color.White
            };
            pnlHeader.Controls.Add(new Label
            {
                Text = "⚙️ Pengaturan Aplikasi",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 32, 65),
                Location = new Point(20, 18), AutoSize = true
            });
            pnlHeader.Controls.Add(new Panel { BackColor = Color.FromArgb(214, 40, 57), Dock = DockStyle.Bottom, Height = 3 });

            // ── Section title ───────────────────────────────────────────────
            var pnlSection = new Panel { Dock = DockStyle.Top, Height = 36, BackColor = Color.FromArgb(240, 244, 250) };
            pnlSection.Controls.Add(new Label
            {
                Text = "📋 Informasi Perusahaan / Bengkel",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 32, 65),
                Location = new Point(20, 9), AutoSize = true
            });
            this.Controls.Add(pnlSection);

            // ── Fields ──────────────────────────────────────────────────────
            int lx = 40, tx = 220, fy = 116, gap = 52;
            var fields = new (string Label, string Hint)[]
            {
                ("Nama Bengkel / Perusahaan:", "Bengkel Maju Jaya"),
                ("Alamat:", "Jl. Raya No. 1"),
                ("Kota:", "Jakarta"),
                ("Nomor Telepon:", "021-000-0000"),
                ("Email:", "info@bengkel.com"),
            };
            TextBox[] boxes = { txtName = T(), txtAddress = T(), txtCity = T(), txtPhone = T(), txtEmail = T() };

            for (int i = 0; i < fields.Length; i++)
            {
                int y = fy + i * gap;
                this.Controls.Add(new Label
                {
                    Text = fields[i].Label,
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.FromArgb(80, 80, 80),
                    Location = new Point(lx, y + 8), AutoSize = true
                });
                boxes[i].Location = new Point(tx, y);
                boxes[i].PlaceholderText = fields[i].Hint;
                this.Controls.Add(boxes[i]);
            }

            // ── Info label ──────────────────────────────────────────────────
            this.Controls.Add(new Label
            {
                Text = "ℹ️ Data ini akan tampil pada nota cetak (Print).",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(52, 152, 219),
                Location = new Point(lx, fy + fields.Length * gap + 4), AutoSize = true
            });

            // ── Bottom buttons ──────────────────────────────────────────────
            var pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom, Height = 60,
                BackColor = Color.FromArgb(240, 244, 250)
            };

            var btnSave = new Button
            {
                Text = "✔ Simpan", BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(130, 36), Location = new Point(440, 12),
                Cursor = Cursors.Hand, Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.MouseEnter += (s, e) => btnSave.BackColor = Color.FromArgb(214, 40, 57);
            btnSave.MouseLeave += (s, e) => btnSave.BackColor = Color.FromArgb(39, 174, 96);
            btnSave.Click += BtnSave_Click;

            var btnCancel = new Button
            {
                Text = "✖ Batal", BackColor = Color.FromArgb(189, 195, 199),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F),
                Size = new Size(130, 36), Location = new Point(580, 12),
                Cursor = Cursors.Hand, Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.MouseEnter += (s, e) => btnCancel.BackColor = Color.FromArgb(127, 140, 141);
            btnCancel.MouseLeave += (s, e) => btnCancel.BackColor = Color.FromArgb(189, 195, 199);
            btnCancel.Click += (s, e) => { /* Parent navigates away; just reload */ LoadCurrentSettings(); };

            pnlBottom.Controls.Add(btnSave);
            pnlBottom.Controls.Add(btnCancel);
            this.Controls.Add(pnlBottom);
            this.Controls.Add(pnlHeader); // Last = very top Dock
        }

        private TextBox T() => new TextBox
        {
            Size = new Size(440, 30), Font = new Font("Segoe UI", 10.5F),
            BorderStyle = BorderStyle.FixedSingle
        };

        private void LoadCurrentSettings()
        {
            txtName.Text    = AppSettings.CompanyName;
            txtAddress.Text = AppSettings.CompanyAddress;
            txtCity.Text    = AppSettings.CompanyCity;
            txtPhone.Text   = AppSettings.CompanyPhone;
            txtEmail.Text   = AppSettings.CompanyEmail;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                Validator.ShowError("Nama bengkel tidak boleh kosong.");
                txtName.Focus();
                return;
            }

            AppSettings.SaveCompanyInfo(
                txtName.Text, txtAddress.Text, txtCity.Text,
                txtPhone.Text, txtEmail.Text);

            Validator.ShowSuccess("Pengaturan berhasil disimpan.", "Sukses");
        }
    }
}
