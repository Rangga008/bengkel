using bengkel.Models.Enums;

namespace bengkel.Models
{
    /// <summary>
    /// Model untuk Estimasi Biaya
    /// </summary>
    public class Estimasi
    {
        public int IdEstimasi { get; set; }
        public string NoEstimasi { get; set; } = string.Empty;
        public DateTime TanggalEstimasi { get; set; } = DateTime.Now;
        public string? NamaCustomer { get; set; }
        public string? TeleponCustomer { get; set; }
        public string? NomorPlat { get; set; }
        public string? Keluhan { get; set; }
        public decimal SubtotalSparepart { get; set; }
        public decimal SubtotalJasa { get; set; }
        public decimal EstimasiTotal { get; set; }
        public EstimationStatus StatusEstimasi { get; set; } = EstimationStatus.Draft;
        public int? IdPenjualan { get; set; } // ID penjualan jika sudah di-convert
        public string? Keterangan { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public string? CreatedByName { get; set; } // For display
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }

        // Helper properties
        public string StatusText => StatusEstimasi.ToString();
        public bool IsDraft => StatusEstimasi == EstimationStatus.Draft;
        public bool IsApproved => StatusEstimasi == EstimationStatus.Approved;
        public bool IsRejected => StatusEstimasi == EstimationStatus.Rejected;
        public bool IsConverted => StatusEstimasi == EstimationStatus.Converted;
        public bool CanConvert => StatusEstimasi == EstimationStatus.Approved && !IdPenjualan.HasValue;
        public decimal GrandTotal => SubtotalSparepart + SubtotalJasa;
    }

    /// <summary>
    /// Model untuk detail sparepart dalam estimasi
    /// </summary>
    public class DetailEstimasiSparepart
    {
        public int IdDetailEstimasiSparepart { get; set; }
        public int IdEstimasi { get; set; }
        public int IdSparepart { get; set; }
        public string NamaSparepart { get; set; } = string.Empty;
        public int Jumlah { get; set; }
        public decimal HargaJual { get; set; }
        public decimal Subtotal { get; set; }

        // Helper property
        public decimal HargaSatuan => Jumlah > 0 ? Subtotal / Jumlah : 0;
    }

    /// <summary>
    /// Model untuk detail service dalam estimasi
    /// </summary>
    public class DetailEstimasiService
    {
        public int IdDetailEstimasiService { get; set; }
        public int IdEstimasi { get; set; }
        public int IdService { get; set; }
        public string NamaService { get; set; } = string.Empty;
        public int Jumlah { get; set; } = 1;
        public decimal BiayaJasa { get; set; }
        public decimal Subtotal { get; set; }

        // Helper property
        public decimal BiayaSatuan => Jumlah > 0 ? Subtotal / Jumlah : 0;
    }
}
