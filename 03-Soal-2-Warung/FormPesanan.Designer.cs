namespace WarungMakan
{
    partial class FormPesanan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblMenu = new System.Windows.Forms.Label();
            this.lblPaket = new System.Windows.Forms.Label();
            this.cmbPaket = new System.Windows.Forms.ComboBox();
            this.lblHarga = new System.Windows.Forms.Label();
            this.txtHarga = new System.Windows.Forms.TextBox();
            this.lblJumlah = new System.Windows.Forms.Label();
            this.txtJumlah = new System.Windows.Forms.TextBox();
            this.btnHitung = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblTotalTxt = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblBayarTxt = new System.Windows.Forms.Label();
            this.txtBayar = new System.Windows.Forms.TextBox();
            this.btnBayar = new System.Windows.Forms.Button();
            this.btnTutup = new System.Windows.Forms.Button();
            this.lblKembaliTxt = new System.Windows.Forms.Label();
            this.lblKembali = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblJudul
            // 
            this.lblJudul.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold);
            this.lblJudul.Location = new System.Drawing.Point(0, 15);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(700, 30);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "PESANAN PAKET";
            this.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMenu
            // 
            this.lblMenu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMenu.Location = new System.Drawing.Point(30, 55);
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.Size = new System.Drawing.Size(350, 70);
            this.lblMenu.TabIndex = 1;
            this.lblMenu.Text = "Paket 1 : Gurame Bakar/Goreng, sayur asam, esteh manis.\r\nPaket 2 : Bebek Bakar/Goreng, sayur asam, esteh manis.\r\nPaket 3 : Ayam Bakar/Goreng, sayur asam, esteh manis.";
            // 
            // lblPaket
            // 
            this.lblPaket.AutoSize = true;
            this.lblPaket.Location = new System.Drawing.Point(30, 145);
            this.lblPaket.Name = "lblPaket";
            this.lblPaket.Size = new System.Drawing.Size(52, 20);
            this.lblPaket.TabIndex = 2;
            this.lblPaket.Text = "Paket";
            // 
            // cmbPaket
            // 
            this.cmbPaket.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaket.FormattingEnabled = true;
            this.cmbPaket.Location = new System.Drawing.Point(160, 142);
            this.cmbPaket.Name = "cmbPaket";
            this.cmbPaket.Size = new System.Drawing.Size(220, 28);
            this.cmbPaket.TabIndex = 3;
            this.cmbPaket.SelectedIndexChanged += new System.EventHandler(this.cmbPaket_SelectedIndexChanged);
            // 
            // lblHarga
            // 
            this.lblHarga.AutoSize = true;
            this.lblHarga.Location = new System.Drawing.Point(30, 185);
            this.lblHarga.Name = "lblHarga";
            this.lblHarga.Size = new System.Drawing.Size(54, 20);
            this.lblHarga.TabIndex = 4;
            this.lblHarga.Text = "Harga";
            // 
            // txtHarga
            // 
            this.txtHarga.Location = new System.Drawing.Point(160, 182);
            this.txtHarga.Name = "txtHarga";
            this.txtHarga.ReadOnly = true;
            this.txtHarga.Size = new System.Drawing.Size(220, 26);
            this.txtHarga.TabIndex = 5;
            // 
            // lblJumlah
            // 
            this.lblJumlah.AutoSize = true;
            this.lblJumlah.Location = new System.Drawing.Point(30, 225);
            this.lblJumlah.Name = "lblJumlah";
            this.lblJumlah.Size = new System.Drawing.Size(62, 20);
            this.lblJumlah.TabIndex = 6;
            this.lblJumlah.Text = "Jumlah";
            // 
            // txtJumlah
            // 
            this.txtJumlah.Location = new System.Drawing.Point(160, 222);
            this.txtJumlah.Name = "txtJumlah";
            this.txtJumlah.Size = new System.Drawing.Size(220, 26);
            this.txtJumlah.TabIndex = 7;
            // 
            // btnHitung
            // 
            this.btnHitung.BackColor = System.Drawing.Color.Khaki;
            this.btnHitung.Location = new System.Drawing.Point(30, 265);
            this.btnHitung.Name = "btnHitung";
            this.btnHitung.Size = new System.Drawing.Size(110, 40);
            this.btnHitung.TabIndex = 8;
            this.btnHitung.Text = "Hitung";
            this.btnHitung.UseVisualStyleBackColor = false;
            this.btnHitung.Click += new System.EventHandler(this.btnHitung_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.LightGray;
            this.btnClear.Location = new System.Drawing.Point(160, 265);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(110, 40);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblTotalTxt
            // 
            this.lblTotalTxt.AutoSize = true;
            this.lblTotalTxt.Location = new System.Drawing.Point(30, 325);
            this.lblTotalTxt.Name = "lblTotalTxt";
            this.lblTotalTxt.Size = new System.Drawing.Size(45, 20);
            this.lblTotalTxt.TabIndex = 10;
            this.lblTotalTxt.Text = "Total";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTotal.Location = new System.Drawing.Point(160, 322);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(27, 25);
            this.lblTotal.TabIndex = 11;
            this.lblTotal.Text = "0";
            // 
            // lblBayarTxt
            // 
            this.lblBayarTxt.AutoSize = true;
            this.lblBayarTxt.Location = new System.Drawing.Point(30, 365);
            this.lblBayarTxt.Name = "lblBayarTxt";
            this.lblBayarTxt.Size = new System.Drawing.Size(51, 20);
            this.lblBayarTxt.TabIndex = 12;
            this.lblBayarTxt.Text = "Bayar";
            // 
            // txtBayar
            // 
            this.txtBayar.Location = new System.Drawing.Point(160, 362);
            this.txtBayar.Name = "txtBayar";
            this.txtBayar.Size = new System.Drawing.Size(220, 26);
            this.txtBayar.TabIndex = 13;
            // 
            // btnBayar
            // 
            this.btnBayar.BackColor = System.Drawing.Color.LightGreen;
            this.btnBayar.Location = new System.Drawing.Point(30, 405);
            this.btnBayar.Name = "btnBayar";
            this.btnBayar.Size = new System.Drawing.Size(110, 40);
            this.btnBayar.TabIndex = 14;
            this.btnBayar.Text = "Bayar";
            this.btnBayar.UseVisualStyleBackColor = false;
            this.btnBayar.Click += new System.EventHandler(this.btnBayar_Click);
            // 
            // btnTutup
            // 
            this.btnTutup.BackColor = System.Drawing.Color.Salmon;
            this.btnTutup.Location = new System.Drawing.Point(160, 405);
            this.btnTutup.Name = "btnTutup";
            this.btnTutup.Size = new System.Drawing.Size(110, 40);
            this.btnTutup.TabIndex = 15;
            this.btnTutup.Text = "Tutup";
            this.btnTutup.UseVisualStyleBackColor = false;
            this.btnTutup.Click += new System.EventHandler(this.btnTutup_Click);
            // 
            // lblKembaliTxt
            // 
            this.lblKembaliTxt.AutoSize = true;
            this.lblKembaliTxt.Location = new System.Drawing.Point(30, 465);
            this.lblKembaliTxt.Name = "lblKembaliTxt";
            this.lblKembaliTxt.Size = new System.Drawing.Size(70, 20);
            this.lblKembaliTxt.TabIndex = 16;
            this.lblKembaliTxt.Text = "Kembali";
            // 
            // lblKembali
            // 
            this.lblKembali.AutoSize = true;
            this.lblKembali.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblKembali.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblKembali.Location = new System.Drawing.Point(160, 462);
            this.lblKembali.Name = "lblKembali";
            this.lblKembali.Size = new System.Drawing.Size(27, 25);
            this.lblKembali.TabIndex = 17;
            this.lblKembali.Text = "0";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(410, 142);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(260, 245);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 18;
            this.pictureBox1.TabStop = false;
            // 
            // FormPesanan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 505);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblKembali);
            this.Controls.Add(this.lblKembaliTxt);
            this.Controls.Add(this.btnTutup);
            this.Controls.Add(this.btnBayar);
            this.Controls.Add(this.txtBayar);
            this.Controls.Add(this.lblBayarTxt);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblTotalTxt);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnHitung);
            this.Controls.Add(this.txtJumlah);
            this.Controls.Add(this.lblJumlah);
            this.Controls.Add(this.txtHarga);
            this.Controls.Add(this.lblHarga);
            this.Controls.Add(this.cmbPaket);
            this.Controls.Add(this.lblPaket);
            this.Controls.Add(this.lblMenu);
            this.Controls.Add(this.lblJudul);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.Name = "FormPesanan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pesanan Paket";
            this.Load += new System.EventHandler(this.FormPesanan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.Label lblPaket;
        private System.Windows.Forms.ComboBox cmbPaket;
        private System.Windows.Forms.Label lblHarga;
        private System.Windows.Forms.TextBox txtHarga;
        private System.Windows.Forms.Label lblJumlah;
        private System.Windows.Forms.TextBox txtJumlah;
        private System.Windows.Forms.Button btnHitung;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblTotalTxt;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblBayarTxt;
        private System.Windows.Forms.TextBox txtBayar;
        private System.Windows.Forms.Button btnBayar;
        private System.Windows.Forms.Button btnTutup;
        private System.Windows.Forms.Label lblKembaliTxt;
        private System.Windows.Forms.Label lblKembali;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
