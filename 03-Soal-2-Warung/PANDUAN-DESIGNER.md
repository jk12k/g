# Soal 2 — Aplikasi Warung Makan (60 poin)

Project: `AplikasiWarung.sln` — 5 form. Buka di Visual Studio, atau bikin project baru lalu copy
file `*.cs` (jangan copy `.csproj` kalau versi VS kamu beda).

Login: **admin / 123** (masuk dashboard) — **user / 123** (cuma lihat paket).

```
FormLogin ──admin──► FormDashboard ──menu──► FormPesanan
   │                    │      └──────────► FormPelanggan
   │                    ├─ Logout ───────► FormLogin
   └──user───► FormPaket└─ Exit ─────────► keluar aplikasi
```

---

## 1. FormLogin (Text: `Login Warung Makan`, ukuran 520×290)

| No | Toolbox | Properties → Name | Text | Location / Size |
|---|---|---|---|---|
| 1 | Label | `lblJudul` | LOGIN WARUNG MAKAN | (80,25) 360×35, Font 16 Bold |
| 2 | Label | `lblUsername` | Username | (80,90) |
| 3 | Label | `lblPassword` | Password | (80,135) |
| 4 | TextBox | `txtUsername` | (kosong) | (180,87) 260×26 |
| 5 | TextBox | `txtPassword` | (kosong), **PasswordChar = \*** | (180,132) 260×26 |
| 6 | CheckBox | `chkShow` | Tampilkan Password | (180,170) |
| 7 | Button | `btnLogin` | Login | (180,215) 120×40, BackColor LightGreen |
| 8 | Button | `btnBatal` | Batal | (320,215) 120×40, BackColor Salmon |

Event yang di-double-click: `btnLogin`, `chkShow`, `btnBatal`. Tambahan: set `AcceptButton = btnLogin`.

```csharp
private void btnLogin_Click(object sender, EventArgs e)
{
    string user = txtUsername.Text;
    string pass = txtPassword.Text;

    // validasi input kosong
    if (user == "" || pass == "")
    {
        MessageBox.Show("Username dan Password tidak boleh kosong!");
        return;
    }

    // validasi username dan password
    if (user == "admin" && pass == "123")
    {
        MessageBox.Show("Login berhasil, selamat datang Admin!");
        FormDashboard dashboard = new FormDashboard();
        dashboard.Show();
        this.Hide();
    }
    else if (user == "user" && pass == "123")
    {
        // user biasa hanya bisa melihat daftar paket
        FormPaket paket = new FormPaket();
        paket.Show();
        this.Hide();
    }
    else
    {
        MessageBox.Show("Username atau Password salah!");
        txtPassword.Clear();
        txtPassword.Focus();
    }
}

private void chkShow_CheckedChanged(object sender, EventArgs e)
{
    if (chkShow.Checked)
    {
        txtPassword.PasswordChar = '\0';
    }
    else
    {
        txtPassword.PasswordChar = '*';
    }
}

private void btnBatal_Click(object sender, EventArgs e)
{
    if (MessageBox.Show("Yakin mau keluar dari aplikasi?", "Konfirmasi",
        MessageBoxButtons.YesNo) == DialogResult.Yes)
    {
        Application.Exit();
    }
}
```

---

## 2. FormDashboard (Text: `Admin Dashboard Warung`, ukuran 700×420)

| No | Toolbox | Name | Text / setelan |
|---|---|---|---|
| 1 | MenuStrip | `menuStrip1` | item di bawah |
| 2 | Label | `lblJudul` | ADMIN DASHBOARD WARUNG, (0,60) 700×35, Font 16 Bold, Center |
| 3 | Label | `lblWelcome` | Selamat datang, Admin, (0,105) 700×28, Center |
| 4 | Label | `lblJam` | 00:00:00, (0,150) 700×45, Font 20 Bold, warna DarkGreen |
| 5 | Label | `lblInfo` | daftar menu (BorderStyle FixedSingle), (75,220) 550×150 |
| 6 | Timer | `timer1` | Interval = 1000 |

