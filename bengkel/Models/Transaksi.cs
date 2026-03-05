namespace bengkel.Models
{
    public class Transaksi
    {
        public int Id { get; set; }
        public string NoTransaksi { get; set; } = string.Empty;
        public DateTime TanggalTransaksi { get; set; }
        public int UserId { get; set; }
        public decimal TotalHarga { get; set; }
        public decimal TotalProfit { get; set; }
        public string? Keterangan { get; set; }
    }

    public class DetailTransaksi
    {
        public int Id { get; set; }
        public int TransaksiId { get; set; }
        public int BarangId { get; set; }
        public string NamaBarang { get; set; } = string.Empty;
        public int Jumlah { get; set; }
        public decimal HargaBeli { get; set; }
        public decimal HargaJual { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Profit { get; set; }
    }
}
