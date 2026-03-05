using bengkel.Helpers;
using bengkel.Models;
using bengkel.Services;

namespace bengkel.Forms
{
    public partial class MainForm : Form
    {
        private readonly AuthService _authService;
        private Button? _activeButton;
        private System.Windows.Forms.Timer? _clockTimer;

        public MainForm()
        {
            InitializeComponent();
            _authService = new AuthService();
            LoadUserInfo();
            ConfigureRoleAccess();
            StartClock();
            LoadDashboard();
        }

        private void LoadUserInfo()
        {
            if (SessionManager.CurrentUser != null)
            {
                var user = SessionManager.CurrentUser;
                lblUserInfo.Text = $"👤 {user.NamaLengkap}  │  {user.Role}";
                lblUserInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                lblUserInfo.ForeColor = Color.FromArgb(15, 32, 65);
            }
        }

        private void StartClock()
        {
            UpdateDateTime();
            _clockTimer = new System.Windows.Forms.Timer { Interval = 30_000 };
            _clockTimer.Tick += (s, e) => UpdateDateTime();
            _clockTimer.Start();
        }

        private void UpdateDateTime()
        {
            var now = DateTime.Now;
            string[] hariList = { "Minggu", "Senin", "Selasa", "Rabu", "Kamis", "Jumat", "Sabtu" };
            string[] bulanList = { "", "Januari", "Februari", "Maret", "April", "Mei", "Juni",
                                   "Juli", "Agustus", "September", "Oktober", "November", "Desember" };
            lblDateTime.Text = $"🗓  {hariList[(int)now.DayOfWeek]}, {now.Day} {bulanList[now.Month]} {now.Year}  │  {now:HH:mm}";
        }

        private void ConfigureRoleAccess()
        {
            // Admin group: only Admin and Owner can manage users / see audit log
            bool canManageUsers = SessionManager.IsAdmin || SessionManager.IsOwner;
            btnUsers.Visible      = canManageUsers;
            btnAuditLog.Visible   = canManageUsers;
            btnSettings.Visible   = canManageUsers;
            lblGroupAdmin.Visible = canManageUsers;

            // Owner: read-only business overview — hides all transactional modules
            // Owner sees: Dashboard, Laporan, Manajemen User, Audit Log, Pengaturan
            bool ownerOnly = SessionManager.IsOwner;
            btnSparepart.Visible       = !ownerOnly;
            btnService.Visible         = !ownerOnly;
            btnSupplier.Visible        = !ownerOnly;
            lblGroupMaster.Visible     = !ownerOnly;
            btnPembelian.Visible       = !ownerOnly;
            btnPenjualan.Visible       = !ownerOnly;
            lblGroupTransaksi.Visible  = !ownerOnly;
            btnReturnPembelian.Visible  = !ownerOnly;
            btnReturnPenjualan.Visible  = !ownerOnly;
            lblGroupReturn.Visible      = !ownerOnly;
            btnEstimasi.Visible         = !ownerOnly;
            lblGroupEstimasi.Visible    = !ownerOnly;
        }

        private void LoadDashboard()
        {
            SetActiveButton(btnDashboard);
            LoadChildForm(new DashboardForm());
        }

        private void LoadChildForm(Form childForm)
        {
            // Dispose old child forms
            foreach (Control ctrl in panelContent.Controls)
            {
                if (ctrl is Form f) f.Close();
            }
            panelContent.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelContent.Controls.Add(childForm);
            childForm.Show();
        }

        private void SetActiveButton(Button button)
        {
            if (_activeButton != null)
            {
                _activeButton.BackColor = Color.Transparent;
                _activeButton.Font = new Font("Segoe UI", 10F);
            }
            _activeButton = button;
            _activeButton.BackColor = Color.FromArgb(214, 40, 57);  // brand crimson
            _activeButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        // ==================== EVENT HANDLERS ====================

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnDashboard);
            LoadChildForm(new DashboardForm());
        }

        private void btnSparepart_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnSparepart);
            LoadChildForm(new SparepartForm());
        }

        private void btnService_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnService);
            LoadChildForm(new ServiceForm());
        }

        private void btnSupplier_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnSupplier);
            LoadChildForm(new SupplierForm());
        }

        private void btnPembelian_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnPembelian);
            LoadChildForm(new PembelianForm());
        }

        private void btnPenjualan_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnPenjualan);
            LoadChildForm(new PenjualanForm());
        }

        private void btnReturnPembelian_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnReturnPembelian);
            LoadChildForm(new ReturnPembelianForm());
        }

        private void btnReturnPenjualan_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnReturnPenjualan);
            LoadChildForm(new ReturnPenjualanForm());
        }

        private void btnEstimasi_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnEstimasi);
            LoadChildForm(new EstimasiForm());
        }

        private void btnLaporan_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnLaporan);
            LoadChildForm(new LaporanForm());
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin && !SessionManager.IsOwner)
            {
                Validator.ShowError("Anda tidak memiliki akses ke halaman ini.", "Akses Ditolak");
                return;
            }
            SetActiveButton(btnUsers);
            LoadChildForm(new UserManagementForm());
        }

        private void btnAuditLog_Click(object sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin && !SessionManager.IsOwner)
            {
                Validator.ShowError("Anda tidak memiliki akses ke halaman ini.", "Akses Ditolak");
                return;
            }
            SetActiveButton(btnAuditLog);
            LoadChildForm(new AuditLogForm());
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin && !SessionManager.IsOwner)
            {
                Validator.ShowError("Anda tidak memiliki akses ke halaman ini.", "Akses Ditolak");
                return;
            }
            SetActiveButton(btnSettings);
            LoadChildForm(new SettingsForm());
        }

        private void btnGantiPassword_Click(object sender, EventArgs e)
        {
            var user = SessionManager.CurrentUser;
            if (user == null) return;
            using var dlg = new ChangePasswordDialog();
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            var (ok, msg) = _authService.ChangePassword(user.IdUser, dlg.OldPassword, dlg.NewPassword);
            if (ok) Validator.ShowSuccess(msg, "Sukses");
            else    Validator.ShowError(msg);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (Validator.ConfirmAction("Apakah Anda yakin ingin logout?", "Konfirmasi Logout"))
            {
                _authService.Logout();
                this.Hide();
                var loginForm = new LoginForm();
                loginForm.ShowDialog();
                this.Close();
            }
        }
    }
}

