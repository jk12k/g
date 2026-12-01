using System;
using System.Windows.Forms;

namespace WarungMakan
{
    public partial class FormPelanggan : Form
    {
        public FormPelanggan()
        {
            InitializeComponent();
        }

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

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (lstPelanggan.SelectedIndex == -1)
            {
                MessageBox.Show("Pilih dulu data pelanggan yang mau dihapus!");
                return;
            }

            lstPelanggan.Items.RemoveAt(lstPelanggan.SelectedIndex);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void btnTutup_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        void Clear()
        {
            txtNama.Text = "";
            txtHp.Text = "";
            txtAlamat.Text = "";
            txtNama.Focus();
        }
    }
}
