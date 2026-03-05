namespace bengkel.Models
{
    /// <summary>
    /// Model untuk data Supplier
    /// </summary>
    public class Supplier
    {
        public int IdSupplier { get; set; }
        public string KodeSupplier { get; set; } = string.Empty;
        public string NamaSupplier { get; set; } = string.Empty;
        public string? Alamat { get; set; }
        public string? Telepon { get; set; }
        public string? Email { get; set; }
        public string? ContactPerson { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }
    }
}
