# 00 — GAYA KODE GURU (wajib dibaca dulu)

Semua aturan di bawah **bukan tebakan**. Ini hasil baca file yang kamu kirim: slide latihan,
`Konversi_Suhu`, modul method, dan PDF enkapsulasi.

---

## 1. Bentuk penulisan (format)

| Hal | Gaya guru | Contoh di materi |
|---|---|---|
| Kurung kurawal | **turun baris** (Allman) | `private void btnSubmit_Click(...)` lalu `{` di baris bawah |
| Indentasi | 4 spasi | semua contoh |
| Pemisah pernyataan | `;` di akhir, satu pernyataan satu baris | — |
| Baris kosong | jarang, kadang dipakai pemisah logis | `Konversi_Suhu` |
| File | 1 file `Program.cs` isi banyak class (console) | PDF enkapsulasi: `class PersegiPanjang` + `class Program` satu file |

## 2. Penamaan

| Yang dinamai | Aturannya | Bukti |
|---|---|---|
| Class | PascalCase, bahasa Indonesia/Inggris campur | `PersegiPanjang`, `Form1` |
| Method wajib soal | PascalCase | `Luas()`, `Volume()`, `TampilkanData()`, `InputData()` |
| Method bantuan | camelCase / pakai underscore, **tidak konsisten** | `isiCombo()`, `koreksi_jenis_huruf()`, `convertc_c()`, `Clear()` |
| Field/variabel | camelCase, sering 1 huruf | `panjang`, `lebar`, `hitung`, `a, b, c`, `g` |
| Object | huruf pendek | `PersegiPanjang r = new PersegiPanjang();` |
| Kontrol | prefix tipe | `txtNis`, `lblOutNama`, `btnSubmit`, `cmbJenis_Huruf`, `chkPaket1`, `rbtAmco`, `dtmMasuk`, `lstOutput` |
| Event handler | `namaKontrol_Event` | `btnSubmit_Click`, `comboBox1_SelectedIndexChanged`, `textBox1_KeyDown`, `timer1_Tick`, `Form1_Load` |

Catatan: di `Konversi_Suhu` beliau kadang **tidak** rename kontrol (`textBox1`, `comboBox1`,
`button1`, `button2`). Jadi dua-duanya sah — tapi kalau bisa, pakai prefix biar rapi.

## 3. Bahasa & gaya penulisan kode (INI YANG BIKIN KODE KELIHATAN "BUKAN AI")

**a. Gabung teks pakai `+`, bukan interpolasi `$""`**
```csharp
MessageBox.Show("Anda tidak memilih" + paket+ " dan minuman " +minuman);
```
Boleh juga gaya `{0}` seperti di PDF:
```csharp
Console.WriteLine("Panjang: {0}", panjang);
Console.WriteLine("Luas: {0}", LuasPersegiPanjang());
```

**b. Konversi pakai `Convert`, validasi pakai `TryParse`**
```csharp
panjang = Convert.ToDouble(Console.ReadLine());
```
```csharp
if (double.TryParse(textBox1.Text, out g))
{
    ...
}
```

**c. Enkapsulasi pakai field `private` + method `Isi...` / `Ambil...` / `InputData()`**
Guru **tidak pakai** `{ get; set; }`. Beliau pakai method:
```csharp
class PersegiPanjang
{
    private double panjang;
    private double lebar;

    public void InputData()
    {
        Console.WriteLine("Input data panjang: ");
        panjang = Convert.ToDouble(Console.ReadLine());
    }

    public void TampilkanHasil()
    {
        Console.WriteLine("Luas: {0}", LuasPersegiPanjang());
    }
}
```

**d. Komentar penanda nomor** — dipakai buat menandai cabang menu:
```csharp
if (b == "Celcius" && c == "Celcius")//1
{
    convertc_c();
}
else if (b == "Celcius" && c == "Reamur")//2
```
Dan komentar penutup class:
```csharp
}//akhir class PersegiPanjang
```
Serta komentar santai: `// Silahkan dilanjutkan gezzz !!`, `// eyyy,,,, Lanjutin Sendiri`

**e. Pola menu console** (dari `Konversi_Suhu` + PDF): `Console.Clear()` → tulis judul → tulis
pilihan → `Console.ReadLine()` di akhir biar berhenti.

**f. Pola WinForms** (dari slide checkbox/textbox/combobox):
```csharp
private void btnSubmit_Click(object sender, EventArgs e)
{
    lblOutNis.Text = txtNis.Text;
    lblOutNama.Text = txtNama.Text;
    Clear();
}

private void btnClear_Click(object sender, EventArgs e)
{
    Clear();
}

void Clear()
{
    txtNis.Text = "";
    txtNama.Clear();
}
```

## 4. Yang HARUS kamu hindari (biar tidak kelihatan hasil AI)

| Jangan | Pakai ini |
|---|---|
| `$"Total: {total}"` | `"Total: " + total` |
| `var x = ...` | `int x = ...` / `double x = ...` |
| `int.TryParse(s, out int n)` | `int n;` dulu, lalu `int.TryParse(s, out n)` |
| `string.IsNullOrEmpty(txt.Text)` | `txt.Text == ""` |
| `if (!ok) return;` gaya guard clause berlapis | `if (...) { ... } else { ... }` |
| `switch` expression `=>` | `if / else if / else` atau `switch` + `case` + `break` |
| `List<T>`, LINQ, `foreach` berat | array/listbox biasa, `for`, `while` |
| Nama Inggris keren (`CalculateArea`, `_isValid`) | `HitungLuas`, `Luas()`, `cek` |
| `/// <summary>` XML doc | `// komentar biasa` |
| Method dipisah 1 file per class | semua class dalam 1 file (console) |

## 5. Tes 30 detik: kode ini "guru" atau "AI"?

Baca kode kamu, lalu cek:
1. Ada `$"` ? → ubah.
2. Ada `var` ? → ubah jadi tipe asli.
3. Ada `{ get; set; }` ? → ubah jadi field private + method Isi/Ambil.
4. Kurung kurawal nempel di kanan? → pindah ke baris baru.
5. Ada komentar `//1`, `//2` di percabangan? → belum, tambahkan.
6. Nama variabelnya bahasa Inggris? → ganti Indonesia.
7. Ada `try/catch` bertebaran? → guru pakai `TryParse` saja.

Kalau 7 poin itu beres, kode kamu akan terlihat satu gaya dengan materi yang beliau ajar.
