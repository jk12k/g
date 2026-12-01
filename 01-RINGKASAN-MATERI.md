# 01 — RINGKASAN MATERI (Pertemuan 1–7 + PBO)

Semua contoh ditulis pakai gaya guru (lihat `00-GAYA-KODE-GURU.md`).

---

## A. Variabel, Tipe Data, Konstanta, Operator (Pertemuan 3)

```csharp
int umur = 17;
double harga = 25000.5;
string nama = "Budi";
bool lulus = true;
const double PHI = 3.14;      // konstanta: nilainya tidak bisa diubah
```

Konversi:
```csharp
int nilai = Convert.ToInt32(Console.ReadLine());
double angka = Convert.ToDouble(Console.ReadLine());
string teks = angka.ToString();
```
Kalau input bisa salah (huruf), pakai `TryParse`:
```csharp
int nilai;
if (int.TryParse(Console.ReadLine(), out nilai) == false)
{
    Console.WriteLine("Input harus angka");
}
```

Operator: `+ - * / %` (aritmatika), `= += -=` (penugasan), `< <= > >= == !=`
(perbandingan), `&& || !` (logika), `& | ^` (bitwise), `? :` (ternary).

Contoh soal UAS yang sering muncul: 12 DAN 15 pakai bitwise.
`12 & 15 = 12`, `12 | 15 = 15`, `12 ^ 15 = 3`.

---

## B. Percabangan (Pertemuan 4)

```csharp
if (nilai >= 75)
{
    Console.WriteLine("Lulus");
}
else if (nilai >= 60)
{
    Console.WriteLine("Remedial");
}
else
{
    Console.WriteLine("Tidak lulus");
}
```

```csharp
switch (pilihan)
{
    case 1:
        Console.WriteLine("Menu satu");
        break;
    case 2:
        Console.WriteLine("Menu dua");
        break;
    default:
        Console.WriteLine("Pilihan tidak ada");
        break;
}
```
Ingat: `break` wajib, kalau tidak dia "jatuh" ke case bawahnya.
Tugas pertemuan 4: bilangan ganjil/genap dengan batas awal–akhir, deret aritmatika &
geometri, bilangan prima.

---

## C. Perulangan (Pertemuan 5)

```csharp
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine(i);
}

int i = 1;
while (i <= 10)
{
    Console.WriteLine(i);
    i++;
}

int j = 1;
do
{
    Console.WriteLine(j);
    j++;
} while (j <= 10);

foreach (char c in "Budi")
{
    Console.WriteLine(c);
}
```
Pola akumulator (faktorial / total belanja):
```csharp
int faktorial = 1;
for (int i = 1; i <= 5; i++)
{
    faktorial = faktorial * i;
}
```

---

## D. Method (Pertemuan 6)

| Jenis | Contoh |
|---|---|
| void tanpa parameter | `void TampilkanPesan() { ... }` |
| dengan parameter | `void TampilkanNama(string nama) { ... }` |
| dengan nilai balik | `int HitungLuas(int p, int l) { return p * l; }` |
| static | `static void Main()` — dipanggil tanpa objek |
| non-static | dipanggil lewat objek: `siswa1.TampilkanNama()` |
| overloading | nama sama, parameter beda |
| ref | `void Tambah(ref int x)` — nilai asli ikut berubah |
| out | `void Hitung(out int luas)` — mengembalikan >1 nilai |
| params | `int Total(params int[] angka)` |
| rekursi | method memanggil dirinya sendiri (faktorial) |

Contoh lengkap (dipakai di Soal 1 juga):
```csharp
class Kalkulator
{
    public int HitungLuas(int panjang, int lebar)
    {
        return panjang * lebar;
    }

    public int HitungLuas(int sisi)
    {
        return sisi * sisi;
    }
}
```

---

## E. PBO: Class, Objek, Atribut, Method (Materi 1)

```csharp
class Mahasiswa
{
    public string nama;      // atribut
    public int nilai;        // atribut

    public void TampilkanData()   // method
    {
        Console.WriteLine("Nama: " + nama);
        Console.WriteLine("Nilai: " + nilai);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Mahasiswa m = new Mahasiswa();   // objek
        m.nama = "Budi";
        m.nilai = 80;
        m.TampilkanData();
        Console.ReadLine();
    }
}
```
Istilah yang sering ditanya lisan:
- **Class** = cetakan/blueprint.
- **Objek** = hasil cetakan (`new`).
- **Atribut** = data yang melekat.
- **Method** = perilaku/tindakan objek.
- **Inheritance** = class anak mewarisi class induk (`class Anak : Induk`).
- **Polimorfisme** = 1 method, banyak bentuk (`virtual` di induk, `override` di anak).

---

## F. Enkapsulasi (Pertemuan 7)

