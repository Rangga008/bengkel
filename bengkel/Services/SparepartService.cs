using bengkel.DataAccess;
using bengkel.Helpers;
using bengkel.Models;

namespace bengkel.Services
{
    public class SparepartService
    {
        private readonly SparepartRepository _repo;
        private readonly AuditLogRepository _auditRepo;

        public SparepartService()
        {
            _repo = new SparepartRepository();
            _auditRepo = new AuditLogRepository();
        }

        public List<Sparepart> GetAll(bool includeDeleted = false)
        {
            return _repo.GetAll(includeDeleted);
        }

        public List<Sparepart> GetLowStock()
        {
            return _repo.GetLowStock();
        }

        public List<Sparepart> Search(string keyword)
        {
            return _repo.Search(keyword);
        }

        public Sparepart? GetById(int id)
        {
            return _repo.GetById(id);
        }

        public (bool Success, string Message) Tambah(Sparepart sparepart)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sparepart.KodeSparepart))
                    return (false, "Kode sparepart tidak boleh kosong");
                if (string.IsNullOrWhiteSpace(sparepart.NamaSparepart) || sparepart.NamaSparepart.Length < 3)
                    return (false, "Nama sparepart minimal 3 karakter");
                if (sparepart.HargaBeli <= 0)
                    return (false, "Harga beli harus lebih dari 0");
                if (sparepart.HargaJual <= 0)
                    return (false, "Harga jual harus lebih dari 0");
                if (sparepart.HargaJual < sparepart.HargaBeli)
                    return (false, "Harga jual tidak boleh lebih kecil dari harga beli");
                if (sparepart.Stok < 0)
                    return (false, "Stok tidak boleh negatif");
                if (sparepart.MinimumStok < 0)
                    return (false, "Minimum stok tidak boleh negatif");

                // Check kode duplikat
                var existing = _repo.GetByKode(sparepart.KodeSparepart);
                if (existing != null)
                    return (false, $"Kode sparepart '{sparepart.KodeSparepart}' sudah digunakan");

                sparepart.CreatedBy = SessionManager.CurrentUser?.IdUser;
                sparepart.CreatedAt = DateTime.Now;

                bool result = _repo.Insert(sparepart);
                if (result)
                {
                    AuditHelper.Log("Spareparts", sparepart.IdSparepart, Models.Enums.AuditAction.INSERT,
                        null, $"Tambah sparepart: {sparepart.NamaSparepart}");
                }
                return (result, result ? "Sparepart berhasil ditambahkan" : "Gagal menambahkan sparepart");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error tambah sparepart", ex);
                return (false, $"Error: {ex.Message}");
            }
        }

        public (bool Success, string Message) Update(Sparepart sparepart)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sparepart.NamaSparepart) || sparepart.NamaSparepart.Length < 3)
                    return (false, "Nama sparepart minimal 3 karakter");
                if (sparepart.HargaBeli <= 0)
                    return (false, "Harga beli harus lebih dari 0");
                if (sparepart.HargaJual <= 0)
                    return (false, "Harga jual harus lebih dari 0");
                if (sparepart.HargaJual < sparepart.HargaBeli)
                    return (false, "Harga jual tidak boleh lebih kecil dari harga beli");

                sparepart.UpdatedBy = SessionManager.CurrentUser?.IdUser;
                sparepart.UpdatedAt = DateTime.Now;

                bool result = _repo.Update(sparepart);
                if (result)
                {
                    AuditHelper.Log("Spareparts", sparepart.IdSparepart, Models.Enums.AuditAction.UPDATE,
                        null, $"Update sparepart: {sparepart.NamaSparepart}");
                }
                return (result, result ? "Sparepart berhasil diupdate" : "Gagal mengupdate sparepart");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error update sparepart", ex);
                return (false, $"Error: {ex.Message}");
            }
        }

        public (bool Success, string Message) Delete(int id)
        {
            try
            {
                var sparepart = _repo.GetById(id);
                if (sparepart == null)
                    return (false, "Sparepart tidak ditemukan");

                bool result = _repo.SoftDelete(id, SessionManager.CurrentUser?.IdUser);
                if (result)
                {
                    AuditHelper.Log("Spareparts", id, Models.Enums.AuditAction.DELETE,
                        sparepart.NamaSparepart, null);
                }
                return (result, result ? "Sparepart berhasil dihapus" : "Gagal menghapus sparepart");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error delete sparepart", ex);
                return (false, $"Error: {ex.Message}");
            }
        }

        public int GetTotalCount()
        {
            return _repo.GetAll().Count;
        }

        public int GetLowStockCount()
        {
            return _repo.GetLowStock().Count;
        }

        public (bool Success, string Message) KoreksiStok(int idSparepart, int newStok)
        {
            try
            {
                var sp = GetById(idSparepart);
                if (sp == null) return (false, "Sparepart tidak ditemukan.");
                if (newStok < 0) return (false, "Stok tidak boleh negatif.");
                var ok = _repo.UpdateStok(idSparepart, newStok);
                if (ok)
                    AuditHelper.Log("Spareparts", idSparepart, Models.Enums.AuditAction.UPDATE,
                        $"Stok: {sp.Stok}", $"Stok: {newStok}");
                return (ok, ok ? $"Stok '{sp.NamaSparepart}' berhasil dikoreksi menjadi {newStok}" : "Gagal koreksi stok.");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error koreksi stok", ex);
                return (false, $"Error: {ex.Message}");
            }
        }
    }
}
