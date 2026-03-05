using bengkel.Helpers;
using bengkel.Models;
using bengkel.Services;

namespace bengkel.Forms
{
    public partial class ServiceForm : Form
    {
        private readonly JasaService _jasaService;
        private string _searchQuery = "";

        private TextBox txtSearch = null!;
        private DataGridView dgvService = null!;

        public ServiceForm()
        {
            _jasaService = new JasaService();
            InitializeFormComponents();
            LoadData();
        }

        private void InitializeFormComponents()
        {
            this.Text = "Manajemen Jasa/Service";
            this.ClientSize = new Size(900, 570);
            this.BackColor = Color.FromArgb(240, 244, 250);

            var pnlHeader = new Panel { Location = Point.Empty, Size = new Size(900, 72), BackColor = Color.White };
            pnlHeader.Controls.Add(new Label { Text = "\U0001f6e0 Manajemen Jasa / Service", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 32, 65), Location = new Point(20, 18), AutoSize = true });
            pnlHeader.Controls.Add(new Panel { BackColor = Color.FromArgb(214, 40, 57), Dock = DockStyle.Bottom, Height = 3 });

            var panelTop = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(240, 244, 250) };

            txtSearch = new TextBox { PlaceholderText = "Cari nama/kode jasa...", Font = new Font("Segoe UI", 10F), Location = new Point(0, 8), Size = new Size(260, 30) };
            panelTop.Controls.Add(txtSearch);
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { _searchQuery = txtSearch.Text; LoadData(); } };

            panelTop.Controls.Add(MakeBtn("Cari", Color.FromArgb(52, 152, 219), new Point(270, 5), (s, e) => { _searchQuery = txtSearch.Text; LoadData(); }));
            panelTop.Controls.Add(MakeBtn("Refresh", Color.FromArgb(149, 165, 166), new Point(370, 5), (s, e) => { _searchQuery = ""; txtSearch.Text = ""; LoadData(); }));
            panelTop.Controls.Add(MakeBtn("📊 Export", Color.FromArgb(39, 174, 96), new Point(470, 5), (s, e) => ExportHelper.ExportGridToCsv(dgvService, "Daftar_Jasa")));
            panelTop.Controls.Add(MakeBtn("+ Tambah", Color.FromArgb(46, 204, 113), new Point(630, 5), btnTambah_Click));
            panelTop.Controls.Add(MakeBtn("Edit", Color.FromArgb(241, 196, 15), new Point(730, 5), btnEdit_Click));
            panelTop.Controls.Add(MakeBtn("Hapus", Color.FromArgb(231, 76, 60), new Point(820, 5), btnHapus_Click));

            dgvService = new DataGridView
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
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(15, 32, 65),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Padding = new Padding(5, 0, 0, 0)
                },
                EnableHeadersVisualStyles = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(245, 248, 250) }
            };
            dgvService.RowTemplate.Height = 36;

            // Dock order: Fill first, then Top panels, Header last
            this.Controls.Add(dgvService);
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
                var data = string.IsNullOrWhiteSpace(_searchQuery) ? _jasaService.GetAll() : _jasaService.Search(_searchQuery);
                var dt = new System.Data.DataTable();
                dt.Columns.Add("IdService", typeof(int));
                dt.Columns.Add("Kode");
                dt.Columns.Add("Nama Jasa/Service");
                dt.Columns.Add("Biaya Jasa", typeof(decimal));
                dt.Columns.Add("Est. Waktu (menit)", typeof(int));

                foreach (var s in data)
                    dt.Rows.Add(s.IdService, s.KodeService, s.NamaService, s.BiayaJasa, s.EstimasiWaktu);

                dgvService.DataSource = dt;
                dgvService.Columns["IdService"].Visible = false;
                if (dgvService.Columns.Contains("Biaya Jasa"))
                    dgvService.Columns["Biaya Jasa"].DefaultCellStyle.Format = "N0";
            }
            catch (Exception ex) { Logger.LogError("Error loading jasa", ex); Validator.ShowError("Gagal memuat data: " + ex.Message); }
        }

        private Models.Service? GetSelected()
        {
            if (dgvService.SelectedRows.Count == 0) { Validator.ShowError("Pilih jasa terlebih dahulu.", "Tidak Ada Pilihan"); return null; }
            return _jasaService.GetById(Convert.ToInt32(dgvService.SelectedRows[0].Cells["IdService"].Value));
        }

        private void btnTambah_Click(object? sender, EventArgs e)
        {
            using var dlg = new ServiceDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                var (ok1, msg1) = _jasaService.Tambah(dlg.Result!);
                if (ok1) { Validator.ShowSuccess("Jasa berhasil ditambahkan."); LoadData(); }
                else Validator.ShowError(msg1);
            }
        }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            var item = GetSelected();
            if (item == null) return;
            using var dlg = new ServiceDialog(item);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                var (ok2, msg2) = _jasaService.Update(dlg.Result!);
                if (ok2) { Validator.ShowSuccess("Jasa berhasil diperbarui."); LoadData(); }
                else Validator.ShowError(msg2);
            }
        }

        private void btnHapus_Click(object? sender, EventArgs e)
        {
            var item = GetSelected();
            if (item == null) return;
            if (!Validator.ConfirmAction($"Hapus jasa '{item.NamaService}'?")) return;
            var (ok3, msg3) = _jasaService.Delete(item.IdService);
            if (ok3) { Validator.ShowSuccess("Jasa berhasil dihapus."); LoadData(); }
            else Validator.ShowError(msg3);
        }
    }
}
