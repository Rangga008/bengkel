namespace bengkel.Models
{
    public class Barang
    {
        public int Id { get; set; }
        public string KodeBarang { get; set; } = string.Empty;
        public string NamaBarang { get; set; } = string.Empty;
        public decimal HargaBeli { get; set; }
        public decimal HargaJual { get; set; }
        public int Stok { get; set; }
        public string? Satuan { get; set; }
        public string? Kategori { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
