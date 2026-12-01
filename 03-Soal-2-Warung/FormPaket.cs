using System;
using System.Windows.Forms;

namespace WarungMakan
{
    public partial class FormPaket : Form
    {
        public FormPaket()
        {
            InitializeComponent();
        }

        private void FormPaket_Load(object sender, EventArgs e)
        {
            lstPaket.Items.Add("Paket 1 : Gurame Bakar/Goreng, sayur asam, esteh manis.  Rp 25.000");
            lstPaket.Items.Add("Paket 2 : Bebek Bakar/Goreng, sayur asam, esteh manis.  Rp 30.000");
            lstPaket.Items.Add("Paket 3 : Ayam Bakar/Goreng, sayur asam, esteh manis.  Rp 35.000");
        }

        private void btnTutup_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
