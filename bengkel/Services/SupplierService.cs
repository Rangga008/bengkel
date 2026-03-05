using bengkel.DataAccess;
using bengkel.Helpers;
using bengkel.Models;

namespace bengkel.Services
{
    public class SupplierService
    {
        private readonly SupplierRepository _repo;

        public SupplierService()
        {
            _repo = new SupplierRepository();
        }

        public List<Supplier> GetAll(bool includeDeleted = false)
        {
            return _repo.GetAll(includeDeleted);
        }

        public Supplier? GetById(int id)
        {
            return _repo.GetById(id);
        }

        public (bool Success, string Message) Tambah(Supplier supplier)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(supplier.KodeSupplier))
                    return (false, "Kode supplier tidak boleh kosong");
                if (string.IsNullOrWhiteSpace(supplier.NamaSupplier) || supplier.NamaSupplier.Length < 3)
                    return (false, "Nama supplier minimal 3 karakter");

                var existing = _repo.GetByKode(supplier.KodeSupplier);
                if (existing != null)
                    return (false, $"Kode supplier '{supplier.KodeSupplier}' sudah digunakan");

                supplier.CreatedBy = SessionManager.CurrentUser?.IdUser;
                supplier.CreatedAt = DateTime.Now;

                bool result = _repo.Insert(supplier);
                return (result, result ? "Supplier berhasil ditambahkan" : "Gagal menambahkan supplier");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error tambah supplier", ex);
                return (false, $"Error: {ex.Message}");
            }
        }

        public (bool Success, string Message) Update(Supplier supplier)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(supplier.NamaSupplier) || supplier.NamaSupplier.Length < 3)
                    return (false, "Nama supplier minimal 3 karakter");

                supplier.UpdatedBy = SessionManager.CurrentUser?.IdUser;
                supplier.UpdatedAt = DateTime.Now;

                bool result = _repo.Update(supplier);
                return (result, result ? "Supplier berhasil diupdate" : "Gagal mengupdate supplier");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error update supplier", ex);
                return (false, $"Error: {ex.Message}");
            }
        }

        public (bool Success, string Message) Delete(int id)
        {
            try
            {
                var supplier = _repo.GetById(id);
                if (supplier == null)
                    return (false, "Supplier tidak ditemukan");

                bool result = _repo.SoftDelete(id, SessionManager.CurrentUser?.IdUser);
                return (result, result ? "Supplier berhasil dihapus" : "Gagal menghapus supplier");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error delete supplier", ex);
                return (false, $"Error: {ex.Message}");
            }
        }
    }
}
