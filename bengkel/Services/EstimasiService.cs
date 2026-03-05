using bengkel.DataAccess;
using bengkel.Helpers;
using bengkel.Models;
using bengkel.Models.Enums;

namespace bengkel.Services
{
    public class EstimasiConvertResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public Penjualan? Penjualan { get; set; }
        public List<DetailPenjualanSparepart> Spareparts { get; set; } = new();
        public List<DetailPenjualanService> Services { get; set; } = new();
    }

    public class EstimasiService
    {
        private readonly EstimasiRepository _repo;
        private readonly SparepartRepository _sparepartRepo;

        public EstimasiService()
        {
            _repo = new EstimasiRepository();
            _sparepartRepo = new SparepartRepository();
        }

        public List<Estimasi> GetAll(DateTime? startDate = null, DateTime? endDate = null)
        {
            return _repo.GetAll(startDate, endDate);
        }

        public Estimasi? GetById(int id)
        {
            return _repo.GetById(id);
        }

        public (List<DetailEstimasiSparepart> Spareparts, List<DetailEstimasiService> Services) GetDetails(int idEstimasi)
        {
            return _repo.GetDetails(idEstimasi);
        }

        public string GenerateNoEstimasi()
        {
            return _repo.GenerateNoEstimasi();
        }

        // ── Admin-only hard delete ───────────────────────────────
        public (bool Success, string Message) Delete(int id)
        {
            if (!SessionManager.IsAdmin)
                return (false, "Hanya Admin yang dapat menghapus data estimasi.");
            var (ok, msg) = _repo.DeleteEstimasi(id);
            if (ok)
                AuditHelper.Log("Estimasi", id, AuditAction.DELETE, null,
                    $"Estimasi #{id} dihapus permanen oleh {SessionManager.CurrentUser!.NamaLengkap}");
            return (ok, msg);
        }

        public (bool Success, string Message) Simpan(Estimasi estimasi,
            List<DetailEstimasiSparepart> detailSpareparts,
            List<DetailEstimasiService> detailServices)
        {
            try
            {
                if (detailSpareparts.Count == 0 && detailServices.Count == 0)
                    return (false, "Minimal satu item harus ditambahkan");

                // Hitung totals
                estimasi.SubtotalSparepart = detailSpareparts.Sum(d => d.Subtotal);
                estimasi.SubtotalJasa = detailServices.Sum(d => d.Subtotal);
                estimasi.EstimasiTotal = estimasi.SubtotalSparepart + estimasi.SubtotalJasa;
                estimasi.NoEstimasi = _repo.GenerateNoEstimasi();
                estimasi.CreatedBy = SessionManager.CurrentUser!.IdUser;
                estimasi.StatusEstimasi = EstimationStatus.Draft;

                bool result = _repo.CreateEstimasi(estimasi, detailSpareparts, detailServices);
                return (result, result ? $"Estimasi {estimasi.NoEstimasi} berhasil disimpan" : "Gagal menyimpan estimasi");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error simpan estimasi", ex);
                return (false, $"Error: {ex.Message}");
            }
        }

        public (bool Success, string Message) UpdateStatus(int id, EstimationStatus status)
        {
            try
            {
                bool result = _repo.UpdateStatus(id, status, SessionManager.CurrentUser?.IdUser);
                return (result, result ? "Status estimasi berhasil diupdate" : "Gagal mengupdate status");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error update status estimasi", ex);
                return (false, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Konversi estimasi approved menjadi transaksi penjualan
        /// </summary>
        public (bool Success, string Message, Penjualan? Penjualan,
            List<DetailPenjualanSparepart>? Spareparts,
            List<DetailPenjualanService>? Services)
            ConvertToPenjualan(int idEstimasi)
        {
            try
            {
                var estimasi = _repo.GetById(idEstimasi);
                if (estimasi == null)
                    return (false, "Estimasi tidak ditemukan", null, null, null);
                if (!estimasi.CanConvert)
                    return (false, $"Estimasi tidak bisa dikonversi. Status: {estimasi.StatusText}", null, null, null);

                // Validasi stok sebelum convert
                var details = _repo.GetDetails(idEstimasi);
                foreach (var d in details.Spareparts)
                {
                    var sp = _sparepartRepo.GetById(d.IdSparepart);
                    if (sp == null)
                        return (false, $"Sparepart {d.NamaSparepart} tidak ditemukan", null, null, null);
                    if (sp.Stok < d.Jumlah)
                        return (false,
                            $"Stok {d.NamaSparepart} tidak mencukupi. Tersedia: {sp.Stok}, Dibutuhkan: {d.Jumlah}",
                            null, null, null);
                }

                // Build Penjualan header
                var penjualan = new Penjualan
                {
                    NamaCustomer = estimasi.NamaCustomer,
                    TeleponCustomer = estimasi.TeleponCustomer,
                    NomorPlat = estimasi.NomorPlat,
                    Keterangan = $"Konversi dari estimasi {estimasi.NoEstimasi}"
                };

                // Build detail sparepart
                var spareParts = details.Spareparts.Select(d =>
                {
                    var sp = _sparepartRepo.GetById(d.IdSparepart)!;
                    return new DetailPenjualanSparepart
                    {
                        IdSparepart = d.IdSparepart,
                        NamaSparepart = d.NamaSparepart,
                        Jumlah = d.Jumlah,
                        HargaBeli = sp.HargaBeli,
                        HargaJual = d.HargaJual,
                        Subtotal = d.Subtotal,
                        Profit = (d.HargaJual - sp.HargaBeli) * d.Jumlah
                    };
                }).ToList();

                // Build detail services
                var services = details.Services.Select(d => new DetailPenjualanService
                {
                    IdService = d.IdService,
                    NamaService = d.NamaService,
                    Jumlah = d.Jumlah,
                    BiayaJasa = d.BiayaJasa,
                    Subtotal = d.Subtotal
                }).ToList();

                return (true, "Data estimasi siap dikonversi", penjualan, spareParts, services);
            }
            catch (Exception ex)
            {
                Logger.LogError("Error convert estimasi to penjualan", ex);
                return (false, $"Error: {ex.Message}", null, null, null);
            }
        }

        public void MarkConverted(int idEstimasi, int idPenjualan)
        {
            _repo.MarkConverted(idEstimasi, idPenjualan, SessionManager.CurrentUser?.IdUser);
        }
    }
}