Isi MenuStrip (klik menuStrip → ketik, lalu atur `Name` lewat Properties):

| Text | Name |
|---|---|
| Pesanan Paket | `menuPesanan` |
| Kelola Pelanggan | `menuPelanggan` |
| Logout | `menuLogout` |
| Exit | `menuExit` |

Event: `FormDashboard_Load`, `timer1_Tick`, keempat menu (`Click`), dan `FormClosed`.

```csharp
private void FormDashboard_Load(object sender, EventArgs e)
{
    timer1.Enabled = true;
    lblWelcome.Text = "Selamat datang, Admin";
}

private void timer1_Tick(object sender, EventArgs e)
{
    DateTime jamku = DateTime.Now;
    lblJam.Text = jamku.ToString("HH:mm:ss");
}

private void menuPesanan_Click(object sender, EventArgs e)
{
    FormPesanan pesanan = new FormPesanan();
    pesanan.ShowDialog();
}

private void menuPelanggan_Click(object sender, EventArgs e)
{
    FormPelanggan pelanggan = new FormPelanggan();
    pelanggan.ShowDialog();
}

private void menuLogout_Click(object sender, EventArgs e)
{
    if (MessageBox.Show("Yakin mau logout?", "Konfirmasi",
        MessageBoxButtons.YesNo) == DialogResult.Yes)
    {
        FormLogin login = new FormLogin();
        login.Show();
        this.Close();
    }
}

private void menuExit_Click(object sender, EventArgs e)
{
    if (MessageBox.Show("Yakin mau keluar dari aplikasi?", "Konfirmasi",
        MessageBoxButtons.YesNo) == DialogResult.Yes)
    {
        Application.Exit();
    }
}

private void FormDashboard_FormClosed(object sender, FormClosedEventArgs e)
{
    // kalau form ditutup lewat tombol X, aplikasi ikut keluar
    if (e.CloseReason == CloseReason.UserClosing)
    {
        Application.Exit();
    }
}
```

---

## 3. FormPesanan (Text: `Pesanan Paket`, ukuran 700×505)

| No | Toolbox | Name | Text / setelan | Location / Size |
|---|---|---|---|---|
| 1 | Label | `lblJudul` | PESANAN PAKET | (0,15) 700×30, Font 15 Bold |
| 2 | Label | `lblMenu` | isi 3 paket (BorderStyle FixedSingle) | (30,55) 350×70 |
| 3 | Label | `lblPaket` | Paket | (30,145) |
| 4 | ComboBox | `cmbPaket` | DropDownStyle = **DropDownList** | (160,142) 220×28 |
| 5 | Label | `lblHarga` | Harga | (30,185) |
| 6 | TextBox | `txtHarga` | **ReadOnly = True** | (160,182) 220×26 |
| 7 | Label | `lblJumlah` | Jumlah | (30,225) |
| 8 | TextBox | `txtJumlah` | (kosong) | (160,222) 220×26 |
| 9 | Button | `btnHitung` | Hitung | (30,265) 110×40, Khaki |
| 10 | Button | `btnClear` | Clear | (160,265) 110×40, LightGray |
| 11 | Label | `lblTotalTxt` | Total | (30,325) |
| 12 | Label | `lblTotal` | 0 (Font 12 Bold, DarkRed) | (160,322) |
| 13 | Label | `lblBayarTxt` | Bayar | (30,365) |
| 14 | TextBox | `txtBayar` | (kosong) | (160,362) 220×26 |
| 15 | Button | `btnBayar` | Bayar | (30,405) 110×40, LightGreen |
| 16 | Button | `btnTutup` | Tutup | (160,405) 110×40, Salmon |
| 17 | Label | `lblKembaliTxt` | Kembali | (30,465) |
| 18 | Label | `lblKembali` | 0 (Font 12 Bold, DarkGreen) | (160,462) |
| 19 | PictureBox | `pictureBox1` | SizeMode = **Zoom**, BorderStyle FixedSingle | (410,142) 260×245 |

