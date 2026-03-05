using bengkel.Helpers;
using bengkel.Models;
using bengkel.Services;

namespace bengkel.Forms
{
    public partial class PembelianForm : Form
    {
        private readonly PembelianService _pembelianService;
        private readonly SupplierService _supplierService;
        private readonly SparepartService _sparepartService;
        private readonly List<DetailPembelian> _cart = new();

        // ---- Header controls ----
        private Label lblTitle = null!;
        private TabControl tabMain = null!;
        // Tab Baru
        private ComboBox cmbSupplier = null!;
        private DateTimePicker dtpTanggal = null!;
        private TextBox txtNoPembelian = null!, txtDiskon = null!, txtPPN = null!, txtKeterangan = null!, txtTotal = null!, txtSubtotal = null!;
        private ComboBox cmbSparepart = null!;
        private TextBox txtJumlah = null!, txtHargaBeli = null!;
        private DataGridView dgvCart = null!;
        private Button btnSimpan = null!, btnBersihkan = null!;
        // Tab Riwayat
        private DataGridView dgvRiwayat = null!;
        private DateTimePicker dtpStart = null!, dtpEnd = null!;
        private DataGridView dgvDetail = null!;

        public PembelianForm()
        {
            _pembelianService = new PembelianService();
            _supplierService = new SupplierService();
            _sparepartService = new SparepartService();
            InitializeFormComponents();
            LoadSuppliers();
            LoadSpareparts();
            GenerateNomor();
        }

        private void InitializeFormComponents()
        {
            this.Text = "Manajemen Pembelian";
            this.ClientSize = new Size(1050, 650);
            this.BackColor = Color.FromArgb(240, 244, 250);

            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.White };
            lblTitle = new Label { Text = "\U0001f6d2 Manajemen Pembelian", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 32, 65), Location = new Point(20, 18), AutoSize = true };
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(new Panel { BackColor = Color.FromArgb(214, 40, 57), Dock = DockStyle.Bottom, Height = 3 });

            tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F) };
            this.Controls.Add(tabMain);
            this.Controls.Add(pnlHeader);

            // === Tab Baru ===
            var tabBaru = new TabPage("Pembelian Baru");
            tabMain.TabPages.Add(tabBaru);
            BuildTabBaru(tabBaru);

            // === Tab Riwayat ===
            var tabRiwayat = new TabPage("Riwayat Pembelian");
            tabMain.TabPages.Add(tabRiwayat);
            BuildTabRiwayat(tabRiwayat);

            tabMain.SelectedIndexChanged += (s, e) => { if (tabMain.SelectedIndex == 1) LoadRiwayat(); };
        }

        // ==============================
        //  TAB BARU
        // ==============================
        private void BuildTabBaru(TabPage tab)
        {
            tab.BackColor = Color.White;
            int lx = 15, ix = 130, iw = 220;

            AddLabel(tab, "No Pembelian", lx, 15); txtNoPembelian = AddTextbox(tab, ix, 12, iw, readOnly: true); txtNoPembelian.BackColor = Color.FromArgb(236, 240, 241);
            AddLabel(tab, "Tanggal", lx + 380, 15); dtpTanggal = new DateTimePicker { Font = new Font("Segoe UI", 10F), Location = new Point(ix + 380, 12), Size = new Size(200, 28), Format = DateTimePickerFormat.Short }; tab.Controls.Add(dtpTanggal);
            AddLabel(tab, "Supplier *", lx, 55); cmbSupplier = new ComboBox { Font = new Font("Segoe UI", 10F), Location = new Point(ix, 52), Size = new Size(iw + 150, 28), DropDownStyle = ComboBoxStyle.DropDownList }; tab.Controls.Add(cmbSupplier);
            AddLabel(tab, "Keterangan", lx + 380, 55); txtKeterangan = AddTextbox(tab, ix + 380, 52, 200);

            // Divider
            var panel1 = new Panel { Location = new Point(15, 95), Size = new Size(985, 2), BackColor = Color.FromArgb(200, 200, 200) }; tab.Controls.Add(panel1);

            // Cart header
            tab.Controls.Add(new Label { Text = "Tambah Item Sparepart:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(15, 108), AutoSize = true });
            AddLabel(tab, "Sparepart *", lx, 140); cmbSparepart = new ComboBox { Font = new Font("Segoe UI", 10F), Location = new Point(ix, 137), Size = new Size(260, 28), DropDownStyle = ComboBoxStyle.DropDownList }; tab.Controls.Add(cmbSparepart);
            cmbSparepart.SelectedIndexChanged += CmbSparepart_SelectedChanged;
            AddLabel(tab, "Jml *", lx + 400, 140); txtJumlah = AddTextbox(tab, ix + 400, 137, 70, "1");
            AddLabel(tab, "Harga Beli *", lx + 520, 140); txtHargaBeli = AddTextbox(tab, ix + 520, 137, 130, "0");
            var btnTambahItem = MakeBtn("+ Tambah", Color.FromArgb(52, 152, 219), new Point(ix + 660, 135));
            btnTambahItem.Click += BtnTambahItem_Click;
            tab.Controls.Add(btnTambahItem);

            // Grid
            dgvCart = BuildGrid(new Point(15, 175), new Size(985, 230));
            tab.Controls.Add(dgvCart);
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Idx", Visible = false });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "NamaSparepart", HeaderText = "Nama Sparepart", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Jumlah", HeaderText = "Jumlah", Width = 80 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "HargaBeli", HeaderText = "Harga Beli", Width = 130, DefaultCellStyle = { Format = "N0" } });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Subtotal", HeaderText = "Subtotal", Width = 140, DefaultCellStyle = { Format = "N0" } });
            var delCol = new DataGridViewButtonColumn { Name = "Hapus", HeaderText = "", Text = "Hapus", UseColumnTextForButtonValue = true, Width = 65 };
            dgvCart.Columns.Add(delCol);
            dgvCart.CellClick += DgvCart_CellClick;

            // Bottom summary
            int by = 415;
            AddLabel(tab, "Subtotal:", 700, by); txtSubtotal = AddTextbox(tab, 790, by - 3, 180, "0", readOnly: true); txtSubtotal.BackColor = Color.FromArgb(236, 240, 241);
            by += 35;
            AddLabel(tab, "Diskon (Rp):", 700, by); txtDiskon = AddTextbox(tab, 790, by - 3, 180, "0");
            txtDiskon.TextChanged += (s, e) => UpdateTotal();
            by += 35;
            AddLabel(tab, "PPN (Rp):", 700, by); txtPPN = AddTextbox(tab, 790, by - 3, 180, "0");
            txtPPN.TextChanged += (s, e) => UpdateTotal();
            by += 35;
            AddLabel(tab, "TOTAL:", 700, by);
            txtTotal = AddTextbox(tab, 790, by - 3, 180, "0", readOnly: true);
            txtTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtTotal.BackColor = Color.FromArgb(236, 240, 241);

            btnSimpan = MakeBtn("Simpan Pembelian", Color.FromArgb(46, 204, 113), new Point(700, 415 + 140));
            btnSimpan.Width = 180;
            btnSimpan.Click += BtnSimpan_Click;
            tab.Controls.Add(btnSimpan);

            btnBersihkan = MakeBtn("Bersihkan", Color.FromArgb(231, 76, 60), new Point(895, 415 + 140));
            btnBersihkan.Click += (s, e) => BersihkanForm();
            tab.Controls.Add(btnBersihkan);
        }

        // ==============================
        //  TAB RIWAYAT
        // ==============================
        private void BuildTabRiwayat(TabPage tab)
        {
            tab.BackColor = Color.White;
            tab.Controls.Add(new Label { Text = "Dari:", Font = new Font("Segoe UI", 10F), Location = new Point(15, 18), AutoSize = true });
            dtpStart = new DateTimePicker { Font = new Font("Segoe UI", 10F), Location = new Point(60, 14), Size = new Size(160, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) }; tab.Controls.Add(dtpStart);
            tab.Controls.Add(new Label { Text = "s/d:", Font = new Font("Segoe UI", 10F), Location = new Point(235, 18), AutoSize = true });
            dtpEnd = new DateTimePicker { Font = new Font("Segoe UI", 10F), Location = new Point(265, 14), Size = new Size(160, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Today }; tab.Controls.Add(dtpEnd);
            tab.Controls.Add(MakeBtn("Tampilkan",  Color.FromArgb(52, 152, 219), new Point(440, 12), 100, (s, e) => LoadRiwayat()));
            tab.Controls.Add(MakeBtn("🖨 Print PO",  Color.FromArgb(52,  73,  94), new Point(550, 12), 110, (s, e) => PrintSelectedPembelian()));
            tab.Controls.Add(MakeBtn("📊 Export",   Color.FromArgb(39, 174,  96), new Point(670, 12), 105, (s, e) => Helpers.ExportHelper.ExportGridToCsv(dgvRiwayat, "Riwayat_Pembelian")));
            if (SessionManager.IsAdmin)
                tab.Controls.Add(MakeBtn("🗑 Hapus", Color.FromArgb(192, 0, 0), new Point(785, 12), 95, (s, e) => HapusSelectedPembelian()));
            else
                tab.Controls.Add(MakeBtn("❌ Batalkan", Color.FromArgb(192, 80, 0), new Point(785, 12), 100, (s, e) => BatalkanSelectedPembelian()));

            dgvRiwayat = BuildGrid(new Point(15, 55), new Size(985, 220));
            tab.Controls.Add(dgvRiwayat);
            dgvRiwayat.SelectionChanged += (s, e) => LoadDetailRiwayat();

            tab.Controls.Add(new Label { Text = "Detail Item:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(15, 285), AutoSize = true });
            dgvDetail = BuildGrid(new Point(15, 308), new Size(985, 220));
            tab.Controls.Add(dgvDetail);
        }

        // ==============================
        //  HELPER BUILDERS
        // ==============================
        private Label AddLabel(Control parent, string text, int x, int y) { var l = new Label { Text = text, Font = new Font("Segoe UI", 9.5F), Location = new Point(x, y + 3), AutoSize = true }; parent.Controls.Add(l); return l; }
        private TextBox AddTextbox(Control parent, int x, int y, int w, string defVal = "", bool readOnly = false) { var t = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(x, y), Size = new Size(w, 28), Text = defVal, ReadOnly = readOnly }; parent.Controls.Add(t); return t; }
        private Button MakeBtn(string text, Color back, Point loc, int w = 100, EventHandler? click = null) { var b = new Button { Text = text, BackColor = back, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = loc, Size = new Size(w, 32), Cursor = Cursors.Hand }; b.FlatAppearance.BorderSize = 0; b.MouseEnter += (s, e) => b.BackColor = Color.FromArgb(214, 40, 57); b.MouseLeave += (s, e) => b.BackColor = back; if (click != null) b.Click += click; return b; }
        private Button MakeBtn(string text, Color back, Point loc) => MakeBtn(text, back, loc, 100);
        private DataGridView BuildGrid(Point loc, Size size)
        {
            var g = new DataGridView { Location = loc, Size = size, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle, RowHeadersVisible = false, Font = new Font("Segoe UI", 9F), MultiSelect = false, EnableHeadersVisualStyles = false, AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(245, 248, 250) } };
            g.RowTemplate.Height = 32;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 32, 65);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            return g;
        }

        // ==============================
        //  DATA LOADING
        // ==============================
        private void LoadSuppliers()
        {
            var list = _supplierService.GetAll();
            cmbSupplier.DataSource = list;
            cmbSupplier.DisplayMember = "NamaSupplier";
            cmbSupplier.ValueMember = "IdSupplier";
            cmbSupplier.SelectedIndex = -1;
        }

        private void LoadSpareparts()
        {
            var list = _sparepartService.GetAll();
            cmbSparepart.DataSource = list;
            cmbSparepart.DisplayMember = "NamaSparepart";
            cmbSparepart.ValueMember = "IdSparepart";
            cmbSparepart.SelectedIndex = -1;
        }

        private void GenerateNomor()
        {
            txtNoPembelian.Text = _pembelianService.GenerateNoPembelian();
        }

        private void CmbSparepart_SelectedChanged(object? sender, EventArgs e)
        {
            if (cmbSparepart.SelectedItem is Sparepart sp)
                txtHargaBeli.Text = sp.HargaBeli.ToString("F0");
        }

        // ==============================
        //  CART OPERATIONS
        // ==============================
        private void BtnTambahItem_Click(object? sender, EventArgs e)
        {
            if (cmbSparepart.SelectedItem is not Sparepart sp) { Validator.ShowError("Pilih sparepart."); return; }
            if (!int.TryParse(txtJumlah.Text, out int jml) || jml <= 0) { Validator.ShowError("Jumlah harus angka positif."); return; }
            if (!decimal.TryParse(txtHargaBeli.Text, out decimal harga) || harga <= 0) { Validator.ShowError("Harga beli harus lebih dari 0."); return; }

            // Merge if same sparepart already in cart
            var existing = _cart.FirstOrDefault(c => c.IdSparepart == sp.IdSparepart);
            if (existing != null)
            {
                existing.Jumlah += jml;
                existing.HargaBeli = harga; // allow price update
                existing.Subtotal = existing.Jumlah * existing.HargaBeli;
            }
            else
            {
                _cart.Add(new DetailPembelian { IdSparepart = sp.IdSparepart, NamaSparepart = sp.NamaSparepart, Jumlah = jml, HargaBeli = harga, Subtotal = jml * harga });
            }
            RefreshCart();
        }

        private void DgvCart_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCart.Columns[e.ColumnIndex].Name == "Hapus")
            {
                _cart.RemoveAt(e.RowIndex);
                RefreshCart();
            }
        }

        private void RefreshCart()
        {
            dgvCart.Rows.Clear();
            decimal sub = 0;
            for (int i = 0; i < _cart.Count; i++)
            {
                var d = _cart[i];
                dgvCart.Rows.Add(i, d.NamaSparepart, d.Jumlah, d.HargaBeli, d.Subtotal);
                sub += d.Subtotal;
            }
            txtSubtotal.Text = sub.ToString("N0");
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal.TryParse(txtSubtotal.Text.Replace(",", ""), out decimal sub);
            decimal.TryParse(txtDiskon.Text, out decimal diskon);
            decimal.TryParse(txtPPN.Text, out decimal ppn);
            txtTotal.Text = (sub - diskon + ppn).ToString("N0");
        }

        // ==============================
        //  SAVE
        // ==============================
        private void BtnSimpan_Click(object? sender, EventArgs e)
        {
            if (cmbSupplier.SelectedValue == null) { Validator.ShowError("Pilih supplier terlebih dahulu."); return; }
            if (_cart.Count == 0) { Validator.ShowError("Keranjang kosong. Tambahkan item pembelian."); return; }

            decimal.TryParse(txtDiskon.Text, out decimal diskon);
            decimal.TryParse(txtPPN.Text, out decimal ppn);

            var pembelian = new Pembelian
            {
                NoPembelian = txtNoPembelian.Text,
                TanggalPembelian = dtpTanggal.Value,
                IdSupplier = (int)cmbSupplier.SelectedValue!,
                Diskon = diskon,
                PPN = ppn,
                Keterangan = txtKeterangan.Text.Trim()
            };

            var (ok, msg) = _pembelianService.Simpan(pembelian, _cart);
            if (ok) { Validator.ShowSuccess("Pembelian berhasil disimpan.\n" + msg); BersihkanForm(); }
            else Validator.ShowError(msg);
        }

        private void BersihkanForm()
        {
            _cart.Clear();
            dgvCart.Rows.Clear();
            cmbSupplier.SelectedIndex = -1;
            cmbSparepart.SelectedIndex = -1;
            txtJumlah.Text = "1";
            txtHargaBeli.Text = "0";
            txtDiskon.Text = "0";
            txtPPN.Text = "0";
            txtSubtotal.Text = "0";
            txtTotal.Text = "0";
            txtKeterangan.Text = "";
            GenerateNomor();
        }

        // ==============================
        //  RIWAYAT
        // ==============================
        private void LoadRiwayat()
        {
            try
            {
                var data = _pembelianService.GetAll(dtpStart.Value.Date, dtpEnd.Value.Date.AddDays(1).AddSeconds(-1));
                var dt = new System.Data.DataTable();
                dt.Columns.Add("IdPembelian", typeof(int));
                dt.Columns.Add("No Pembelian");
                dt.Columns.Add("Tanggal");
                dt.Columns.Add("Supplier");
                dt.Columns.Add("Subtotal", typeof(decimal));
                dt.Columns.Add("Diskon", typeof(decimal));
                dt.Columns.Add("PPN", typeof(decimal));
                dt.Columns.Add("Total", typeof(decimal));
                dt.Columns.Add("Status");

                foreach (var p in data)
                    dt.Rows.Add(p.IdPembelian, p.NoPembelian, p.TanggalPembelian.ToString("dd/MM/yyyy"), p.NamaSupplier, p.Subtotal, p.Diskon, p.PPN, p.TotalBiaya, p.StatusPembelian.ToString());

                dgvRiwayat.DataSource = dt;
                dgvRiwayat.Columns["IdPembelian"].Visible = false;
                foreach (DataGridViewColumn c in dgvRiwayat.Columns)
                    if (c.Name is "Subtotal" or "Diskon" or "PPN" or "Total") c.DefaultCellStyle.Format = "N0";
                foreach (DataGridViewRow row in dgvRiwayat.Rows)
                {
                    string? st = row.Cells["Status"].Value?.ToString();
                    row.DefaultCellStyle.ForeColor = st == "Cancelled" ? Color.FromArgb(192, 57, 43)
                        : st == "Completed" ? Color.FromArgb(39, 174, 96) : Color.Black;
                }
            }
            catch (Exception ex) { Logger.LogError("Error load riwayat pembelian", ex); Validator.ShowError("Gagal memuat riwayat: " + ex.Message); }
        }

        private void PrintSelectedPembelian()
        {
            if (dgvRiwayat.SelectedRows.Count == 0) { Validator.ShowError("Pilih baris pembelian yang ingin dicetak."); return; }
            try
            {
                int id = Convert.ToInt32(dgvRiwayat.SelectedRows[0].Cells["IdPembelian"].Value);
                var pb = _pembelianService.GetById(id);
                if (pb == null) { Validator.ShowError("Data pembelian tidak ditemukan."); return; }
                var details = _pembelianService.GetDetails(id);
                Helpers.PrintHelper.PrintPembelian(pb, details);
            }
            catch (Exception ex) { Logger.LogError("Error print pembelian", ex); Validator.ShowError(ex.Message); }
        }

        private void LoadDetailRiwayat()
        {
            if (dgvRiwayat.SelectedRows.Count == 0) return;
            try
            {
                int id = Convert.ToInt32(dgvRiwayat.SelectedRows[0].Cells["IdPembelian"].Value);
                var details = _pembelianService.GetDetails(id);
                var dt = new System.Data.DataTable();
                dt.Columns.Add("Nama Sparepart");
                dt.Columns.Add("Jumlah", typeof(int));
                dt.Columns.Add("Harga Beli", typeof(decimal));
                dt.Columns.Add("Subtotal", typeof(decimal));

                foreach (var d in details)
                    dt.Rows.Add(d.NamaSparepart, d.Jumlah, d.HargaBeli, d.Subtotal);

                dgvDetail.DataSource = dt;
                foreach (DataGridViewColumn c in dgvDetail.Columns)
                    if (c.Name is "Harga Beli" or "Subtotal") c.DefaultCellStyle.Format = "N0";
            }
            catch (Exception ex) { Logger.LogError("Error load detail pembelian", ex); }
        }

        private void BatalkanSelectedPembelian()
        {
            if (dgvRiwayat.SelectedRows.Count == 0) { Validator.ShowError("Pilih baris pembelian yang ingin dibatalkan."); return; }
            try
            {
                int id = Convert.ToInt32(dgvRiwayat.SelectedRows[0].Cells["IdPembelian"].Value);
                string no = dgvRiwayat.SelectedRows[0].Cells["No Pembelian"]?.Value?.ToString() ?? $"#{id}";
                if (MessageBox.Show($"Batalkan pembelian {no}?\nStok sparepart akan disesuaikan kembali.\nData tetap tersimpan dengan status Cancelled.",
                    "Konfirmasi Batalkan", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                var (ok, msg) = _pembelianService.Cancel(id);
                if (ok) { Validator.ShowSuccess(msg); LoadRiwayat(); }
                else Validator.ShowError(msg);
            }
            catch (Exception ex) { Logger.LogError("Error batalkan pembelian", ex); Validator.ShowError(ex.Message); }
        }

        private void HapusSelectedPembelian()
        {
            if (dgvRiwayat.SelectedRows.Count == 0) { Validator.ShowError("Pilih baris pembelian yang ingin dibatalkan."); return; }
            try
            {
                int id = Convert.ToInt32(dgvRiwayat.SelectedRows[0].Cells["IdPembelian"].Value);
                string no = dgvRiwayat.SelectedRows[0].Cells["No Pembelian"]?.Value?.ToString() ?? $"#{id}";
                if (MessageBox.Show($"Hapus PERMANEN pembelian {no}?\nStok sparepart akan disesuaikan kembali.\nData tidak dapat dipulihkan!",
                    "Konfirmasi Hapus Permanen", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                var (ok, msg) = _pembelianService.Delete(id);
                if (ok) { Validator.ShowSuccess(msg); LoadRiwayat(); }
                else Validator.ShowError(msg);
            }
            catch (Exception ex) { Logger.LogError("Error hapus pembelian", ex); Validator.ShowError(ex.Message); }
        }
    }
}
