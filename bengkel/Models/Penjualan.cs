using bengkel.Models.Enums;

namespace bengkel.Models
{
    /// <summary>
    /// Model untuk transaksi Penjualan
    /// </summary>
    public class Penjualan
    {
        public int IdPenjualan { get; set; }
        public string NoPenjualan { get; set; } = string.Empty;
        public DateTime TanggalPenjualan { get; set; } = DateTime.Now;
        public string? NamaCustomer { get; set; }
        public string? TeleponCustomer { get; set; }
        public string? NomorPlat { get; set; }
        public decimal SubtotalSparepart { get; set; }
        public decimal SubtotalJasa { get; set; }
        public decimal Diskon { get; set; }
        public decimal TotalBiaya { get; set; }
        public decimal TotalProfit { get; set; }
        public TransactionStatus StatusPenjualan { get; set; } = TransactionStatus.Draft;
        public string? Keterangan { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public string? CreatedByName { get; set; } // For display
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CancelledAt { get; set; }
        public int? CancelledBy { get; set; }

        // Helper properties
        public string StatusText => StatusPenjualan.ToString();
        public bool IsDraft => StatusPenjualan == TransactionStatus.Draft;
        public bool IsCompleted => StatusPenjualan == TransactionStatus.Completed;
        public bool IsCancelled => StatusPenjualan == TransactionStatus.Cancelled;
        public decimal GrandTotal => SubtotalSparepart + SubtotalJasa - Diskon;
        public decimal ProfitMargin => TotalBiaya > 0 ? (TotalProfit / TotalBiaya * 100) : 0;
    }

    /// <summary>
    /// Model untuk detail sparepart dalam penjualan
    /// </summary>
    public class DetailPenjualanSparepart
    {
        public int IdDetailPenjualanSparepart { get; set; }
        public int IdPenjualan { get; set; }
        public int IdSparepart { get; set; }
        public string NamaSparepart { get; set; } = string.Empty;
        public int Jumlah { get; set; }
        public decimal HargaBeli { get; set; }
        public decimal HargaJual { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Profit { get; set; }
        public string? Keterangan { get; set; }

        // Helper properties
        public decimal HargaSatuan => Jumlah > 0 ? Subtotal / Jumlah : 0;
        public decimal ProfitPerItem => Jumlah > 0 ? Profit / Jumlah : 0;
        public decimal ProfitMargin => HargaJual > 0 ? ((HargaJual - HargaBeli) / HargaJual * 100) : 0;
    }

    /// <summary>
    /// Model untuk detail service dalam penjualan
    /// </summary>
    public class DetailPenjualanService
    {
        public int IdDetailPenjualanService { get; set; }
        public int IdPenjualan { get; set; }
        public int IdService { get; set; }
        public string NamaService { get; set; } = string.Empty;
        public int Jumlah { get; set; } = 1;
        public decimal BiayaJasa { get; set; }
        public decimal Subtotal { get; set; }
        public string? NamaMekanik { get; set; }
        public string? Keterangan { get; set; }

        // Helper property
        public decimal BiayaSatuan => Jumlah > 0 ? Subtotal / Jumlah : 0;
    }
}
