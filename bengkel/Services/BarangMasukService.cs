using bengkel.DataAccess;
using bengkel.Helpers;
using bengkel.Models;

namespace bengkel.Services
{
    public class BarangMasukService
    {
        private readonly BarangMasukRepository _barangMasukRepository;
        private readonly BarangRepository _barangRepository;

        public BarangMasukService()
        {
            _barangMasukRepository = new BarangMasukRepository();
            _barangRepository = new BarangRepository();
        }

        public bool AddBarangMasuk(int barangId, int jumlah, string? supplier, string? keterangan)
        {
            try
            {
                if (jumlah <= 0)
                {
                    throw new ArgumentException("Jumlah harus lebih dari 0");
                }

                var barang = _barangRepository.GetById(barangId);
                if (barang == null)
                {
                    throw new ArgumentException("Barang tidak ditemukan");
                }

                var barangMasuk = new BarangMasuk
                {
                    BarangId = barangId,
                    NamaBarang = barang.NamaBarang,
                    Jumlah = jumlah,
                    Supplier = supplier,
                    TanggalMasuk = DateTime.Now,
                    UserId = SessionManager.CurrentUser?.IdUser ?? 0,
                    Keterangan = keterangan
                };

                return _barangMasukRepository.Insert(barangMasuk);
            }
            catch (Exception ex)
            {
                Logger.LogError("Error adding barang masuk", ex);
                throw;
            }
        }

        public List<BarangMasuk> GetBarangMasukByDateRange(DateTime startDate, DateTime endDate)
        {
            return _barangMasukRepository.GetByDateRange(startDate, endDate);
        }
    }
}
