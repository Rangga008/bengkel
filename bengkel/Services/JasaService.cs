using bengkel.DataAccess;
using bengkel.Helpers;
using bengkel.Models;

namespace bengkel.Services
{
    public class JasaService
    {
        private readonly ServiceRepository _repo;

        public JasaService()
        {
            _repo = new ServiceRepository();
        }

        public List<Service> GetAll(bool includeDeleted = false)
        {
            return _repo.GetAll(includeDeleted);
        }

        public List<Service> Search(string keyword)
        {
            return _repo.Search(keyword);
        }

        public Service? GetById(int id)
        {
            return _repo.GetById(id);
        }

        public (bool Success, string Message) Tambah(Service service)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(service.KodeService))
                    return (false, "Kode service tidak boleh kosong");
                if (string.IsNullOrWhiteSpace(service.NamaService) || service.NamaService.Length < 3)
                    return (false, "Nama service minimal 3 karakter");
                if (service.BiayaJasa < 0)
                    return (false, "Biaya jasa tidak boleh negatif");

                service.CreatedBy = SessionManager.CurrentUser?.IdUser;
                service.CreatedAt = DateTime.Now;

                bool result = _repo.Insert(service);
                return (result, result ? "Service berhasil ditambahkan" : "Gagal menambahkan service");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error tambah service", ex);
                return (false, $"Error: {ex.Message}");
            }
        }

        public (bool Success, string Message) Update(Service service)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(service.NamaService) || service.NamaService.Length < 3)
                    return (false, "Nama service minimal 3 karakter");
                if (service.BiayaJasa < 0)
                    return (false, "Biaya jasa tidak boleh negatif");

                service.UpdatedBy = SessionManager.CurrentUser?.IdUser;
                service.UpdatedAt = DateTime.Now;

                bool result = _repo.Update(service);
                return (result, result ? "Service berhasil diupdate" : "Gagal mengupdate service");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error update service", ex);
                return (false, $"Error: {ex.Message}");
            }
        }

        public (bool Success, string Message) Delete(int id)
        {
            try
            {
                var service = _repo.GetById(id);
                if (service == null)
                    return (false, "Service tidak ditemukan");

                bool result = _repo.SoftDelete(id, SessionManager.CurrentUser?.IdUser);
                return (result, result ? "Service berhasil dihapus" : "Gagal menghapus service");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error delete service", ex);
                return (false, $"Error: {ex.Message}");
            }
        }
    }
}
