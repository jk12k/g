using System;
using System.Windows.Forms;

namespace WarungMakan
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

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
            // checkbox untuk menampilkan / menyembunyikan password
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
    }
}
