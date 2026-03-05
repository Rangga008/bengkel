using bengkel.Models.Enums;

namespace bengkel.Models
{
    /// <summary>
    /// Model untuk Return Pembelian (Return to Supplier)
    /// </summary>
    public class ReturnPembelian
    {
        public int IdReturnPembelian { get; set; }
        public string NoReturn { get; set; } = string.Empty;
        public DateTime TanggalReturn { get; set; } = DateTime.Now;
        public int IdPembelian { get; set; }
        public string? NoPembelian { get; set; } // For display
        public decimal TotalReturn { get; set; }
        public ReturnStatus StatusReturn { get; set; } = ReturnStatus.Pending;
        public string? Alasan { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public string? CreatedByName { get; set; } // For display
        public DateTime? ApprovedAt { get; set; }
        public int? ApprovedBy { get; set; }
        public string? ApprovedByName { get; set; } // For display

        // Helper properties
        public string StatusText => StatusReturn.ToString();
        public bool IsPending => StatusReturn == ReturnStatus.Pending;
        public bool IsApproved => StatusReturn == ReturnStatus.Approved;
        public bool IsRejected => StatusReturn == ReturnStatus.Rejected;
    }

    /// <summary>
    /// Model untuk detail item Return Pembelian
    /// </summary>
    public class DetailReturnPembelian
    {
        public int IdDetailReturnPembelian { get; set; }
        public int IdReturnPembelian { get; set; }
        public int IdDetailPembelian { get; set; }
        public int IdSparepart { get; set; }
        public string NamaSparepart { get; set; } = string.Empty;
        public int JumlahReturn { get; set; }
        public decimal HargaBeli { get; set; }
        public decimal Subtotal { get; set; }
        public string? Alasan { get; set; }

        // Helper property
        public decimal HargaSatuan => JumlahReturn > 0 ? Subtotal / JumlahReturn : 0;
    }

    /// <summary>
    /// Model untuk Return Penjualan (Return from Customer)
    /// </summary>
    public class ReturnPenjualan
    {
        public int IdReturnPenjualan { get; set; }
        public string NoReturn { get; set; } = string.Empty;
        public DateTime TanggalReturn { get; set; } = DateTime.Now;
        public int IdPenjualan { get; set; }
        public string? NoPenjualan { get; set; } // For display
        public decimal TotalReturn { get; set; }
        public ReturnStatus StatusReturn { get; set; } = ReturnStatus.Pending;
        public string? Alasan { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public string? CreatedByName { get; set; } // For display
        public DateTime? ApprovedAt { get; set; }
        public int? ApprovedBy { get; set; }
        public string? ApprovedByName { get; set; } // For display

        // Helper properties
        public string StatusText => StatusReturn.ToString();
        public bool IsPending => StatusReturn == ReturnStatus.Pending;
        public bool IsApproved => StatusReturn == ReturnStatus.Approved;
        public bool IsRejected => StatusReturn == ReturnStatus.Rejected;
    }

    /// <summary>
    /// Model untuk detail item Return Penjualan
    /// </summary>
    public class DetailReturnPenjualan
    {
        public int IdDetailReturnPenjualan { get; set; }
        public int IdReturnPenjualan { get; set; }
        public int IdDetailPenjualanSparepart { get; set; }
        public int IdSparepart { get; set; }
        public string NamaSparepart { get; set; } = string.Empty;
        public int JumlahReturn { get; set; }
        public decimal HargaJual { get; set; }
        public decimal Subtotal { get; set; }
        public string? Alasan { get; set; }

        // Helper property
        public decimal HargaSatuan => JumlahReturn > 0 ? Subtotal / JumlahReturn : 0;
    }
}
