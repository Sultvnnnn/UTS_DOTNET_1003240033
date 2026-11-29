# UTS .NET Inventory Product API

REST API sederhana untuk mengelola data produk. Dibuat menggunakan ASP.NET Core Web API, Entity Framework Core, dan SQLite.

## Teknologi

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQLite
- Swagger / OpenAPI

## Fitur

- Menampilkan seluruh produk
- Menampilkan produk berdasarkan ID
- Menambah produk
- Mengubah produk
- Menghapus produk
- Validasi data produk
- Validasi kode produk unik
- Penanganan error dengan format Problem Details

## Menjalankan Project

Pastikan [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) sudah terpasang.

```bash
git clone https://github.com/Sultvnnnn/UTS_DOTNET_1003240033.git
cd UTS_DOTNET_1003240033
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef database update
dotnet run
```

API berjalan di `http://localhost:5035`. Swagger tersedia di `http://localhost:5035/swagger` saat environment `Development` aktif.

## Endpoint

| Method | Endpoint | Keterangan |
| --- | --- | --- |
| `GET` | `/api/products` | Ambil seluruh produk |
| `GET` | `/api/products/{id}` | Ambil produk berdasarkan ID |
| `POST` | `/api/products` | Tambah produk |
| `PUT` | `/api/products/{id}` | Ubah produk |
| `DELETE` | `/api/products/{id}` | Hapus produk |

Contoh request tambah produk:

```json
{
  "code": "PRD-001",
  "name": "Keyboard Mechanical",
  "price": 750000,
  "stock": 12,
  "isActive": true
}
```

## Pengujian API

Import file `UTS_IF133_1003240033.postman_collection.json` ke Postman. Collection mencakup skenario sukses, validasi, data tidak ditemukan, dan kode produk duplikat.

## Struktur Project

```text
Controllers/    Endpoint REST API
Data/           Konfigurasi DbContext
DTOs/           Model request dan validasi
Middleware/     Global exception handler
Migrations/     Migrasi database EF Core
Models/         Entitas database
```

## Identitas

- Nama: Sultan Abdul Fatah
- NIM: `1003240033`
- Mata Kuliah: Pemrograman .NET
