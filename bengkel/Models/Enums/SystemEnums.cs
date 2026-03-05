namespace bengkel.Models.Enums
{
    /// <summary>
    /// Status untuk transaksi Pembelian dan Penjualan
    /// </summary>
    public enum TransactionStatus
    {
        Draft = 0,
        Completed = 1,
        Cancelled = 2
    }

    /// <summary>
    /// Status untuk Return (Pembelian & Penjualan)
    /// </summary>
    public enum ReturnStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }

    /// <summary>
    /// Status untuk Estimasi
    /// </summary>
    public enum EstimationStatus
    {
        Draft = 0,
        Approved = 1,
        Rejected = 2,
        Converted = 3
    }

    /// <summary>
    /// Role user dalam sistem
    /// </summary>
    public enum UserRole
    {
        Owner = 0,
        Admin = 1,
        Kasir = 2
    }

    /// <summary>
    /// Tipe aksi untuk audit log
    /// </summary>
    public enum AuditAction
    {
        INSERT = 0,
        UPDATE = 1,
        DELETE = 2,
        VIEW = 3
    }
}
