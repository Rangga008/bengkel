using bengkel.Helpers;
using bengkel.Models;
using bengkel.Services;

namespace bengkel.Forms
{
    public partial class SupplierForm : Form
    {
        private readonly SupplierService _supplierService;
        private string _searchQuery = "";

        private TextBox txtSearch = null!;
        private DataGridView dgvSupplier = null!;

        public SupplierForm()
        {
            _supplierService = new SupplierService();
            InitializeFormComponents();
            LoadData();
        }

        private void InitializeFormComponents()
        {
            this.Text = "Manajemen Supplier";
            this.ClientSize = new Size(900, 570);
            this.BackColor = Color.FromArgb(240, 244, 250);

            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.White };
            pnlHeader.Controls.Add(new Label { Text = "\U0001f69a Manajemen Supplier", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 32, 65), Location = new Point(20, 18), AutoSize = true });
            pnlHeader.Controls.Add(new Panel { BackColor = Color.FromArgb(214, 40, 57), Dock = DockStyle.Bottom, Height = 3 });

            var panelTop = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(240, 244, 250) };

            txtSearch = new TextBox { PlaceholderText = "Cari nama/kode supplier...", Font = new Font("Segoe UI", 10F), Location = new Point(0, 8), Size = new Size(260, 30) };
            panelTop.Controls.Add(txtSearch);
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { _searchQuery = txtSearch.Text; LoadData(); } };

            panelTop.Controls.Add(MakeBtn("Cari", Color.FromArgb(52, 152, 219), new Point(270, 5), (s, e) => { _searchQuery = txtSearch.Text; LoadData(); }));
            panelTop.Controls.Add(MakeBtn("Refresh", Color.FromArgb(149, 165, 166), new Point(370, 5), (s, e) => { _searchQuery = ""; txtSearch.Text = ""; LoadData(); }));
            panelTop.Controls.Add(MakeBtn("📊 Export", Color.FromArgb(39, 174, 96), new Point(470, 5), (s, e) => ExportHelper.ExportGridToCsv(dgvSupplier, "Daftar_Supplier")));
            panelTop.Controls.Add(MakeBtn("+ Tambah", Color.FromArgb(46, 204, 113), new Point(630, 5), (s, e) => OpenDialog(null)));
            panelTop.Controls.Add(MakeBtn("Edit", Color.FromArgb(241, 196, 15), new Point(730, 5), (s, e) => EditSelected()));
            panelTop.Controls.Add(MakeBtn("Hapus", Color.FromArgb(231, 76, 60), new Point(820, 5), (s, e) => HapusSelected()));

            dgvSupplier = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9.5F),
                MultiSelect = false,
                EnableHeadersVisualStyles = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(245, 248, 250) }
            };
            dgvSupplier.RowTemplate.Height = 36;
            dgvSupplier.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 32, 65);
            dgvSupplier.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSupplier.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // Dock order: Fill first, then Top panels, Header last
            this.Controls.Add(dgvSupplier);
            this.Controls.Add(panelTop);
            this.Controls.Add(pnlHeader);
        }

        private Button MakeBtn(string text, Color back, Point loc, EventHandler click)
        {
            var btn = new Button
            {
                Text = text, BackColor = back, FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = loc, Size = new Size(90, 34), Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(214, 40, 57);
            btn.MouseLeave += (s, e) => btn.BackColor = back;
            btn.Click += click;
            return btn;
        }

        private void LoadData()
        {
            try
            {
                var data = _supplierService.GetAll();
                var dt = new System.Data.DataTable();
                dt.Columns.Add("IdSupplier", typeof(int));
                dt.Columns.Add("Kode");
                dt.Columns.Add("Nama Supplier");
                dt.Columns.Add("Kontak PIC");
                dt.Columns.Add("Telepon");
                dt.Columns.Add("Email");
                dt.Columns.Add("Alamat");

                foreach (var s in data)
                    dt.Rows.Add(s.IdSupplier, s.KodeSupplier, s.NamaSupplier, s.ContactPerson, s.Telepon, s.Email, s.Alamat);

                dgvSupplier.DataSource = dt;
                dgvSupplier.Columns["IdSupplier"].Visible = false;
            }
            catch (Exception ex) { Logger.LogError("Error loading supplier", ex); Validator.ShowError("Gagal memuat data: " + ex.Message); }
        }

        private Supplier? GetSelected()
        {
            if (dgvSupplier.SelectedRows.Count == 0) { Validator.ShowError("Pilih supplier terlebih dahulu."); return null; }
            return _supplierService.GetById(Convert.ToInt32(dgvSupplier.SelectedRows[0].Cells["IdSupplier"].Value));
        }

        private void OpenDialog(Supplier? existing)
        {
            using var dlg = new SupplierDialog(existing);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                var (ok, msg) = existing == null ? _supplierService.Tambah(dlg.Result!) : _supplierService.Update(dlg.Result!);
                if (ok) { Validator.ShowSuccess(existing == null ? "Supplier berhasil ditambahkan." : "Supplier berhasil diperbarui."); LoadData(); }
                else Validator.ShowError(msg);
            }
        }

        private void EditSelected() { var s = GetSelected(); if (s != null) OpenDialog(s); }

        private void HapusSelected()
        {
            var s = GetSelected();
            if (s == null) return;
            if (!Validator.ConfirmAction($"Hapus supplier '{s.NamaSupplier}'?")) return;
            var (ok, msg) = _supplierService.Delete(s.IdSupplier);
            if (ok) { Validator.ShowSuccess("Supplier berhasil dihapus."); LoadData(); }
            else Validator.ShowError(msg);
        }
    }
}
