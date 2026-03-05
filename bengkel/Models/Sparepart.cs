namespace bengkel.Models
{
    /// <summary>
    /// Model untuk Sparepart (inventory)
    /// </summary>
    public class Sparepart
    {
        public int IdSparepart { get; set; }
        public string KodeSparepart { get; set; } = string.Empty;
        public string NamaSparepart { get; set; } = string.Empty;
        public string? Kategori { get; set; }
        public decimal HargaBeli { get; set; }
        public decimal HargaJual { get; set; }
        public int Stok { get; set; }
        public int MinimumStok { get; set; } = 5;
        public string? Satuan { get; set; }
        public string? Lokasi { get; set; }
        public string? Keterangan { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }

        // Helper properties
        public bool IsLowStock => Stok <= MinimumStok;
        public bool IsOutOfStock => Stok == 0;
        public decimal ProfitMargin => HargaJual > 0 ? ((HargaJual - HargaBeli) / HargaJual * 100) : 0;
    }
}
