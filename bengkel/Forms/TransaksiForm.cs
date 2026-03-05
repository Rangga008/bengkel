using bengkel.Helpers;
using bengkel.Models;
using bengkel.Services;
using System.ComponentModel;

namespace bengkel.Forms
{
    public class TransaksiForm : Form
    {
        private readonly BarangService    _barangService;
        private readonly TransaksiService _transaksiService;
        private BindingList<DetailTransaksi> _cart;

        private static readonly Color CNavy    = Color.FromArgb(15,  32,  65);
        private static readonly Color CCrimson = Color.FromArgb(214, 40,  57);
        private static readonly Color CBg      = Color.FromArgb(240, 244, 250);

        public TransaksiForm()
        {
            _barangService    = new BarangService();
            _transaksiService = new TransaksiService();
            _cart             = new BindingList<DetailTransaksi>();
            Build();
            LoadBarang();
            ConfigureCart();
        }

        private void Build()
        {
            Text          = "Transaksi Penjualan";
            ClientSize    = new Size(1060, 640);
            MinimumSize   = new Size(820, 500);
            BackColor     = CBg;
            Font          = new Font("Segoe UI", 10F);
            AutoScaleMode = AutoScaleMode.Font;

            // Header
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = CNavy };
            pnlHeader.Controls.Add(new Label
            {
                Text = "\U0001f6d2  Transaksi Penjualan", ForeColor = Color.White,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0)
            });
            pnlHeader.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 3, BackColor = CCrimson });

            // Input bar (add to cart)
            var pnlInput = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White };
            pnlInput.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(215, 220, 230) });

            cmbBarang = new ComboBox
            {
                Location = new Point(12, 14), Size = new Size(360, 30),
                DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F)
            };
            pnlInput.Controls.Add(cmbBarang);

            pnlInput.Controls.Add(new Label { Text = "Qty:", Location = new Point(382, 18), AutoSize = true, Font = new Font("Segoe UI", 10F) });
            txtJumlah = new TextBox { Location = new Point(416, 14), Size = new Size(80, 30), Font = new Font("Segoe UI", 10F) };
            pnlInput.Controls.Add(txtJumlah);

            btnTambahKeranjang = new Button
            {
                Text = "+ Tambah", Location = new Point(508, 13), Size = new Size(120, 32),
                BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand
            };
            btnTambahKeranjang.FlatAppearance.BorderSize = 0;
            btnTambahKeranjang.MouseEnter += (_, _) => btnTambahKeranjang.BackColor = Color.FromArgb(30, 132, 73);
            btnTambahKeranjang.MouseLeave += (_, _) => btnTambahKeranjang.BackColor = Color.FromArgb(39, 174, 96);
            btnTambahKeranjang.Click += btnTambahKeranjang_Click;
            pnlInput.Controls.Add(btnTambahKeranjang);

            // Bottom bar (total + actions)
            var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.White };
            pnlBottom.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Color.FromArgb(215, 220, 230) });

            lblTotal = new Label
            {
                Text = "Total: Rp 0", Location = new Point(12, 16),
                AutoSize = true, Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = CNavy
            };
            pnlBottom.Controls.Add(lblTotal);

            btnHapusItem = new Button
            {
                Text = "\u2715 Hapus Item", Location = new Point(860, 13), Size = new Size(130, 36),
                BackColor = CCrimson, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand
            };
            btnHapusItem.FlatAppearance.BorderSize = 0;
            btnHapusItem.MouseEnter += (_, _) => btnHapusItem.BackColor = Color.FromArgb(160, 20, 30);
            btnHapusItem.MouseLeave += (_, _) => btnHapusItem.BackColor = CCrimson;
            btnHapusItem.Click += btnHapusItem_Click;
            pnlBottom.Controls.Add(btnHapusItem);

            btnSimpan = new Button
            {
                Text = "\u2714 SIMPAN", Location = new Point(714, 13), Size = new Size(138, 36),
                BackColor = CNavy, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Cursor = Cursors.Hand
            };
            btnSimpan.FlatAppearance.BorderSize = 0;
            btnSimpan.MouseEnter += (_, _) => btnSimpan.BackColor = Color.FromArgb(25, 50, 100);
            btnSimpan.MouseLeave += (_, _) => btnSimpan.BackColor = CNavy;
            btnSimpan.Click += btnSimpan_Click;
            pnlBottom.Controls.Add(btnSimpan);

            // Cart grid
            dgvCart = new DataGridView
            {
                Dock                        = DockStyle.Fill,
                AllowUserToAddRows          = false,
                AllowUserToDeleteRows       = false,
                AutoSizeColumnsMode         = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor             = Color.White,
                BorderStyle                 = BorderStyle.None,
                ReadOnly                    = true,
                RowHeadersVisible           = false,
                SelectionMode               = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles   = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(245, 248, 250) }
            };
            dgvCart.RowTemplate.Height = 36;
            dgvCart.ColumnHeadersDefaultCellStyle.BackColor = CNavy;
            dgvCart.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCart.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);

            _cart.ListChanged += Cart_ListChanged;

            Controls.Add(dgvCart);
            Controls.Add(pnlBottom);
            Controls.Add(pnlInput);
            Controls.Add(pnlHeader);
        }

        private void LoadBarang()
        {
            try
            {
                var barangs = _barangService.GetAllBarang().Where(b => b.Stok > 0).ToList();
                cmbBarang.DataSource = barangs;
                cmbBarang.DisplayMember = "NamaBarang";
                cmbBarang.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                Logger.LogError("Error loading barang", ex);
            }
        }

        private void ConfigureCart()
        {
            dgvCart.DataSource = _cart;
            dgvCart.Columns["TransaksiId"]!.Visible = false;
            dgvCart.Columns["Id"]!.Visible = false;
            dgvCart.Columns["BarangId"]!.Visible = false;
            dgvCart.Columns["HargaBeli"]!.Visible = false;
            dgvCart.Columns["Profit"]!.Visible = false;
        }

        private void btnTambahKeranjang_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbBarang.SelectedItem == null)
                {
                    Validator.ShowError("Pilih barang terlebih dahulu");
                    return;
                }

                if (!Validator.IsValidInteger(txtJumlah.Text, out int jumlah) || jumlah <= 0)
                {
                    Validator.ShowError("Jumlah tidak valid");
                    txtJumlah.Focus();
                    return;
                }

                var barang = (Barang)cmbBarang.SelectedItem;
                
                if (jumlah > barang.Stok)
                {
                    Validator.ShowError($"Stok tidak mencukupi. Tersedia: {barang.Stok}");
                    return;
                }

                var existing = _cart.FirstOrDefault(c => c.BarangId == barang.Id);
                if (existing != null)
                {
                    if (existing.Jumlah + jumlah > barang.Stok)
                    {
                        Validator.ShowError($"Total jumlah melebihi stok. Tersedia: {barang.Stok}");
                        return;
                    }
                    existing.Jumlah += jumlah;
                    existing.Subtotal = existing.Jumlah * existing.HargaJual;
                    existing.Profit = (existing.HargaJual - existing.HargaBeli) * existing.Jumlah;
                    _cart.ResetItem(_cart.IndexOf(existing));
                }
                else
                {
                    var detail = new DetailTransaksi
                    {
                        BarangId = barang.Id,
                        NamaBarang = barang.NamaBarang,
                        Jumlah = jumlah,
                        HargaBeli = barang.HargaBeli,
                        HargaJual = barang.HargaJual,
                        Subtotal = jumlah * barang.HargaJual,
                        Profit = (barang.HargaJual - barang.HargaBeli) * jumlah
                    };
                    _cart.Add(detail);
                }

                txtJumlah.Clear();
                txtJumlah.Focus();
            }
            catch (Exception ex)
            {
                Logger.LogError("Error adding to cart", ex);
                Validator.ShowError("Gagal menambahkan ke keranjang");
            }
        }

        private void Cart_ListChanged(object? sender, ListChangedEventArgs e)
        {
            decimal total = _cart.Sum(c => c.Subtotal);
            lblTotal.Text = $"Total: Rp {total:N0}";
        }

        private void btnSimpan_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_cart.Count == 0)
                {
                    Validator.ShowError("Keranjang masih kosong");
                    return;
                }

                if (!Validator.ConfirmAction("Simpan transaksi ini?"))
                    return;

                if (_transaksiService.CreateTransaksi(_cart.ToList()))
                {
                    Validator.ShowSuccess("Transaksi berhasil disimpan");
                    _cart.Clear();
                    LoadBarang();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error saving transaction", ex);
                Validator.ShowError(ex.Message);
            }
        }

        private void btnHapusItem_Click(object? sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count > 0)
            {
                var item = (DetailTransaksi)dgvCart.SelectedRows[0].DataBoundItem;
                _cart.Remove(item);
            }
        }

        private ComboBox    cmbBarang          = null!;
        private TextBox     txtJumlah          = null!;
        private Button      btnTambahKeranjang = null!, btnSimpan = null!, btnHapusItem = null!;
        private DataGridView dgvCart           = null!;
        private Label       lblTotal           = null!;
    }
}