Gambar: klik PictureBox → tanda `>` kecil di kanan atas → *Choose Image* → pilih gambar warung.
(Kalau pakai file `gambar/warung.png` seperti di project ini, kodenya sudah otomatis memuat gambar.)

Event: `FormPesanan_Load`, `cmbPaket_SelectedIndexChanged`, `btnHitung_Click`, `btnBayar_Click`,
`btnClear_Click`, `btnTutup_Click`.

```csharp
private void FormPesanan_Load(object sender, EventArgs e)
{
    // isi combo paket
    cmbPaket.Items.Add("Paket 1");
    cmbPaket.Items.Add("Paket 2");
    cmbPaket.Items.Add("Paket 3");
    cmbPaket.SelectedIndex = 0;
}

private void cmbPaket_SelectedIndexChanged(object sender, EventArgs e)
{
    // harga otomatis mengikuti paket yang dipilih
    if (cmbPaket.Text == "Paket 1")
    {
        txtHarga.Text = "25000";
    }
    else if (cmbPaket.Text == "Paket 2")
    {
        txtHarga.Text = "30000";
    }
    else if (cmbPaket.Text == "Paket 3")
    {
        txtHarga.Text = "35000";
    }
    else
    {
        txtHarga.Text = "0";
    }
}

private void btnHitung_Click(object sender, EventArgs e)
{
    int jumlah, harga, total;

    // validasi jumlah harus angka
    if (int.TryParse(txtJumlah.Text, out jumlah) == false)
    {
        MessageBox.Show("Jumlah paket harus berupa angka!");
        txtJumlah.Focus();
        return;
    }

    // validasi jumlah tidak boleh 0 atau minus
    if (jumlah <= 0)
    {
        MessageBox.Show("Jumlah paket harus lebih dari 0!");
        txtJumlah.Focus();
        return;
    }

    harga = Convert.ToInt32(txtHarga.Text);
    total = harga * jumlah;

    lblTotal.Text = total.ToString();
    lblKembali.Text = "0";
}

private void btnBayar_Click(object sender, EventArgs e)
{
    int total, bayar, kembali;

    if (lblTotal.Text == "0")
    {
        MessageBox.Show("Hitung total pesanan dulu!");
        return;
    }

    // validasi uang bayar harus angka
    if (int.TryParse(txtBayar.Text, out bayar) == false)
    {
        MessageBox.Show("Uang bayar harus berupa angka!");
        txtBayar.Focus();
        return;
    }

    total = Convert.ToInt32(lblTotal.Text);

    // validasi uang bayar kurang
    if (bayar < total)
    {
        MessageBox.Show("Uang bayar kurang dari total pesanan!");
        txtBayar.Focus();
        return;
    }

    kembali = bayar - total;
    lblKembali.Text = kembali.ToString();

    MessageBox.Show("Pesanan sedang diproses");
}
```

---

## 4. FormPelanggan (Text: `Kelola Pelanggan`, ukuran 700×480)

| No | Toolbox | Name | Text / setelan | Location / Size |
|---|---|---|---|---|
| 1 | Label | `lblJudul` | KELOLA PELANGGAN | (0,15) 700×30, Font 15 Bold |
| 2 | Label | `lblNama` | Nama | (30,65) |
| 3 | TextBox | `txtNama` | | (150,62) 250×26 |
| 4 | Label | `lblHp` | No. HP | (30,105) |
| 5 | TextBox | `txtHp` | | (150,102) 250×26 |
| 6 | Label | `lblAlamat` | Alamat | (30,145) |
| 7 | TextBox | `txtAlamat` | **Multiline = True** | (150,142) 250×60 |
| 8 | Label | `lblDaftar` | Tanggal Daftar | (30,225) |
| 9 | DateTimePicker | `dtmDaftar` | | (150,220) 250×26 |
| 10 | Button | `btnSimpan` | Simpan | (30,270) 120×40, LightGreen |
| 11 | Button | `btnHapus` | Hapus | (170,270) 120×40, Khaki |
| 12 | Button | `btnClear` | Clear | (310,270) 120×40, LightGray |
| 13 | Button | `btnTutup` | Tutup | (550,270) 120×40, Salmon |
| 14 | ListBox | `lstPelanggan` | | (30,330) 640×124 |

