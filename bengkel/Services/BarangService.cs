using bengkel.DataAccess;
using bengkel.Helpers;
using bengkel.Models;

namespace bengkel.Services
{
    public class BarangService
    {
        private readonly BarangRepository _barangRepository;

        public BarangService()
        {
            _barangRepository = new BarangRepository();
        }

        public List<Barang> GetAllBarang()
        {
            return _barangRepository.GetAll();
        }

        public Barang? GetBarangById(int id)
        {
            return _barangRepository.GetById(id);
        }

        public List<Barang> SearchBarang(string keyword)
        {
            return _barangRepository.Search(keyword);
        }

        public bool AddBarang(Barang barang)
        {
            try
            {
                ValidateBarang(barang);
                return _barangRepository.Insert(barang);
            }
            catch (Exception ex)
            {
                Logger.LogError("Error adding barang", ex);
                throw;
            }
        }

        public bool UpdateBarang(Barang barang)
        {
            try
            {
                ValidateBarang(barang);
                return _barangRepository.Update(barang);
            }
            catch (Exception ex)
            {
                Logger.LogError("Error updating barang", ex);
                throw;
            }
        }

        public bool DeleteBarang(int id)
        {
            try
            {
                return _barangRepository.Delete(id);
            }
            catch (Exception ex)
            {
                Logger.LogError("Error deleting barang", ex);
                throw;
            }
        }

        private void ValidateBarang(Barang barang)
        {
            if (!Validator.IsValidString(barang.KodeBarang, 1))
            {
                throw new ArgumentException("Kode barang harus diisi");
            }

            if (!Validator.IsValidString(barang.NamaBarang, 3))
            {
                throw new ArgumentException("Nama barang minimal 3 karakter");
            }

            if (!Validator.IsValidPrice(barang.HargaBeli))
            {
                throw new ArgumentException("Harga beli harus lebih dari 0");
            }

            if (!Validator.IsValidPrice(barang.HargaJual))
            {
                throw new ArgumentException("Harga jual harus lebih dari 0");
            }

            if (barang.HargaJual <= barang.HargaBeli)
            {
                throw new ArgumentException("Harga jual harus lebih tinggi dari harga beli");
            }

            if (!Validator.IsValidStock(barang.Stok))
            {
                throw new ArgumentException("Stok tidak boleh negatif");
            }
        }
    }
}
