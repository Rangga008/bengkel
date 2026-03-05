using bengkel.Helpers;
using bengkel.Models;
using bengkel.Models.Enums;
using bengkel.Services;

namespace bengkel.Forms
{
    public partial class ReturnPenjualanForm : Form
    {
        private readonly ReturnService _returnService;
        private readonly List<DetailReturnPenjualan> _cart = new();
        private Penjualan? _selectedPenjualan;

        private ComboBox cmbPenjualan = null!;
        private Label lblInfo = null!;
        private DataGridView dgvItems = null!, dgvCart = null!, dgvRiwayat = null!;
        private TextBox txtAlasan = null!, txtNoReturn = null!, txtTotal = null!;
        private TabControl tabMain = null!;
        private DateTimePicker dtpStart = null!, dtpEnd = null!;

        public ReturnPenjualanForm()
        {
            _returnService = new ReturnService();
            InitializeFormComponents();
            LoadPenjualanList();
            GenerateNoReturn();
        }

        private void InitializeFormComponents()
        {
            this.Text = "Return Penjualan";
            this.ClientSize = new Size(1050, 650);
            this.BackColor = Color.FromArgb(240, 244, 250);

            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.White };
            pnlHeader.Controls.Add(new Label { Text = "\u21aa Return Penjualan", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 32, 65), Location = new Point(20, 18), AutoSize = true });
            pnlHeader.Controls.Add(new Panel { BackColor = Color.FromArgb(214, 40, 57), Dock = DockStyle.Bottom, Height = 3 });

            tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F) };
            this.Controls.Add(tabMain);
            this.Controls.Add(pnlHeader);

            var tabBaru = new TabPage("Buat Return") { BackColor = Color.White };
            tabMain.TabPages.Add(tabBaru);
            BuildTabBaru(tabBaru);

            var tabRiwayat = new TabPage("Riwayat Return") { BackColor = Color.White };
            tabMain.TabPages.Add(tabRiwayat);
            BuildTabRiwayat(tabRiwayat);

            tabMain.SelectedIndexChanged += (s, e) => { if (tabMain.SelectedIndex == 1) LoadRiwayat(); };
        }

        private void BuildTabBaru(TabPage tab)
        {
            AddL(tab, "No Return:", 15, 18); txtNoReturn = AddT(tab, 100, 15, 180, true); txtNoReturn.BackColor = Color.FromArgb(236, 240, 241);
            AddL(tab, "Faktur Penjualan:", 300, 18);
            cmbPenjualan = new ComboBox { Font = new Font("Segoe UI", 9.5F), DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(420, 15), Size = new Size(400, 27) };
            tab.Controls.Add(cmbPenjualan);
            cmbPenjualan.SelectedIndexChanged += CmbPenjualan_Changed;

            lblInfo = new Label { Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(127, 140, 141), Location = new Point(15, 50), AutoSize = true, Text = "Pilih faktur penjualan untuk melihat item sparepart" };
            tab.Controls.Add(lblInfo);

            tab.Controls.Add(new Label { Text = "Item Sparepart Penjualan:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(15, 80), AutoSize = true });
            dgvItems = BG(new Point(15, 103), new Size(490, 200)); tab.Controls.Add(dgvItems);
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "IdSP", Visible = false });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "IdDetailPJ", Visible = false });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "NamaSP", HeaderText = "Sparepart", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "JmlJual", HeaderText = "Jml Jual", Width = 80 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "HargaJual", HeaderText = "Harga Jual", Width = 100, DefaultCellStyle = { Format = "N0" } });
            dgvItems.Columns.Add(new DataGridViewButtonColumn { Name = "PilihItem", HeaderText = "Pilih", Text = "Pilih", UseColumnTextForButtonValue = true, Width = 65 });
            dgvItems.CellClick += DgvItems_CellClick;

            tab.Controls.Add(new Label { Text = "Keranjang Return:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(525, 80), AutoSize = true });
            dgvCart = BG(new Point(525, 103), new Size(490, 200)); tab.Controls.Add(dgvCart);
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "IdxC", Visible = false });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "NamaSPC", HeaderText = "Sparepart", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "JmlReturn", HeaderText = "Jml Return", Width = 90 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "HargaC", HeaderText = "Harga Jual", Width = 100, DefaultCellStyle = { Format = "N0" } });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "SubC", HeaderText = "Subtotal", Width = 100, DefaultCellStyle = { Format = "N0" } });
            dgvCart.Columns.Add(new DataGridViewButtonColumn { Name = "HapusC", HeaderText = "", Text = "X", UseColumnTextForButtonValue = true, Width = 35 });
            dgvCart.CellClick += (s, e) => { if (e.RowIndex >= 0 && dgvCart.Columns[e.ColumnIndex].Name == "HapusC") { _cart.RemoveAt(e.RowIndex); RefreshCart(); } };

            AddL(tab, "Alasan Return:", 15, 315); txtAlasan = AddT(tab, 120, 312, 800);
            AddL(tab, "Total Return:", 700, 355); txtTotal = AddT(tab, 790, 352, 170, true); txtTotal.BackColor = Color.FromArgb(236, 240, 241); txtTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            var btnSimpan = MB("Simpan Return", Color.FromArgb(231, 76, 60), new Point(700, 400), 160);
            btnSimpan.Click += BtnSimpan_Click;
            tab.Controls.Add(btnSimpan);

            var btnBersih = MB("Bersihkan", Color.FromArgb(149, 165, 166), new Point(875, 400));
            btnBersih.Click += (s, e) => BersihkanForm();
            tab.Controls.Add(btnBersih);
        }

        private void BuildTabRiwayat(TabPage tab)
        {
            tab.Controls.Add(new Label { Text = "Dari:", Font = new Font("Segoe UI", 10F), Location = new Point(15, 18), AutoSize = true });
            dtpStart = new DateTimePicker { Font = new Font("Segoe UI", 10F), Location = new Point(60, 14), Size = new Size(155, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) }; tab.Controls.Add(dtpStart);
            tab.Controls.Add(new Label { Text = "s/d:", Font = new Font("Segoe UI", 10F), Location = new Point(228, 18), AutoSize = true });
            dtpEnd = new DateTimePicker { Font = new Font("Segoe UI", 10F), Location = new Point(258, 14), Size = new Size(155, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Today }; tab.Controls.Add(dtpEnd);
            tab.Controls.Add(MB("Tampilkan",  Color.FromArgb(52, 152, 219), new Point(428, 12), 100, (s, e) => LoadRiwayat()));
            tab.Controls.Add(MB("✅ Approve",  Color.FromArgb(46, 204, 113), new Point(538, 12), 100, (s, e) => UbahStatusReturn(ReturnStatus.Approved)));
            tab.Controls.Add(MB("❌ Tolak",    Color.FromArgb(231, 76,  60), new Point(648, 12),  85, (s, e) => UbahStatusReturn(ReturnStatus.Rejected)));
            tab.Controls.Add(MB("📊 Export",  Color.FromArgb(39, 174,  96), new Point(743, 12), 110, (s, e) => Helpers.ExportHelper.ExportGridToCsv(dgvRiwayat, "Return_Penjualan")));
            tab.Controls.Add(MB("🖨 Print",   Color.FromArgb(52,  73,  94), new Point(863, 12),  90, (s, e) => PrintSelectedReturn()));
            if (SessionManager.IsAdmin)
                tab.Controls.Add(MB("🗑 Hapus", Color.FromArgb(192, 0, 0), new Point(963, 12), 90, (s, e) => HapusSelectedReturn()));

            dgvRiwayat = BG(new Point(15, 55), new Size(1005, 470)); tab.Controls.Add(dgvRiwayat);
        }

        private Label AddL(Control p, string t, int x, int y) { var l = new Label { Text = t, Font = new Font("Segoe UI", 9.5F), Location = new Point(x, y + 3), AutoSize = true }; p.Controls.Add(l); return l; }
        private TextBox AddT(Control p, int x, int y, int w, bool ro = false, string v = "") { var t = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(x, y), Size = new Size(w, 27), ReadOnly = ro, Text = v }; p.Controls.Add(t); return t; }
        private Button MB(string text, Color back, Point loc, int w = 95, EventHandler? click = null) { var b = new Button { Text = text, BackColor = back, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = loc, Size = new Size(w, 31), Cursor = Cursors.Hand }; b.FlatAppearance.BorderSize = 0; b.MouseEnter += (s, e) => b.BackColor = Color.FromArgb(214, 40, 57); b.MouseLeave += (s, e) => b.BackColor = back; if (click != null) b.Click += click; return b; }
        private Button MB(string text, Color back, Point loc) => MB(text, back, loc, 95);
        private DataGridView BG(Point loc, Size size) { var g = new DataGridView { Location = loc, Size = size, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle, RowHeadersVisible = false, Font = new Font("Segoe UI", 9F), MultiSelect = false, EnableHeadersVisualStyles = false, AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(245, 248, 250) } }; g.RowTemplate.Height = 30; g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 32, 65); g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); return g; }

        private void PrintSelectedReturn()
        {
            if (dgvRiwayat.SelectedRows.Count == 0) { Validator.ShowError("Pilih baris return yang ingin dicetak."); return; }
            var row = dgvRiwayat.SelectedRows[0];
            var title  = "NOTA RETURN PENJUALAN";
            var line1  = $"No: {row.Cells["No Return"].Value}  |  Tanggal: {row.Cells["Tanggal"].Value}  |  No Nota: {row.Cells["No Penjualan"].Value}";
            var line2  = $"Alasan: {row.Cells["Alasan"].Value}  |  Total Refund: Rp {Convert.ToDecimal(row.Cells["Total"].Value):N0}";
            Helpers.PrintHelper.PrintReport(title, line1 + "\n" + line2,
                dgvRiwayat.DataSource as System.Data.DataTable ?? new System.Data.DataTable());
        }

        private void LoadPenjualanList()
        {
            try
            {
                var list = _returnService.GetPenjualanList();
                cmbPenjualan.Items.Clear();
                cmbPenjualan.Items.Add(new Penjualan { NoPenjualan = "-- Pilih Faktur --", IdPenjualan = 0 });
                foreach (var p in list) cmbPenjualan.Items.Add(p);
                cmbPenjualan.DisplayMember = "NoPenjualan";
                cmbPenjualan.ValueMember = "IdPenjualan";
                cmbPenjualan.SelectedIndex = 0;
            }
            catch (Exception ex) { Logger.LogError("Error loading penjualan list", ex); }
        }

        private void GenerateNoReturn() { try { txtNoReturn.Text = _returnService.GenerateNoReturnPenjualan(); } catch { } }

        private void CmbPenjualan_Changed(object? sender, EventArgs e)
        {
            dgvItems.Rows.Clear(); _cart.Clear(); RefreshCart(); _selectedPenjualan = null;
            if (cmbPenjualan.SelectedItem is not Penjualan p || p.IdPenjualan == 0) return;
            _selectedPenjualan = p;
            lblInfo.Text = $"Customer: {p.NamaCustomer} | No Plat: {p.NomorPlat} | Total: Rp {p.TotalBiaya:N0}";
            try
            {
                var details = _returnService.GetDetailPenjualanSpareparts(p.IdPenjualan);
                foreach (var d in details) dgvItems.Rows.Add(d.IdSparepart, d.IdDetailPenjualanSparepart, d.NamaSparepart, d.Jumlah, d.HargaJual, "Pilih");
            }
            catch (Exception ex) { Logger.LogError("Error loading detail penjualan", ex); }
        }

        private void DgvItems_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvItems.Columns[e.ColumnIndex].Name != "PilihItem") return;
            var row = dgvItems.Rows[e.RowIndex];
            int idSP = Convert.ToInt32(row.Cells["IdSP"].Value);
            int idDetailPJ = Convert.ToInt32(row.Cells["IdDetailPJ"].Value);
            string nama = row.Cells["NamaSP"].Value?.ToString() ?? "";
            int jmlJual = Convert.ToInt32(row.Cells["JmlJual"].Value);
            decimal harga = Convert.ToDecimal(row.Cells["HargaJual"].Value);

            // Block duplicate — each detail line can only be returned once
            if (_cart.Any(c => c.IdDetailPenjualanSparepart == idDetailPJ))
            {
                Validator.ShowError($"'{nama}' sudah ada di keranjang return. Hapus dulu jika ingin mengubah jumlah.");
                return;
            }

            using var qDlg = new QuantityInputDialog($"Jumlah return untuk '{nama}' (max {jmlJual}):", jmlJual);
            if (qDlg.ShowDialog(this) != DialogResult.OK) return;
            int jmlReturn = qDlg.Quantity;

            _cart.Add(new DetailReturnPenjualan { IdSparepart = idSP, IdDetailPenjualanSparepart = idDetailPJ, NamaSparepart = nama, JumlahReturn = jmlReturn, HargaJual = harga, Subtotal = jmlReturn * harga });
            RefreshCart();
        }

        private void RefreshCart()
        {
            dgvCart.Rows.Clear();
            decimal total = 0;
            for (int i = 0; i < _cart.Count; i++) { var d = _cart[i]; dgvCart.Rows.Add(i, d.NamaSparepart, d.JumlahReturn, d.HargaJual, d.Subtotal, "X"); total += d.Subtotal; }
            txtTotal.Text = total.ToString("N0");
        }

        private void BtnSimpan_Click(object? sender, EventArgs e)
        {
            if (_selectedPenjualan == null) { Validator.ShowError("Pilih faktur penjualan terlebih dahulu."); return; }
            if (_cart.Count == 0) { Validator.ShowError("Keranjang return kosong."); return; }
            var returnPenjualan = new ReturnPenjualan { NoReturn = txtNoReturn.Text, IdPenjualan = _selectedPenjualan.IdPenjualan, TanggalReturn = DateTime.Now, Alasan = txtAlasan.Text.Trim() };
            var (ok, msg) = _returnService.SimpanReturnPenjualan(returnPenjualan, _cart);
            if (ok) { Validator.ShowSuccess("Return berhasil disimpan."); BersihkanForm(); }
            else Validator.ShowError(msg);
        }

        private void BersihkanForm()
        {
            _cart.Clear(); _selectedPenjualan = null;
            dgvItems.Rows.Clear(); dgvCart.Rows.Clear();
            cmbPenjualan.SelectedIndex = 0;
            txtAlasan.Text = ""; txtTotal.Text = "0";
            lblInfo.Text = "Pilih faktur penjualan untuk melihat item sparepart";
            GenerateNoReturn();
        }

        private void LoadRiwayat()
        {
            try
            {
                var data = _returnService.GetAllReturnPenjualan(dtpStart.Value.Date, dtpEnd.Value.Date.AddDays(1).AddSeconds(-1));
                var dt = new System.Data.DataTable();
                dt.Columns.Add("Id", typeof(int)); dt.Columns.Add("No Return"); dt.Columns.Add("Tanggal"); dt.Columns.Add("No Penjualan"); dt.Columns.Add("Total", typeof(decimal)); dt.Columns.Add("Status"); dt.Columns.Add("Alasan");
                foreach (var r in data) dt.Rows.Add(r.IdReturnPenjualan, r.NoReturn, r.TanggalReturn.ToString("dd/MM/yyyy"), r.NoPenjualan, r.TotalReturn, r.StatusText, r.Alasan);
                dgvRiwayat.DataSource = dt;
                dgvRiwayat.Columns["Id"].Visible = false;
                if (dgvRiwayat.Columns.Contains("Total")) dgvRiwayat.Columns["Total"].DefaultCellStyle.Format = "N0";
                foreach (DataGridViewRow row in dgvRiwayat.Rows)
                {
                    string? st = row.Cells["Status"].Value?.ToString();
                    row.DefaultCellStyle.ForeColor = st == "Approved" ? Color.FromArgb(39, 174, 96)
                        : st == "Rejected" ? Color.FromArgb(192, 57, 43) : Color.FromArgb(241, 196, 15);
                }
            }
            catch (Exception ex) { Logger.LogError("Error load riwayat return penjualan", ex); Validator.ShowError(ex.Message); }
        }

        private void UbahStatusReturn(ReturnStatus status)
        {
            if (dgvRiwayat.SelectedRows.Count == 0) { Validator.ShowError("Pilih baris return terlebih dahulu."); return; }
            int id = Convert.ToInt32(dgvRiwayat.SelectedRows[0].Cells["Id"].Value);
            string noReturn = dgvRiwayat.SelectedRows[0].Cells["No Return"].Value?.ToString() ?? "";
            string currentStatus = dgvRiwayat.SelectedRows[0].Cells["Status"].Value?.ToString() ?? "";
            if (currentStatus == status.ToString()) { Validator.ShowWarning($"Status sudah {status}."); return; }
            if (!Validator.ConfirmAction($"Ubah status return '{noReturn}' menjadi {status}?")) return;
            var (ok, msg) = _returnService.UpdateReturnPenjualanStatus(id, status);
            if (ok) { Validator.ShowSuccess(msg); LoadRiwayat(); }
            else Validator.ShowError(msg);
        }

        private void HapusSelectedReturn()
        {
            if (dgvRiwayat.SelectedRows.Count == 0) { Validator.ShowError("Pilih baris return yang ingin dihapus."); return; }
            int id = Convert.ToInt32(dgvRiwayat.SelectedRows[0].Cells["Id"].Value);
            string no = dgvRiwayat.SelectedRows[0].Cells["No Return"].Value?.ToString() ?? $"#{id}";
            if (MessageBox.Show($"Hapus PERMANEN return penjualan {no}?\nData tidak dapat dipulihkan!",
                "Konfirmasi Hapus Permanen", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            var (ok, msg) = _returnService.DeleteReturnPenjualan(id);
            if (ok) { Validator.ShowSuccess(msg); LoadRiwayat(); }
            else Validator.ShowError(msg);
        }
    }
}
