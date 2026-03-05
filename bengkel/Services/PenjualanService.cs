using bengkel.DataAccess;
using bengkel.Helpers;
using bengkel.Models;
using bengkel.Models.Enums;

namespace bengkel.Services
{
    public class PenjualanService
    {
        private readonly PenjualanRepository _repo;
        private readonly SparepartRepository _sparepartRepo;

        public PenjualanService()
        {
            _repo = new PenjualanRepository();
            _sparepartRepo = new SparepartRepository();
        }

        public List<Penjualan> GetAll(DateTime? startDate = null, DateTime? endDate = null)
        {
            return _repo.GetAll(startDate, endDate);
        }

        public Penjualan? GetById(int id)
        {
            return _repo.GetById(id);
        }

        public List<DetailPenjualanSparepart> GetDetailSpareparts(int idPenjualan)
        {
            return _repo.GetDetailSpareparts(idPenjualan);
        }

        public List<DetailPenjualanService> GetDetailServices(int idPenjualan)
        {
            return _repo.GetDetailServices(idPenjualan);
        }

        public string GenerateNoPenjualan()
        {
            return _repo.GenerateNoPenjualan();
        }

        public (bool Success, string Message) Simpan(Penjualan penjualan,
            List<DetailPenjualanSparepart> detailSpareparts,
            List<DetailPenjualanService> detailServices)
        {
            try
            {
                if (detailSpareparts.Count == 0 && detailServices.Count == 0)
                    return (false, "Minimal satu item sparepart atau jasa harus ditambahkan");

                // Validasi stok sparepart
                foreach (var d in detailSpareparts)
                {
                    if (d.Jumlah <= 0)
                        return (false, $"Jumlah {d.NamaSparepart} harus lebih dari 0");

                    var sp = _sparepartRepo.GetById(d.IdSparepart);
                    if (sp == null)
                        return (false, $"Sparepart {d.NamaSparepart} tidak ditemukan");
                    if (sp.Stok < d.Jumlah)
                        return (false, $"Stok {d.NamaSparepart} tidak mencukupi. Tersedia: {sp.Stok}, Dibutuhkan: {d.Jumlah}");
                }

                foreach (var d in detailServices)
                {
                    if (d.Jumlah <= 0)
                        return (false, $"Jumlah jasa {d.NamaService} harus lebih dari 0");
                }

                // Hitung totals
                penjualan.SubtotalSparepart = detailSpareparts.Sum(d => d.Subtotal);
                penjualan.SubtotalJasa = detailServices.Sum(d => d.Subtotal);
                penjualan.TotalBiaya = penjualan.SubtotalSparepart + penjualan.SubtotalJasa - penjualan.Diskon;
                penjualan.TotalProfit = detailSpareparts.Sum(d => d.Profit);

                penjualan.NoPenjualan = _repo.GenerateNoPenjualan();
                penjualan.CreatedBy = SessionManager.CurrentUser!.IdUser;
                penjualan.StatusPenjualan = TransactionStatus.Completed;

                bool result = _repo.CreatePenjualan(penjualan, detailSpareparts, detailServices);

                if (result)
                {
                    AuditHelper.Log("Penjualan", penjualan.IdPenjualan, AuditAction.INSERT,
                        null, $"Penjualan {penjualan.NoPenjualan} Total: {penjualan.TotalBiaya:N0}");

                    // Notifikasi stok menipis
                    var lowStock = detailSpareparts
                        .Select(d => _sparepartRepo.GetById(d.IdSparepart))
                        .Where(s => s != null && s.IsLowStock)
                        .ToList();

                    if (lowStock.Count > 0)
                    {
                        var names = string.Join(", ", lowStock.Select(s => s!.NamaSparepart));
                        Validator.ShowWarning($"Peringatan: Stok menipis untuk:\n{names}", "Stok Menipis");
                    }
                }

                return (result, result ? $"Penjualan {penjualan.NoPenjualan} berhasil disimpan" : "Gagal menyimpan penjualan");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error simpan penjualan", ex);
                return (false, $"Error: {ex.Message}");
            }
        }

        /// <summary>Returns top-N selling spareparts over the last <paramref name="days"/> days.</summary>
        public List<(string NamaSparepart, int TotalQty, decimal TotalRevenue)> GetTopSellingSpareparts(int topN = 5, int days = 30)
            => _repo.GetTopSellingSpareparts(topN, days);

        /// <summary>Returns top-N selling services over the last <paramref name="days"/> days.</summary>
        public List<(string NamaJasa, int TotalQty, decimal TotalRevenue)> GetTopSellingServices(int topN = 5, int days = 30)
            => _repo.GetTopSellingServices(topN, days);

        public (decimal SubtotalSP, decimal SubtotalJasa, decimal Total, decimal Profit) HitungTotal(
            List<DetailPenjualanSparepart> spareparts, List<DetailPenjualanService> services, decimal diskon = 0)
        {
            decimal subSP = spareparts.Sum(d => d.Subtotal);
            decimal subJasa = services.Sum(d => d.Subtotal);
            decimal profit = spareparts.Sum(d => d.Profit);
            decimal total = subSP + subJasa - diskon;
            return (subSP, subJasa, total, profit);
        }

        // ── Soft Cancel (Karyawan – status+stock, record kept) ──────────────────
        public (bool Success, string Message) Cancel(int id)
        {
            var (ok, msg) = _repo.CancelPenjualan(id);
            if (ok)
                AuditHelper.Log("Penjualan", id, AuditAction.UPDATE, null,
                    $"Penjualan #{id} dibatalkan (soft) oleh {SessionManager.CurrentUser!.NamaLengkap}");
            return (ok, msg);
        }

        // ── Admin-only hard delete (stock restore + cascade) ───────────────
        public (bool Success, string Message) Delete(int id)
        {
            if (!SessionManager.IsAdmin)
                return (false, "Hanya Admin yang dapat menghapus data penjualan.");
            int userId = SessionManager.CurrentUser!.IdUser;
            var (ok, msg) = _repo.DeletePenjualan(id);
            if (ok)
                AuditHelper.Log("Penjualan", id, AuditAction.DELETE, null,
                    $"Penjualan #{id} dihapus permanen oleh {SessionManager.CurrentUser.NamaLengkap}");
            return (ok, msg);
        }
    }
}
