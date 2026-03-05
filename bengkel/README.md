# Sistem Manajemen Bengkel

Aplikasi desktop manajemen bengkel kendaraan berbasis Windows Forms dan .NET 8. Mencakup manajemen sparepart, penjualan, pembelian, estimasi biaya, return, laporan, cetak invoice, dan ekspor CSV.

## Fitur Utama

| Modul | Deskripsi |
|---|---|
| **Login & Autentikasi** | BCrypt password hash, role-based (Admin, Kasir, Owner), session management |
| **Dashboard** | Ringkasan stok, transaksi hari ini, profit, dan alert stok menipis |
| **Sparepart** | CRUD sparepart, pencarian, paginasi, ekspor CSV |
| **Supplier** | CRUD supplier, validasi kode unik |
| **Service/Jasa** | CRUD jasa servis, validasi kode unik |
| **Penjualan** | Transaksi jual (sparepart + jasa), keranjang, cetak invoice |
| **Pembelian** | Purchase order ke supplier, detail item, cetak PO |
| **Estimasi Biaya** | Draft estimasi (sparepart + jasa), konversi ke penjualan, cetak |
| **Return Penjualan** | Retur barang/jasa dari transaksi penjualan |
| **Return Pembelian** | Retur barang ke supplier |
| **Laporan** | Laporan penjualan / pembelian / stok / return by date range, ekspor CSV |
| **Audit Log** | Riwayat seluruh aksi pengguna |
| **User Management** | CRUD pengguna, ganti password, nonaktifkan akun |

## Tech Stack

- **Framework**: .NET 8, Windows Forms
- **Database**: Microsoft SQL Server (Express / Full / LocalDB)
- **Data Access**: ADO.NET (`System.Data.SqlClient`)
- **Password Hashing**: `BCrypt.Net-Next`
- **Architecture**: 3-tier (Presentation -> Service -> Repository)
- **Pattern**: Repository Pattern + Session Manager

## Struktur Project

```
bengkel/
+-- Models/          # Model data (Sparepart, Penjualan, Pembelian, Estimasi, dll.)
|   +-- Enums/       # Enum status (StatusPenjualan, StatusEstimasi, dll.)
+-- DataAccess/      # Repository (akses database)
+-- Services/        # Business logic layer
+-- Forms/           # UI Windows Forms
+-- Helpers/         # DatabaseHelper, Logger, PrintHelper, ExportHelper, dll.
+-- Database/        # Script SQL setup database
|   +-- BengkelDB_Schema.sql   # Schema tabel utama
|   +-- Setup_Complete.sql     # Setup lengkap + seed user default
+-- App.config       # Connection string & konfigurasi
+-- Program.cs       # Entry point
```

## Persyaratan

- .NET 8 SDK (https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server Express / Full, atau SQL Server LocalDB
- Windows OS (WinForms hanya berjalan di Windows)

## Instalasi & Setup

### 1. Clone repo

```bash
git clone https://github.com/Rangga008/bengkel.git
cd bengkel
```

### 2. Setup Database

Buka **SQL Server Management Studio (SSMS)**, hubungkan ke SQL Server, lalu jalankan salah satu script dari folder `bengkel/Database/`:

| File | Keterangan |
|---|---|
| `BengkelDB_Schema.sql` | Hanya schema tabel |
| `Setup_Complete.sql` | Schema + user default (direkomendasikan) |

Buka file di SSMS lalu tekan **F5** untuk menjalankan.

### 3. Konfigurasi Connection String

Edit file `bengkel/App.config`:

```xml
<connectionStrings>
    <add name="BengkelDB"
         connectionString="Server=localhost;Database=BengkelDB;Trusted_Connection=True;TrustServerCertificate=True;"
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

Contoh variasi:

```
# Windows Authentication (default)
Server=localhost;Database=BengkelDB;Trusted_Connection=True;TrustServerCertificate=True;

# SQL Server Authentication
Server=localhost;Database=BengkelDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;

# LocalDB
Server=(localdb)\mssqllocaldb;Database=BengkelDB;Integrated Security=true;TrustServerCertificate=True;
```

Sesuaikan juga nama perusahaan yang muncul di print/invoice (edit `bengkel/App.config`):

```xml
<appSettings>
    <add key="company.name"    value="Bengkel Maju Jaya" />
    <add key="company.address" value="Jl. Raya No. 1" />
    <add key="company.city"    value="Kota" />
    <add key="company.phone"   value="0800-000-0000" />
</appSettings>
```

### 4. Build & Jalankan

```bash
dotnet restore
dotnet build
dotnet run --project bengkel/bengkel.csproj
```

Atau buka `bengkel.slnx` di **Visual Studio 2022+**, lalu tekan **F5**.

## Akun Default

| Username | Password  | Role  |
|----------|-----------|-------|
| admin    | admin123  | Admin |
| kasir    | admin123  | Kasir |
| owner    | admin123  | Owner |

Ganti password setelah login pertama melalui menu **User Management**.

## Fitur Cetak & Ekspor

- **Cetak Invoice Penjualan** - layout portrait, nama perusahaan dari `App.config`
- **Cetak PO Pembelian** - detail item + total
- **Cetak Estimasi Biaya** - dua tabel: jasa & sparepart
- **Cetak Return** - alasan retur + detail item
- **Ekspor CSV** - seluruh data (bukan hanya halaman yang sedang tampil)

## Keamanan

- Password di-hash menggunakan **BCrypt** - tidak pernah disimpan plaintext
- Semua query menggunakan **parameterized query** - mencegah SQL Injection
- **Role-based access**: menu disesuaikan per role
- **Audit log** mencatat setiap aksi (tambah, ubah, hapus, login)

## Logging

Log disimpan di `Logs/log_YYYYMMDD.txt`:

```
[2025-01-15 10:30:45] [INFO] Login berhasil: admin (Admin)
[2025-01-15 10:31:20] [ERROR] Error saat menyimpan sparepart: ...
```

## Troubleshooting

**Tidak bisa konek ke database**
- Pastikan SQL Server berjalan (`services.msc` -> SQL Server)
- Periksa connection string di `App.config`
- Pastikan database `BengkelDB` sudah dibuat dengan menjalankan script SQL

**Login gagal**
- Jalankan `Setup_Complete.sql` untuk memastikan user default tersedia
- Aktifkan SQL Server Authentication jika menggunakan `User Id=sa`

**Build error `System.Data.SqlClient`**
```bash
dotnet add package System.Data.SqlClient --version 4.8.6
```

## Lisensi

MIT License - bebas digunakan untuk keperluan belajar maupun komersial.
Lihat file LICENSE untuk detail lengkap.

---

Dibuat dengan .NET 8 Windows Forms | https://github.com/Rangga008