```csharp
private void btnSimpan_Click(object sender, EventArgs e)
{
    // validasi data tidak boleh kosong
    if (txtNama.Text == "" || txtHp.Text == "" || txtAlamat.Text == "")
    {
        MessageBox.Show("Nama, No. HP dan Alamat harus diisi!");
        return;
    }

    // validasi nomor hp harus angka
    int cek;

    if (int.TryParse(txtHp.Text, out cek) == false)
    {
        MessageBox.Show("No. HP harus berupa angka!");
        txtHp.Focus();
        return;
    }

    // validasi panjang nomor hp
    if (txtHp.Text.Length < 10)
    {
        MessageBox.Show("No. HP minimal 10 angka!");
        txtHp.Focus();
        return;
    }

    lstPelanggan.Items.Add(txtNama.Text + " | " + txtHp.Text + " | " +
        txtAlamat.Text + " | " + dtmDaftar.Text);

    MessageBox.Show("Data pelanggan berhasil disimpan");
    Clear();
}

void Clear()
{
    txtNama.Text = "";
    txtHp.Text = "";
    txtAlamat.Text = "";
    txtNama.Focus();
}
```

---

## 5. FormPaket (Text: `Daftar Paket`, ukuran 560×380) — halaman user

| No | Toolbox | Name | Text | Location / Size |
|---|---|---|---|---|
| 1 | Label | `lblJudul` | DAFTAR PAKET WARUNG | (0,20) 560×30, Font 15 Bold |
| 2 | Label | `lblInfo` | Halaman user, hanya bisa melihat daftar paket. | (30,60) 500×25 |
| 3 | ListBox | `lstPaket` | (kosong) | (30,95) 500×204 |
| 4 | Button | `btnTutup` | Tutup | (410,320) 120×40, Salmon |

```csharp
private void FormPaket_Load(object sender, EventArgs e)
{
    lstPaket.Items.Add("Paket 1 : Gurame Bakar/Goreng, sayur asam, esteh manis.  Rp 25.000");
    lstPaket.Items.Add("Paket 2 : Bebek Bakar/Goreng, sayur asam, esteh manis.  Rp 30.000");
    lstPaket.Items.Add("Paket 3 : Ayam Bakar/Goreng, sayur asam, esteh manis.  Rp 35.000");
}
```

---

## 6. Urutan kerja 60 menit di ujian

1. **New Project** → *Windows Forms App (.NET Framework / .NET)* → nama `AplikasiWarung` (2 menit).
2. Form1 di-rename jadi **FormLogin** (klik kanan `Form1.cs` → Rename) (2 menit).
3. Taruh kontrol FormLogin sesuai tabel, rename `Name` satu per satu, lalu double-click tiap
   tombol untuk bikin event (8 menit). **Rename dulu, baru bikin event** — kalau kebalik, nama
   handler ikut nama lama dan bikin bingung.
4. Project → Add → Form (Windows Forms) → tiga kali: `FormDashboard`, `FormPesanan`,
   `FormPelanggan`, `FormPaket` (5 menit).
5. FormDashboard: MenuStrip + 4 item + timer + kode menu (10 menit).
6. FormPesanan: combo paket, hitung, bayar, kembali, gambar (15 menit).
7. FormPelanggan: validasi + listbox (10 menit).
8. Tes alur: login salah → login benar → buka pesanan → bayar → kembali → logout → exit (8 menit).

## 7. Jawaban kalau guru tanya "mana validasinya?"

Sebutkan 6 ini:
1. FormLogin: username/password kosong.
2. FormLogin: username/password salah.
3. FormPesanan: jumlah bukan angka.
4. FormPesanan: jumlah ≤ 0.
5. FormPesanan: uang bayar kurang dari total.
6. FormPelanggan: data kosong, no HP bukan angka, no HP kurang dari 10 digit.
