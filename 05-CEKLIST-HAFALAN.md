# 05 — CEKLIST & SNIPPET HAFALAN (baca di jam terakhir)

## A. 10 snippet yang harus bisa ditulis tanpa mikir

**1. Kerangka console**
```csharp
using System;

namespace NamaProject
{
    class Program
    {
        static void Main(string[] args)
        {
            // isi
            Console.ReadLine();
        }
    }
}
```

**2. Input angka aman**
```csharp
int nilai;
if (int.TryParse(Console.ReadLine(), out nilai) == false)
{
    Console.WriteLine("Input harus angka");
}
```

**3. Menu berulang**
```csharp
int pilihan = 0;
do
{
    Console.Clear();
    Console.WriteLine("1. Menu satu");
    Console.WriteLine("2. Menu dua");
    Console.WriteLine("3. Keluar");
    Console.Write("Masukan Pilihan Anda : ");
    pilihan = Convert.ToInt32(Console.ReadLine());

    switch (pilihan)
    {
        case 1:
            Console.WriteLine("satu");
            break;
        case 2:
            Console.WriteLine("dua");
            break;
        case 3:
            Console.WriteLine("Terima kasih...");
            break;
        default:
            Console.WriteLine("Pilihan tidak tersedia");
            break;
    }
    Console.ReadLine();
} while (pilihan != 3);
```

**4. Class + enkapsulasi**
```csharp
class Bangun
{
    private double panjang;
    protected double jariJari;

    public void IsiPanjang(double p)
    {
        panjang = p;
    }

    public double AmbilPanjang()
    {
        return panjang;
    }
}
```

**5. Inheritance + polimorfisme**
```csharp
class Induk
{
    public virtual double Luas()
    {
        return 0;
    }
}

class Anak : Induk
{
    public override double Luas()
    {
        return 10 * 5;
    }
}
```

**6. Objek + panggil method**
```csharp
Bangun b = new Anak();
Console.WriteLine(b.Luas());
```

**7. MessageBox + validasi**
```csharp
if (txtNama.Text == "")
{
    MessageBox.Show("Nama tidak boleh kosong!");
    txtNama.Focus();
    return;
}
```

**8. Pindah form**
```csharp
FormDashboard dashboard = new FormDashboard();
dashboard.Show();
this.Hide();
```

**9. Hitung total & kembali**
```csharp
int total = harga * jumlah;
int kembali = bayar - total;

lblTotal.Text = total.ToString();
lblKembali.Text = kembali.ToString();
```

**10. Isi combo + ambil pilihan**
```csharp
cmbPaket.Items.Add("Paket 1");
cmbPaket.Items.Add("Paket 2");
cmbPaket.SelectedIndex = 0;

if (cmbPaket.Text == "Paket 1")
{
    txtHarga.Text = "25000";
}
```

---

## B. Checklist 5 menit sebelum mulai ujian

- [ ] Visual Studio kebuka, tidak ada update yang nyangkut.
- [ ] Tahu mau bikin project jenis apa: **Console App** (Soal 1) dan **Windows Forms App** (Soal 2).
- [ ] Tahu cara rename form: klik kanan file `Form1.cs` → Rename → `FormLogin`.
- [ ] Tahu cara rename kontrol: klik kontrol → jendela Properties → baris `(Name)`.
- [ ] Tahu cara bikin event: double-click kontrol (untuk Click/Load) atau tab ⚡ (petir) untuk event lain.
- [ ] Tahu cara nambah form: Project → Add → Form (Windows Forms).
- [ ] Tahu cara nambah class (kalau disuruh pisah file): Project → Add → Class.
- [ ] Tahu tombol Run: **F5** (kalau error, baca pesan di Error List, biasanya kurang `;` atau salah kurung).
- [ ] Simpan di folder yang kamu ingat, nama file ada NIM/nama kamu.

## C. Kesalahan yang paling sering bikin nilai minus

| Kesalahan | Akibat | Perbaikan |
|---|---|---|
| Rename kontrol setelah bikin event | handler pakai nama lama, bingung | rename dulu, event belakangan |
| Lupa `break` di `switch` | case tembus ke bawah | tambah `break;` |
| `Convert.ToInt32` untuk input kosong | program crash (FormatException) | pakai `TryParse` |
| Bagi integer untuk pecahan (`1/3`) | hasil 0 | pakai `1.0 / 3.0` |
| `private` lalu diakses dari `Main` | error CS0122 | tambah method `Isi...`/`Ambil...` |
| Lupa `override` di class anak | polimorfisme tidak jalan | `public override double Luas()` |
| Lupa `virtual` di class induk | error saat override | `public virtual double Luas()` |
| Timer lupa `timer1.Enabled = true;` | jam tidak jalan | aktifkan di `Form_Load` |
| Tutup form pakai `this.Hide()` terus form induk hilang semua | aplikasi tidak bisa dibuka lagi | `Show()` form baru dulu, baru `this.Hide()` |
| Login pakai `this.Close()` sebelum `Show()` | aplikasi langsung mati | urutan: `Show()` lalu `Hide()`/`Close()` |

## D. Pertanyaan lisan yang mungkin ditanya (siapkan jawaban 1 kalimat)

1. **Apa itu enkapsulasi?** Membungkus data dengan cara membuat variabel `private`, lalu
   mengaksesnya lewat method `public`.
2. **Bedanya `private` dan `protected`?** `private` hanya untuk class itu sendiri; `protected`
   boleh juga dipakai class turunannya.
3. **Apa itu inheritance?** Class anak mewarisi atribut dan method class induk, ditulis `: Induk`.
4. **Apa itu polimorfisme?** Satu method punya banyak bentuk; induk pakai `virtual`, anak pakai
   `override`, dan yang jalan tergantung objeknya.
5. **Kenapa pakai `virtual`?** Supaya method bisa ditimpa (override) oleh class turunan.
6. **Bedanya method `void` dan yang pakai `return`?** `void` tidak mengembalikan nilai.
7. **Kenapa validasi pakai `TryParse`?** Supaya program tidak error kalau user memasukkan huruf.
8. **Apa fungsi `this.Hide()`?** Menyembunyikan form sekarang tanpa menutupnya.
9. **Apa bedanya CheckBox dan RadioButton?** CheckBox bisa pilih banyak, RadioButton hanya satu.
10. **Apa fungsi Timer?** Menjalankan kode berulang setiap interval tertentu (misal jam digital).

## E. Kalau waktu ujian mepet (prioritas)

**Soal 1 (40 poin) — jangan sampai kosong:**
1. Class induk + 2 private + 1 protected + `virtual Luas()`/`Volume()` → sudah dapat poin enkapsulasi.
2. Dua class turunan → poin inheritance.
3. Menu `do-while` + `switch` + `default` → poin validasi.
4. Satu perhitungan benar → poin output.

**Soal 2 (60 poin) — yang dinilai jalan, bukan cantik:**
1. Login + validasi + pindah form → paling banyak poin.
2. Dashboard + MenuStrip 4 item.
3. Pesanan: total + bayar + kembali.
4. Pelanggan: simpan + listbox.
5. Gambar & hiasan **terakhir**, kalau waktu masih ada.
