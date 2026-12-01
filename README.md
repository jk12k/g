# Paket Belajar C# — ASAS (5 Jam)

Folder ini isinya **kode yang gaya penulisannya sama dengan kode gurumu**, bukan gaya "AI modern".
Semua aturan diambil dari file materi yang kamu kasih (slide `1. Lat_*`, `Konversi_Suhu`, modul
method, PDF enkapsulasi, dan `Pertemuan 1`).

## Isi folder

| File | Isi | Kapan dibaca |
|---|---|---|
| `00-GAYA-KODE-GURU.md` | 12 aturan penulisan kode guru + bukti potongan kode aslinya | **PALING DULU**, 15 menit |
| `01-RINGKASAN-MATERI.md` | Materi Pertemuan 1–7 + PBO, versi padat | Jam 1 |
| `02-Soal-1-Tender/` | Jawaban Soal 1 (console, 40 poin) + `PENJELASAN.md` | Jam 1–2 |
| `03-Soal-2-Warung/` | Jawaban Soal 2 (WinForms, 60 poin) + `PANDUAN-DESIGNER.md` | Jam 3–4 |
| `04-LATIHAN-TERPIMPIN.md` | 8 latihan + kunci, buat hafalan jari | sela-sela |
| `05-CEKLIST-HAFALAN.md` | Snippet hafalan + checklist sebelum ujian | Jam terakhir |

## Jadwal 5 jam (ikutin urutannya, jangan diacak)

**Jam 1 — dasar & gaya (60 menit)**
1. Baca `00-GAYA-KODE-GURU.md` (15 menit).
2. Baca `01-RINGKASAN-MATERI.md` bagian Variabel, Operator, Percabangan, Looping (25 menit).
3. Buka `02-Soal-1-Tender/Program.cs`, baca sambil cocokkan ke `PENJELASAN.md` (20 menit).

**Jam 2 — ketik ulang Soal 1 dari nol (60 menit)**
- Buka Visual Studio → New Project → Console App → nama `TenderBangunan`.
- Ketik ulang **tanpa lihat** jawaban. Kalau lupa, buka sebentar lalu tutup.
- Target: 25 menit selesai, sisa waktu debug sampai menu 1, 2, 3 jalan semua.

**Jam 3 — PBO + WinForms mulai (60 menit)**
1. Baca bagian PBO + Enkapsulasi di `01-RINGKASAN-MATERI.md` (15 menit). Ini inti Soal 1.
2. Baca `03-Soal-2-Warung/PANDUAN-DESIGNER.md` bagian FormLogin + FormDashboard (15 menit).
3. Bikin project WinForms baru, bikin **FormLogin + FormDashboard saja** sampai login bisa pindah form (30 menit).

**Jam 4 — form Pesanan & Pelanggan (60 menit)**
- Tambah FormPesanan (paket, jumlah, harga, bayar, kembali, gambar) dan FormPelanggan.
- Ikuti tabel kontrol di panduan. Jangan hias dulu, yang penting jalan.

**Jam 5 — ulangan kilat + hafalan (60 menit)**
1. Hapus/rename project latihan, bikin ulang **FormPesanan** dari nol (20 menit).
2. Kerjakan `04-LATIHAN-TERPIMPIN.md` nomor 1–6 (20 menit).
3. Baca `05-CEKLIST-HAFALAN.md` + hafalkan 10 snippet (20 menit).

## Aturan main biar kode terlihat "buatan sendiri"

1. **Jangan pakai** `$"..."`, `var`, LINQ, lambda, `?.`, `async`. Gurumu tidak pakai itu di semua materi.
2. **Pakai** `Convert.ToXxx`, `TryParse`, `+` untuk gabung teks, `{0}` untuk `Console.WriteLine`.
3. Nama variabel **bahasa Indonesia**: `panjang`, `lebar`, `jumlah`, `harga`, `total`, `kembali`, `hitung`.
4. Nama kontrol pakai prefix: `txt`, `lbl`, `btn`, `cmb`, `chk`, `rbt`, `dtm`, `lst`.
5. Kurung kurawal **turun baris** (bukan `{` di ujung baris).
6. Kasih komentar penanda `//1`, `//2` di percabangan — ini ciri khas beliau banget.

## Catatan teknis

- Project di sini target `net8.0` / `net8.0-windows` (bisa dibuka VS 2022).
  Kalau VS kamu lebih lama: New Project baru, lalu **copy file `.cs` saja** (jangan copy `.csproj`).
- Soal 2 butuh Windows untuk dijalankan. Kalau kamu cuma punya Linux, kodingnya tetap bisa
  (file sudah lolos compile), tapi ujicoba tampilan harus di laptop sekolah / Windows.
- Kode di `03-Soal-2-Warung/*.Designer.cs` itu hasil "drag & drop" yang ditulis manual. Di ujian
  kamu **tidak perlu** nulis file Designer — kamu drag kontrol di Visual Studio, lalu yang kamu
  tulis cuma bagian `_Click` (event handler) di file `.cs`.
