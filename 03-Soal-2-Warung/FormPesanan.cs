using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WarungMakan
{
    public partial class FormPesanan : Form
    {
        public FormPesanan()
        {
            InitializeComponent();
        }

        private void FormPesanan_Load(object sender, EventArgs e)
        {
            // isi combo paket
            cmbPaket.Items.Add("Paket 1");
            cmbPaket.Items.Add("Paket 2");
            cmbPaket.Items.Add("Paket 3");
            cmbPaket.SelectedIndex = 0;

            // tampilkan gambar warung
            string file = Path.Combine(Application.StartupPath, "gambar", "warung.png");
            if (File.Exists(file))
            {
                pictureBox1.Image = Image.FromFile(file);
            }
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

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtJumlah.Text = "";
            txtBayar.Text = "";
            lblTotal.Text = "0";
            lblKembali.Text = "0";
            cmbPaket.SelectedIndex = 0;
        }

        private void btnTutup_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
