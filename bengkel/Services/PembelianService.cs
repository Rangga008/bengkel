using bengkel.DataAccess;
using bengkel.Helpers;
using bengkel.Models;
using bengkel.Models.Enums;

namespace bengkel.Services
{
    public class PembelianService
    {
        private readonly PembelianRepository _repo;
        private readonly SparepartRepository _sparepartRepo;

        public PembelianService()
        {
            _repo = new PembelianRepository();
            _sparepartRepo = new SparepartRepository();
        }

        public List<Pembelian> GetAll(DateTime? startDate = null, DateTime? endDate = null)
        {
            return _repo.GetAll(startDate, endDate);
        }

        public Pembelian? GetById(int id)
        {
            return _repo.GetById(id);
        }

        public List<DetailPembelian> GetDetails(int idPembelian)
        {
            return _repo.GetDetails(idPembelian);
        }

        public string GenerateNoPembelian()
        {
            return _repo.GenerateNoPembelian();
        }

        // ── Soft Cancel (Karyawan – status+stock, record kept) ─────────────
        public (bool Success, string Message) Cancel(int id)
        {
            var (ok, msg) = _repo.CancelPembelian(id);
            if (ok)
                AuditHelper.Log("Pembelian", id, AuditAction.UPDATE, null,
                    $"Pembelian #{id} dibatalkan (soft) oleh {SessionManager.CurrentUser!.NamaLengkap}");
            return (ok, msg);
        }

        // ── Admin-only hard delete (stock reversal + cascade) ─────────────
        public (bool Success, string Message) Delete(int id)
        {
            if (!SessionManager.IsAdmin)
                return (false, "Hanya Admin yang dapat menghapus data pembelian.");
            int userId = SessionManager.CurrentUser!.IdUser;
            var (ok, msg) = _repo.DeletePembelian(id);
            if (ok)
                AuditHelper.Log("Pembelian", id, AuditAction.DELETE, null,
                    $"Pembelian #{id} dihapus permanen oleh {SessionManager.CurrentUser.NamaLengkap}");
            return (ok, msg);
        }

        public (bool Success, string Message) Simpan(Pembelian pembelian, List<DetailPembelian> details)
        {
            try
            {
                // Validasi header
                if (pembelian.IdSupplier <= 0)
                    return (false, "Supplier harus dipilih");
                if (details.Count == 0)
                    return (false, "Minimal satu item harus ditambahkan");

                // Validasi detail
                foreach (var d in details)
                {
                    if (d.Jumlah <= 0)
                        return (false, $"Jumlah untuk {d.NamaSparepart} harus lebih dari 0");
                    if (d.HargaBeli <= 0)
                        return (false, $"Harga beli untuk {d.NamaSparepart} harus lebih dari 0");
                }

                // Hitung totals
                pembelian.Subtotal = details.Sum(d => d.Subtotal);
                pembelian.TotalBiaya = pembelian.Subtotal - pembelian.Diskon + pembelian.PPN;
                pembelian.NoPembelian = _repo.GenerateNoPembelian();
                pembelian.CreatedBy = SessionManager.CurrentUser!.IdUser;
                pembelian.StatusPembelian = TransactionStatus.Completed;

                bool result = _repo.CreatePembelian(pembelian, details);

                if (result)
                {
                    AuditHelper.Log("Pembelian", pembelian.IdPembelian, AuditAction.INSERT,
                        null, $"Pembelian {pembelian.NoPembelian} Total: {pembelian.TotalBiaya:N0}");

                    // Notifikasi stok menipis
                    var lowStock = details
                        .Select(d => _sparepartRepo.GetById(d.IdSparepart))
                        .Where(s => s != null && s.IsLowStock)
                        .ToList();

                    if (lowStock.Count > 0)
                    {
                        var names = string.Join(", ", lowStock.Select(s => s!.NamaSparepart));
                        Logger.LogWarning($"Stok menipis setelah pembelian: {names}");
                    }
                }

                return (result, result ? $"Pembelian {pembelian.NoPembelian} berhasil disimpan" : "Gagal menyimpan pembelian");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error simpan pembelian", ex);
                return (false, $"Error: {ex.Message}");
            }
        }

        public decimal HitungTotal(List<DetailPembelian> details, decimal diskon = 0, decimal ppn = 0)
        {
            decimal subtotal = details.Sum(d => d.Subtotal);
            return subtotal - diskon + ppn;
        }
    }
}
