using bengkel.DataAccess;
using bengkel.Helpers;
using bengkel.Models;

namespace bengkel.Services
{
    public class TransaksiService
    {
        private readonly TransaksiRepository _transaksiRepository;
        private readonly BarangRepository _barangRepository;

        public TransaksiService()
        {
            _transaksiRepository = new TransaksiRepository();
            _barangRepository = new BarangRepository();
        }

        public bool CreateTransaksi(List<DetailTransaksi> details, string? keterangan = null)
        {
            try
            {
                if (details == null || details.Count == 0)
                {
                    throw new ArgumentException("Detail transaksi tidak boleh kosong");
                }

                // Validate stock
                foreach (var detail in details)
                {
                    var barang = _barangRepository.GetById(detail.BarangId);
                    if (barang == null)
                    {
                        throw new ArgumentException($"Barang tidak ditemukan: {detail.NamaBarang}");
                    }

                    if (barang.Stok < detail.Jumlah)
                    {
                        throw new ArgumentException($"Stok {detail.NamaBarang} tidak mencukupi (Tersedia: {barang.Stok})");
                    }
                }

                // Calculate totals
                decimal totalHarga = details.Sum(d => d.Subtotal);
                decimal totalProfit = details.Sum(d => d.Profit);

                var transaksi = new Transaksi
                {
                    NoTransaksi = _transaksiRepository.GenerateNoTransaksi(),
                    TanggalTransaksi = DateTime.Now,
                    UserId = SessionManager.CurrentUser?.IdUser ?? 0,
                    TotalHarga = totalHarga,
                    TotalProfit = totalProfit,
                    Keterangan = keterangan
                };

                return _transaksiRepository.Insert(transaksi, details);
            }
            catch (Exception ex)
            {
                Logger.LogError("Error creating transaksi", ex);
                throw;
            }
        }

        public List<Transaksi> GetTransaksiByDateRange(DateTime startDate, DateTime endDate)
        {
            return _transaksiRepository.GetByDateRange(startDate, endDate);
        }

        public List<DetailTransaksi> GetDetailTransaksi(int transaksiId)
        {
            return _transaksiRepository.GetDetailByTransaksiId(transaksiId);
        }
    }
}
