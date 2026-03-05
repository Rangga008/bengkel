using bengkel.Models.Enums;

namespace bengkel.Models
{
    /// <summary>
    /// Model untuk transaksi Pembelian (Purchase Order)
    /// </summary>
    public class Pembelian
    {
        public int IdPembelian { get; set; }
        public string NoPembelian { get; set; } = string.Empty;
        public DateTime TanggalPembelian { get; set; } = DateTime.Now;
        public int IdSupplier { get; set; }
        public string? NamaSupplier { get; set; } // For display
        public decimal Subtotal { get; set; }
        public decimal Diskon { get; set; }
        public decimal PPN { get; set; }
        public decimal TotalBiaya { get; set; }
        public TransactionStatus StatusPembelian { get; set; } = TransactionStatus.Draft;
        public string? Keterangan { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public string? CreatedByName { get; set; } // For display
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CancelledAt { get; set; }
        public int? CancelledBy { get; set; }

        // Helper properties
        public string StatusText => StatusPembelian.ToString();
        public bool IsDraft => StatusPembelian == TransactionStatus.Draft;
        public bool IsCompleted => StatusPembelian == TransactionStatus.Completed;
        public bool IsCancelled => StatusPembelian == TransactionStatus.Cancelled;
    }

    /// <summary>
    /// Model untuk detail item Pembelian
    /// </summary>
    public class DetailPembelian
    {
        public int IdDetailPembelian { get; set; }
        public int IdPembelian { get; set; }
        public int IdSparepart { get; set; }
        public string NamaSparepart { get; set; } = string.Empty;
        public int Jumlah { get; set; }
        public decimal HargaBeli { get; set; }
        public decimal Subtotal { get; set; }
        public string? Keterangan { get; set; }

        // Helper property
        public decimal HargaSatuan => Jumlah > 0 ? Subtotal / Jumlah : 0;
    }
}
