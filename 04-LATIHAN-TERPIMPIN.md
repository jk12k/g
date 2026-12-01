# 04 — LATIHAN TERPIMPIN (biar hafal jari, bukan cuma paham)

Aturan: **tutup contekan dulu**, kerjakan, baru bandingkan. Target total 60 menit.

---

## Latihan 1 — Console: input & output (5 menit)

Buat program: minta Nama dan Umur, lalu tampilkan `Halo Budi, umur kamu 17 tahun`.

<details>
<summary>Kunci</summary>

```csharp
using System;

namespace Latihan1
{
    class Program
    {
        static void Main(string[] args)
        {
            string nama;
            int umur;

            Console.Write("Masukan Nama : ");
            nama = Console.ReadLine();

            Console.Write("Masukan Umur : ");
            umur = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Halo " + nama + ", umur kamu " + umur + " tahun");
            Console.ReadLine();
        }
    }
}
```
</details>

---

## Latihan 2 — Percabangan: nilai huruf (7 menit)

Input nilai 0–100, output huruf: ≥85 A, ≥70 B, ≥60 C, sisanya D. Validasi kalau di luar 0–100.

<details>
<summary>Kunci</summary>

```csharp
int nilai;

Console.Write("Masukan Nilai : ");
nilai = Convert.ToInt32(Console.ReadLine());

if (nilai < 0 || nilai > 100)
{
    Console.WriteLine("Nilai harus 0 - 100");
}
else if (nilai >= 85)
{
    Console.WriteLine("Nilai Huruf : A");
}
else if (nilai >= 70)
{
    Console.WriteLine("Nilai Huruf : B");
}
else if (nilai >= 60)
{
    Console.WriteLine("Nilai Huruf : C");
}
else
{
    Console.WriteLine("Nilai Huruf : D");
}
```
</details>

---

## Latihan 3 — Switch: menu 3 pilihan (5 menit)

Menu 1 Luas Persegi, 2 Luas Lingkaran, 3 Keluar. Pilihan lain → "Pilihan tidak tersedia".

<details>
<summary>Kunci</summary>

```csharp
Console.WriteLine("1. Luas Persegi");
Console.WriteLine("2. Luas Lingkaran");
Console.WriteLine("3. Keluar");
Console.Write("Masukan pilihan anda : ");

int pilih = Convert.ToInt32(Console.ReadLine());

switch (pilih)
{
    case 1:
        Console.WriteLine("Luas = " + (10 * 5));
        break;
    case 2:
        Console.WriteLine("Luas = " + (3.14 * 7 * 7));
        break;
    case 3:
        Console.WriteLine("Keluar...");
        break;
    default:
        Console.WriteLine("Pilihan tidak tersedia");
        break;
}
```
</details>

---

## Latihan 4 — Looping: ganjil & faktorial (8 menit)

a) Jumlahkan bilangan ganjil 1–100. b) Faktorial dari input user.

<details>
<summary>Kunci</summary>

```csharp
// a. jumlah bilangan ganjil 1 - 100
int jumlah = 0;

for (int i = 1; i <= 100; i++)
{
    if (i % 2 != 0)
    {
        jumlah = jumlah + i;
    }
}
Console.WriteLine("Jumlah ganjil 1-100 = " + jumlah);   // 2500
```
```csharp
// b. faktorial
int n = Convert.ToInt32(Console.ReadLine());
int faktorial = 1;

for (int i = 1; i <= n; i++)
{
    faktorial = faktorial * i;
}
Console.WriteLine("Faktorial = " + faktorial);          // 5 -> 120
```
</details>

---

## Latihan 5 — Method: static, return, parameter (7 menit)

Buat `static int HitungLuas(int panjang, int lebar)` dan panggil dari `Main` dua kali
(10×5 dan 7×3).

<details>
<summary>Kunci</summary>

```csharp
class Program
{
    static int HitungLuas(int panjang, int lebar)
    {
        return panjang * lebar;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Luas 1 = " + HitungLuas(10, 5));
        Console.WriteLine("Luas 2 = " + HitungLuas(7, 3));
        Console.ReadLine();
    }
}
```
</details>

---

## Latihan 6 — Class + enkapsulasi (10 menit)

Class `Mahasiswa` dengan `private string nama`, `private int nilai`, method `IsiData()`,
`TampilkanData()`, dan `CekKelulusan()` (lulus kalau nilai ≥ 75).

<details>
<summary>Kunci</summary>

```csharp
class Mahasiswa
{
    private string nama;
    private int nilai;

    public void IsiData()
    {
        Console.Write("Nama  : ");
        nama = Console.ReadLine();
        Console.Write("Nilai : ");
        nilai = Convert.ToInt32(Console.ReadLine());
    }

    public void TampilkanData()
    {
        Console.WriteLine("Nama  : " + nama);
        Console.WriteLine("Nilai : " + nilai);
        Console.WriteLine("Status: " + CekKelulusan());
    }

    public string CekKelulusan()
    {
        if (nilai >= 75)
        {
            return "Lulus";
        }
        else
        {
            return "Tidak Lulus";
        }
    }
}
```
</details>

---

## Latihan 7 — Inheritance + polimorfisme (10 menit)

Class `Hewan` punya `public virtual void Suara()`, class `Kucing` dan `Anjing` override.
Panggil lewat variabel `Hewan`.

<details>
<summary>Kunci</summary>

```csharp
class Hewan
{
    public virtual void Suara()
    {
        Console.WriteLine("Hewan bersuara...");
    }
}

class Kucing : Hewan
{
    public override void Suara()
    {
        Console.WriteLine("Meong");
    }
}

class Anjing : Hewan
{
    public override void Suara()
    {
        Console.WriteLine("Guk guk");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Hewan h;

        h = new Kucing();
        h.Suara();

        h = new Anjing();
        h.Suara();

        Console.ReadLine();
    }
}
```
</details>

---

## Latihan 8 — WinForms tanpa lihat (15 menit)

Bikin form baru dengan 1 TextBox (`txtNama`), 1 Label (`lblHasil`), 1 Button (`btnProses`).
Klik tombol → kalau kosong `MessageBox` "Nama tidak boleh kosong!", kalau ada isi →
`lblHasil.Text = "Halo " + txtNama.Text`.

<details>
<summary>Kunci</summary>

```csharp
private void btnProses_Click(object sender, EventArgs e)
{
    if (txtNama.Text == "")
    {
        MessageBox.Show("Nama tidak boleh kosong!");
        txtNama.Focus();
        return;
    }

    lblHasil.Text = "Halo " + txtNama.Text;
}
```
Lalu tes sendiri: kosongkan textbox → klik, isi → klik. Dua-duanya harus benar.
</details>

---

## Skor

| Benar | Status |
|---|---|
| 8/8 tanpa buka kunci | siap ujian |
| 6–7 | ulang yang salah besok pagi |
| ≤5 | ulang Jam 2 dan Jam 3 di `README.md` |
