namespace bengkel.Models
{
    /// <summary>
    /// Model untuk Master Service (jasa)
    /// </summary>
    public class Service
    {
        public int IdService { get; set; }
        public string KodeService { get; set; } = string.Empty;
        public string NamaService { get; set; } = string.Empty;
        public string? Kategori { get; set; }
        public decimal BiayaJasa { get; set; }
        public int? EstimasiWaktu { get; set; } // dalam menit
        public string? Keterangan { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }

        // Helper property
        public string EstimasiWaktuText
        {
            get
            {
                if (!EstimasiWaktu.HasValue || EstimasiWaktu == 0)
                    return "Tidak ditentukan";

                int hours = EstimasiWaktu.Value / 60;
                int minutes = EstimasiWaktu.Value % 60;

                if (hours > 0 && minutes > 0)
                    return $"{hours} jam {minutes} menit";
                else if (hours > 0)
                    return $"{hours} jam";
                else
                    return $"{minutes} menit";
            }
        }
    }
}
