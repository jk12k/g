using System;
using System.Windows.Forms;

namespace WarungMakan
{
    public partial class FormDashboard : Form
    {
        public FormDashboard()
        {
            InitializeComponent();
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            // jalankan timer untuk menampilkan jam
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
    }
}