| Access | Siapa yang boleh akses |
|---|---|
| `public` | semua class |
| `private` | hanya class itu sendiri (anak pun tidak) |
| `protected` | class itu + class turunannya |
| `internal` | semua class dalam 1 project/assembly |
| `protected internal` | turunan + dalam 1 assembly |

```csharp
class PersegiPanjang
{
    private double panjang;      // disembunyikan
    private double lebar;

    public void InputData()
    {
        Console.WriteLine("Input data panjang: ");
        panjang = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Input data lebar: ");
        lebar = Convert.ToDouble(Console.ReadLine());
    }

    public void TampilkanHasil()
    {
        Console.WriteLine("Luas: {0}", panjang * lebar);
    }
}
```
Kalau dari `Main` kamu tulis `r.panjang = 5;` → **error**, karena private. Itulah gunanya enkapsulasi.

Turunan class bisa akses `protected`, tidak bisa akses `private`:
```csharp
class Lingkaran : Bangun
{
    public override double Luas()
    {
        return 3.14 * jariJari * jariJari;   // jariJari = protected, boleh
    }
}
```

---

## G. WinForms (Pertemuan 1–5 GUI)

### Kontrol & prefix nama

| Toolbox | Prefix | Kegunaan | Properti penting |
|---|---|---|---|
| Label | `lbl` | teks judul / output | `Text`, `Font`, `AutoSize` |
| TextBox | `txt` | input teks/angka | `Text`, `PasswordChar`, `ReadOnly`, `Multiline` |
| Button | `btn` | tombol perintah | `Text`, `BackColor` |
| CheckBox | `chk` | pilih banyak | `Checked`, `Text` |
| RadioButton | `rbt` | pilih satu | `Checked` |
| ComboBox | `cmb` | pilih dari daftar | `Items`, `Text`, `SelectedIndex`, `DropDownStyle` |
| ListBox | `lst` | tampil daftar | `Items`, `SelectedIndex` |
| DateTimePicker | `dtm` | pilih tanggal | `Value`, `Text`, `Format` |
| Timer | `timer1` | waktu berjalan | `Interval`, `Enabled`, event `Tick` |
| PictureBox | `pictureBox1` | gambar | `Image`, `SizeMode` |
| MenuStrip | `menuStrip1` | menu atas | item `ToolStripMenuItem` |
| Form | `Form1` | halaman | `Text`, `StartPosition` |

### Event yang sering dipakai

| Kejadian | Nama event | Contoh isi |
|---|---|---|
| tombol diklik | `btnSubmit_Click` | ambil `txt.Text`, tampilkan `MessageBox` |
| form pertama dibuka | `Form1_Load` | isi combo, aktifkan timer |
| combo diganti | `cmb_SelectedIndexChanged` | ubah harga/huruf |
| tekan Enter di textbox | `txt_KeyDown` + `e.KeyCode == Keys.Enter` | tambah ke listbox |
| timer jalan | `timer1_Tick` | `label5.Text = jamku.Hour.ToString();` |

### Pola wajib WinForms

```csharp
// isi combo saat form dibuka
private void Form1_Load(object sender, EventArgs e)
{
    comboBox1.Items.Add("TEBAL");
    comboBox1.Items.Add("MIRING");
    timer1.Enabled = true;
}

// validasi + output
private void btnSubmit_Click(object sender, EventArgs e)
{
    if (txtNama.Text == "")
    {
        MessageBox.Show("Nama tidak boleh kosong!");
        return;
    }

    MessageBox.Show("Halo " + txtNama.Text);
}

// pindah form
FormDashboard dashboard = new FormDashboard();
dashboard.Show();
this.Hide();
```

### Timer (Pertemuan 4)
```csharp
private void Form1_Load(object sender, EventArgs e)
{
    timer1.Enabled = true;
}

private void timer1_Tick(object sender, EventArgs e)
{
    DateTime jamku = DateTime.Now;
    label5.Text = jamku.Hour.ToString();
    label6.Text = jamku.Minute.ToString();
    label7.Text = jamku.Second.ToString();
}
```

### WebBrowser (Pertemuan 5)
```csharp
private void btnSeach_Click(object sender, EventArgs e)
{
    webBrowser1.Navigate(txtUrl.Text);
}
```

### DateTimePicker (Pertemuan 5)
```csharp
MessageBox.Show("Tanggal masuk: " + dtmMasuk.Text);
```

---

## H. Yang paling sering keluar di soal (dari materi)

1. Console + menu + validasi pilihan (Soal 1).
2. Class + private/protected + inheritance + `virtual`/`override` (Soal 1).
3. Hitung luas/volume (Soal 1).
4. WinForms: login → dashboard → form lain (Soal 2).
5. Validasi input kosong / angka / uang kurang (Soal 2).
6. Hitung total & kembalian (Soal 2).
7. MenuStrip + pindah form + logout/exit (Soal 2).
