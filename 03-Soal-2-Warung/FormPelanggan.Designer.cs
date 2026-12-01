namespace WarungMakan
{
    partial class FormPelanggan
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
            this.lblNama = new System.Windows.Forms.Label();
            this.txtNama = new System.Windows.Forms.TextBox();
            this.lblHp = new System.Windows.Forms.Label();
            this.txtHp = new System.Windows.Forms.TextBox();
            this.lblAlamat = new System.Windows.Forms.Label();
            this.txtAlamat = new System.Windows.Forms.TextBox();
            this.lblDaftar = new System.Windows.Forms.Label();
            this.dtmDaftar = new System.Windows.Forms.DateTimePicker();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lstPelanggan = new System.Windows.Forms.ListBox();
            this.btnTutup = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblJudul
            // 
            this.lblJudul.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold);
            this.lblJudul.Location = new System.Drawing.Point(0, 15);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(700, 30);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "KELOLA PELANGGAN";
            this.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNama
            // 
            this.lblNama.AutoSize = true;
            this.lblNama.Location = new System.Drawing.Point(30, 65);
            this.lblNama.Name = "lblNama";
            this.lblNama.Size = new System.Drawing.Size(56, 20);
            this.lblNama.TabIndex = 1;
            this.lblNama.Text = "Nama";
            // 
            // txtNama
            // 
            this.txtNama.Location = new System.Drawing.Point(150, 62);
            this.txtNama.Name = "txtNama";
            this.txtNama.Size = new System.Drawing.Size(250, 26);
            this.txtNama.TabIndex = 2;
            // 
            // lblHp
            // 
            this.lblHp.AutoSize = true;
            this.lblHp.Location = new System.Drawing.Point(30, 105);
            this.lblHp.Name = "lblHp";
            this.lblHp.Size = new System.Drawing.Size(74, 20);
            this.lblHp.TabIndex = 3;
            this.lblHp.Text = "No. HP";
            // 
            // txtHp
            // 
            this.txtHp.Location = new System.Drawing.Point(150, 102);
            this.txtHp.Name = "txtHp";
            this.txtHp.Size = new System.Drawing.Size(250, 26);
            this.txtHp.TabIndex = 4;
            // 
            // lblAlamat
            // 
            this.lblAlamat.AutoSize = true;
            this.lblAlamat.Location = new System.Drawing.Point(30, 145);
            this.lblAlamat.Name = "lblAlamat";
            this.lblAlamat.Size = new System.Drawing.Size(61, 20);
            this.lblAlamat.TabIndex = 5;
            this.lblAlamat.Text = "Alamat";
            // 
            // txtAlamat
            // 
            this.txtAlamat.Location = new System.Drawing.Point(150, 142);
            this.txtAlamat.Multiline = true;
            this.txtAlamat.Name = "txtAlamat";
            this.txtAlamat.Size = new System.Drawing.Size(250, 60);
            this.txtAlamat.TabIndex = 6;
            // 
            // lblDaftar
            // 
            this.lblDaftar.AutoSize = true;
            this.lblDaftar.Location = new System.Drawing.Point(30, 225);
            this.lblDaftar.Name = "lblDaftar";
            this.lblDaftar.Size = new System.Drawing.Size(105, 20);
            this.lblDaftar.TabIndex = 7;
            this.lblDaftar.Text = "Tanggal Daftar";
            // 
            // dtmDaftar
            // 
            this.dtmDaftar.Location = new System.Drawing.Point(150, 220);
            this.dtmDaftar.Name = "dtmDaftar";
            this.dtmDaftar.Size = new System.Drawing.Size(250, 26);
            this.dtmDaftar.TabIndex = 8;
            // 
            // btnSimpan
            // 
            this.btnSimpan.BackColor = System.Drawing.Color.LightGreen;
            this.btnSimpan.Location = new System.Drawing.Point(30, 270);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(120, 40);
            this.btnSimpan.TabIndex = 9;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.UseVisualStyleBackColor = false;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // btnHapus
            // 
            this.btnHapus.BackColor = System.Drawing.Color.Khaki;
            this.btnHapus.Location = new System.Drawing.Point(170, 270);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(120, 40);
            this.btnHapus.TabIndex = 10;
            this.btnHapus.Text = "Hapus";
            this.btnHapus.UseVisualStyleBackColor = false;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.LightGray;
            this.btnClear.Location = new System.Drawing.Point(310, 270);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 40);
            this.btnClear.TabIndex = 11;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lstPelanggan
            // 
            this.lstPelanggan.FormattingEnabled = true;
            this.lstPelanggan.ItemHeight = 20;
            this.lstPelanggan.Location = new System.Drawing.Point(30, 330);
            this.lstPelanggan.Name = "lstPelanggan";
            this.lstPelanggan.Size = new System.Drawing.Size(640, 124);
            this.lstPelanggan.TabIndex = 12;
            // 
            // btnTutup
            // 
            this.btnTutup.BackColor = System.Drawing.Color.Salmon;
            this.btnTutup.Location = new System.Drawing.Point(550, 270);
            this.btnTutup.Name = "btnTutup";
            this.btnTutup.Size = new System.Drawing.Size(120, 40);
            this.btnTutup.TabIndex = 13;
            this.btnTutup.Text = "Tutup";
            this.btnTutup.UseVisualStyleBackColor = false;
            this.btnTutup.Click += new System.EventHandler(this.btnTutup_Click);
            // 
            // FormPelanggan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 480);
            this.Controls.Add(this.btnTutup);
            this.Controls.Add(this.lstPelanggan);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.dtmDaftar);
            this.Controls.Add(this.lblDaftar);
            this.Controls.Add(this.txtAlamat);
            this.Controls.Add(this.lblAlamat);
            this.Controls.Add(this.txtHp);
            this.Controls.Add(this.lblHp);
            this.Controls.Add(this.txtNama);
            this.Controls.Add(this.lblNama);
            this.Controls.Add(this.lblJudul);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.Name = "FormPelanggan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kelola Pelanggan";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblNama;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.Label lblHp;
        private System.Windows.Forms.TextBox txtHp;
        private System.Windows.Forms.Label lblAlamat;
        private System.Windows.Forms.TextBox txtAlamat;
        private System.Windows.Forms.Label lblDaftar;
        private System.Windows.Forms.DateTimePicker dtmDaftar;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.ListBox lstPelanggan;
        private System.Windows.Forms.Button btnTutup;
    }
}
