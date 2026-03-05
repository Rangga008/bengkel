namespace bengkel.Models
{
    public class BarangMasuk
    {
        public int Id { get; set; }
        public int BarangId { get; set; }
        public string NamaBarang { get; set; } = string.Empty;
        public int Jumlah { get; set; }
        public string? Supplier { get; set; }
        public DateTime TanggalMasuk { get; set; }
        public int UserId { get; set; }
        public string? Keterangan { get; set; }
    }
}
