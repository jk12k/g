# CARA PAKAI (baca ini dulu, 2 menit)

## Isi paket

```
02-Soal-1-Tender/     → jawaban Soal 1 (console, 40 poin)
03-Soal-2-Warung/     → jawaban Soal 2 (WinForms, 60 poin)
belajar/              → tempat latihan, isinya kode Soal 1 yang bisa langsung dijalankan
```

## Soal 1 — Console

**Di Windows / Visual Studio:**
1. Buka `02-Soal-1-Tender/TenderBangunan.sln`
2. Tekan **F5**

Kalau VS kamu nggak mau buka file `.sln`-nya (versi lama):
1. File → New → Project → **Console App** → nama `TenderBangunan`
2. Hapus isi `Program.cs` yang baru dibuat
3. Copy **seluruh isi** `02-Soal-1-Tender/Program.cs` ke situ
4. F5

**Di Linux / terminal:**
```
cd belajar
dotnet run
```

## Soal 2 — WinForms

1. Buka `03-Soal-2-Warung/AplikasiWarung.sln`
2. Tekan **F5**

Kalau VS kamu versi lama dan project nggak mau kebuka:
1. File → New → Project → **Windows Forms App** → nama `AplikasiWarung`
2. Copy semua file `.cs` **kecuali** `*.Designer.cs` dan `Program.cs`
3. Bikin form baru dengan nama yang sama (`FormLogin`, `FormDashboard`, `FormPesanan`,
   `FormPelanggan`, `FormPaket`), lalu copy isi method dari file `.cs` ke form masing-masing
4. Untuk kontrolnya, ikuti tabel di `03-Soal-2-Warung/PANDUAN-DESIGNER.md`

**Login:**
- `admin` / `123` → masuk dashboard (bisa pesan & kelola pelanggan)
- `user` / `123` → cuma lihat daftar paket

## Kalau ditanya guru "ini kamu bikin sendiri?"

Bisa jelaskan alurnya:
- **Soal 1**: class `Bangun` menyimpan `panjang` dan `lebar` (private) + `jariJari` (protected).
  6 class turunan meng-override `Luas()` / `Volume()`. Menu pakai `do-while` + `switch` + validasi.
- **Soal 2**: login → dashboard (MenuStrip) → pesanan (hitung total, bayar, kembali) →
  pelanggan (validasi + ListBox). Semua perpindahan form pakai `Show()` + `Hide()`.

## Catatan

- Soal 2 hanya bisa dijalankan di Windows (WinForms). Kalau di Linux, kodingnya tetap valid,
  tapi tampilan nggak bisa dibuka.
- Kalau ada error saat buka project: biasanya karena versi .NET beda. Pakai cara "New Project
  lalu copy file" di atas, itu paling aman.
