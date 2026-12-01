# Soal 1 — Aplikasi Perhitungan Tender Bangunan (40 poin)

File: `Program.cs` (satu file, semua class di dalamnya — sama seperti contoh di PDF enkapsulasi).

## 1. Cek dulu: semua yang diminta soal sudah ada di mana?

| Permintaan soal | Ada di kode | Keterangan |
|---|---|---|
| `class` | `class Bangun`, `Persegi`, `LayangLayang`, `Lingkaran`, `Balok`, `Kubus`, `PrismaSegiLima`, `Program` | 8 class |
| `objek` | `Bangun bangun = new Persegi();` | variabel induk diisi objek turunan |
| `method` | `IsiPanjang`, `AmbilPanjang`, `Luas`, `Volume`, `InputAngka`, `MenuLuas`, `MenuVolume` | — |
| `enkapsulasi` | `private double panjang; private double lebar;` + method `Isi...` / `Ambil...` | data tidak bisa diubah langsung dari luar |
| `inheritance` | `class Persegi : Bangun` (semua turunan pakai `: Bangun`) | 6 class turunan |
| 2 variabel `private` | `panjang`, `lebar` | di class `Bangun` |
| 1 variabel `protected` | `jariJari` | dipakai `Lingkaran` |
| 2 method polimorfisme | `Luas()` dan `Volume()` → `virtual` + `override` | 2 method, sesuai soal |
| Validasi di luar pilihan | `else` di menu, `default` di switch, `TryParse` untuk angka | menu salah tidak bikin crash |

## 2. Kenapa desainnya seperti ini?

- `Bangun` = class **induk** yang menyimpan data umum (panjang, lebar, jari-jari).
- Bentuk 2D (`Persegi`, `LayangLayang`, `Lingkaran`) meng-`override` **Luas()**.
- Bentuk 3D (`Balok`, `Kubus`, `PrismaSegiLima`) meng-`override` **Volume()**.
- Di `Main`, variabelnya selalu `Bangun bangun`, bukan `Persegi bangun`. Ini **bukti polimorfisme**:
  satu variabel bertipe induk, tapi method yang jalan tergantung objek aslinya.

Kalau guru tanya "mana polimorfismenya?", jawab sambil nunjuk 3 baris ini:

```csharp
Bangun bangun = null;              // tipe induk
bangun = new Persegi();            // isi objek anak
Console.WriteLine(bangun.Luas());  // yang jalan = Luas() milik Persegi
```

## 3. Bagian penting yang harus kamu paham (bukan hafal doang)

### a. Enkapsulasi + inheritance
```csharp
class Bangun
{
    private double panjang;      // private  = enkapsulasi
    private double lebar;        // private  = enkapsulasi
    protected double jariJari;   // protected = boleh dipakai class turunan

    public void IsiPanjang(double p)
    {
        panjang = p;
    }

    public double AmbilPanjang()
    {
        return panjang;
    }

    public virtual double Luas()
    {
        return panjang * lebar;
    }

    public virtual double Volume()
    {
        return 0;
    }
}
```
- `private` → anak class **tidak boleh** akses langsung, makanya disediakan `Isi...`/`Ambil...`.
- `protected` → anak class **boleh** akses langsung. Lihat `Lingkaran`:
```csharp
class Lingkaran : Bangun
{
    public override double Luas()
    {
        return 3.14 * jariJari * jariJari;   // jariJari protected, sah
    }
}
```
- Kalau `Lingkaran` coba `return 3.14 * panjang * panjang;` → **error**, karena `panjang` private.

### b. Polimorfisme (`virtual` / `override`)
- Induk menulis `public virtual double Volume()`.
- Anak menulis `public override double Volume()`.
- Tanpa `virtual`/`override`, method anak menyembunyikan method induk dan polimorfisme tidak jalan.

Contoh yang menjelaskan kenapa perlu `override`:
```csharp
class Balok : Bangun
{
    private double tinggi;

    public void IsiTinggi(double t)
    {
        tinggi = t;
    }

    public override double Volume()
    {
        return AmbilPanjang() * AmbilLebar() * tinggi;
    }
}
```

### c. Menu + validasi pilihan
```csharp
Console.Write("Masukan Pilihan Anda : ");

if (int.TryParse(Console.ReadLine(), out pilihan) == false)
{
    pilihan = 0;         // kalau user ketik huruf, dianggap salah pilihan
}

switch (pilihan)
{
    case 1:
        MenuLuas();
        break;
    case 2:
        MenuVolume();
        break;
    case 3:
        Console.WriteLine("Terima kasih...");
        break;
    default:
        Console.WriteLine("Pilihan tidak tersedia, silahkan ulangi!");
        Console.ReadLine();
        break;
}
```
`do { ... } while (pilihan != 3);` bikin menu balik lagi ke atas sampai user pilih keluar.

### d. Validasi input angka
```csharp
static double InputAngka(string pesan)
{
    double nilai;

    Console.Write(pesan);

    while (double.TryParse(Console.ReadLine(), out nilai) == false)
    {
        Console.Write("Input harus berupa angka, ulangi : ");
    }

    return nilai;
}
```
Satu method ini dipakai 7 kali (panjang, lebar, diagonal, jari-jari, sisi, tinggi). Ini yang bikin
kode pendek tapi tetap aman.

## 4. Alur program (gambaran buat dijelaskan ke guru)

```
Main
 ├─ menu utama (1 luas / 2 volume / 3 keluar)  ← diulang terus (do-while)
 ├─ MenuLuas
 │   ├─ pilih 1 → Persegi        → IsiPanjang, IsiLebar → Luas()
 │   ├─ pilih 2 → LayangLayang   → IsiPanjang(d1), IsiLebar(d2) → Luas()
 │   └─ pilih 3 → Lingkaran      → IsiJariJari → Luas()
 └─ MenuVolume
     ├─ pilih 1 → Balok           → p, l, t → Volume()
     ├─ pilih 2 → Kubus           → sisi → Volume()
     └─ pilih 3 → PrismaSegiLima  → sisi, t → Volume()
```

## 5. Cara ngejar kalau soalnya diganti (misal jadi "Tabung" atau "Prisma segitiga")

Tambah 1 class, 8 baris, selesai:

```csharp
class Tabung : Bangun
{
    private double tinggi;

    public void IsiTinggi(double t)
    {
        tinggi = t;
    }

    public override double Volume()
    {
        return 3.14 * jariJari * jariJari * tinggi;
    }
}
```
Lalu di menu tambah 1 `else if` + `Console.WriteLine` pilihan barunya.

Rumus cadangan:
- Persegi: `p * l`
- Layang-layang: `(d1 * d2) / 2`
- Lingkaran: `3.14 * r * r`
- Balok: `p * l * t`
- Kubus: `s * s * s`
- Prisma segi lima: `1.72 * s * s * t`
- Tabung: `3.14 * r * r * t`
- Prisma segitiga: `(0.5 * a * tAlas) * tinggi`
- Limas: `(1.0 / 3.0) * luasAlas * tinggi` — hati-hati, `1 / 3` hasilnya 0 karena integer.

## 6. Latihan hafalan (target 25 menit)

1. Ketik ulang class `Bangun` tanpa lihat (private panjang, lebar; protected jariJari; 2 method virtual).
2. Ketik ulang `Persegi` dan `Lingkaran` tanpa lihat.
3. Ketik ulang menu utama (`do-while` + `switch` + `default`).
4. Tambah sendiri class `Tabung`, lalu pasang di menu volume nomor 4.

Kalau 4 langkah ini selesai tanpa buka contekan, Soal 1 aman.
