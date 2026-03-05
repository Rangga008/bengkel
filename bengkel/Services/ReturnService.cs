using bengkel.DataAccess;
using bengkel.Helpers;
using bengkel.Models;
using bengkel.Models.Enums;

namespace bengkel.Services
{
    public class ReturnService
    {
        private readonly ReturnPembelianRepository _returnPembelianRepo;
        private readonly ReturnPenjualanRepository _returnPenjualanRepo;
        private readonly PembelianRepository _pembelianRepo;
        private readonly PenjualanRepository _penjualanRepo;

        public (bool Success, string Message) UpdateReturnPembelianStatus(int id, ReturnStatus status)
        {
            bool ok = _returnPembelianRepo.UpdateStatus(id, status);
            return (ok, ok ? $"Status return berhasil diubah menjadi {status}" : "Gagal mengubah status return");
        }

        public (bool Success, string Message) UpdateReturnPenjualanStatus(int id, ReturnStatus status)
        {
            bool ok = _returnPenjualanRepo.UpdateStatus(id, status);
            return (ok, ok ? $"Status return berhasil diubah menjadi {status}" : "Gagal mengubah status return");
        }

        // ── Admin-only hard delete ───────────────────────────────────────
        public (bool Success, string Message) DeleteReturnPembelian(int id)
        {
            if (!SessionManager.IsAdmin)
                return (false, "Hanya Admin yang dapat menghapus data return pembelian.");
            bool ok = _returnPembelianRepo.Delete(id);
            if (ok)
                AuditHelper.Log("ReturnPembelian", id, AuditAction.DELETE, null,
                    $"Return pembelian #{id} dihapus permanen oleh {SessionManager.CurrentUser!.NamaLengkap}");
            return (ok, ok ? "Return pembelian berhasil dihapus permanen." : "Gagal menghapus return pembelian.");
        }

        public (bool Success, string Message) DeleteReturnPenjualan(int id)
        {
            if (!SessionManager.IsAdmin)
                return (false, "Hanya Admin yang dapat menghapus data return penjualan.");
            bool ok = _returnPenjualanRepo.Delete(id);
            if (ok)
                AuditHelper.Log("ReturnPenjualan", id, AuditAction.DELETE, null,
                    $"Return penjualan #{id} dihapus permanen oleh {SessionManager.CurrentUser!.NamaLengkap}");
            return (ok, ok ? "Return penjualan berhasil dihapus permanen." : "Gagal menghapus return penjualan.");
        }

        public ReturnService()
        {
            _returnPembelianRepo = new ReturnPembelianRepository();
            _returnPenjualanRepo = new ReturnPenjualanRepository();
            _pembelianRepo = new PembelianRepository();
            _penjualanRepo = new PenjualanRepository();
        }

        // ==================== RETURN PEMBELIAN ====================

        public List<ReturnPembelian> GetAllReturnPembelian(DateTime? start = null, DateTime? end = null)
        {
            return _returnPembelianRepo.GetAll(start, end);
        }

        public string GenerateNoReturnPembelian() => _returnPembelianRepo.GenerateNoReturn();

        public string GenerateNoReturnPenjualan() => _returnPenjualanRepo.GenerateNoReturn();

        public List<Pembelian> GetPembelianList()
        {
            // Only show Completed purchases in return form (not Cancelled)
            return _pembelianRepo.GetAll().Where(p => p.StatusPembelian == TransactionStatus.Completed).ToList();
        }

        public List<DetailPembelian> GetDetailPembelian(int idPembelian)
        {
            return _pembelianRepo.GetDetails(idPembelian);
        }

        public (bool Success, string Message) SimpanReturnPembelian(
            ReturnPembelian returnPembelian, List<DetailReturnPembelian> details)
        {
            try
            {
                if (details.Count == 0)
                    return (false, "Minimal satu item harus dipilih untuk return");

                foreach (var d in details)
                {
                    if (d.JumlahReturn <= 0)
                        return (false, $"Jumlah return untuk {d.NamaSparepart} harus lebih dari 0");
                }

                returnPembelian.TotalReturn = details.Sum(d => d.Subtotal);
                returnPembelian.NoReturn = _returnPembelianRepo.GenerateNoReturn();
                returnPembelian.CreatedBy = SessionManager.CurrentUser!.IdUser;
                returnPembelian.StatusReturn = ReturnStatus.Pending;

                bool result = _returnPembelianRepo.CreateReturn(returnPembelian, details);

                if (result)
                {
                    AuditHelper.Log("ReturnPembelian", returnPembelian.IdReturnPembelian,
                        AuditAction.INSERT, null,
                        $"Return pembelian {returnPembelian.NoReturn} Total: {returnPembelian.TotalReturn:N0}");
                }

                return (result, result ? $"Return {returnPembelian.NoReturn} berhasil disimpan" : "Gagal menyimpan return");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error simpan return pembelian", ex);
                return (false, $"Error: {ex.Message}");
            }
        }

        // ==================== RETURN PENJUALAN ====================

        public List<ReturnPenjualan> GetAllReturnPenjualan(DateTime? start = null, DateTime? end = null)
        {
            return _returnPenjualanRepo.GetAll(start, end);
        }

        public List<Penjualan> GetPenjualanList()
        {
            // Only show Completed sales in return form (not Cancelled)
            return _penjualanRepo.GetAll().Where(p => p.StatusPenjualan == TransactionStatus.Completed).ToList();
        }

        public List<DetailPenjualanSparepart> GetDetailPenjualanSpareparts(int idPenjualan)
        {
            return _penjualanRepo.GetDetailSpareparts(idPenjualan);
        }

        public (bool Success, string Message) SimpanReturnPenjualan(
            ReturnPenjualan returnPenjualan, List<DetailReturnPenjualan> details)
        {
            try
            {
                if (details.Count == 0)
                    return (false, "Minimal satu item harus dipilih untuk return");

                foreach (var d in details)
                {
                    if (d.JumlahReturn <= 0)
                        return (false, $"Jumlah return untuk {d.NamaSparepart} harus lebih dari 0");
                }

                returnPenjualan.TotalReturn = details.Sum(d => d.Subtotal);
                returnPenjualan.NoReturn = _returnPenjualanRepo.GenerateNoReturn();
                returnPenjualan.CreatedBy = SessionManager.CurrentUser!.IdUser;
                returnPenjualan.StatusReturn = ReturnStatus.Pending;

                bool result = _returnPenjualanRepo.CreateReturn(returnPenjualan, details);

                if (result)
                {
                    AuditHelper.Log("ReturnPenjualan", returnPenjualan.IdReturnPenjualan,
                        AuditAction.INSERT, null,
                        $"Return penjualan {returnPenjualan.NoReturn} Total: {returnPenjualan.TotalReturn:N0}");
                }

                return (result, result ? $"Return {returnPenjualan.NoReturn} berhasil disimpan" : "Gagal menyimpan return");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error simpan return penjualan", ex);
                return (false, $"Error: {ex.Message}");
            }
        }
    }
}
