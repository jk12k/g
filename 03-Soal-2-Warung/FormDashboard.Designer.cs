namespace WarungMakan
{
    partial class FormDashboard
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuPesanan = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPelanggan = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblJam = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuPesanan,
            this.menuPelanggan,
            this.menuLogout,
            this.menuExit});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(700, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuPesanan
            // 
            this.menuPesanan.Name = "menuPesanan";
            this.menuPesanan.Size = new System.Drawing.Size(127, 24);
            this.menuPesanan.Text = "Pesanan Paket";
            this.menuPesanan.Click += new System.EventHandler(this.menuPesanan_Click);
            // 
            // menuPelanggan
            // 
            this.menuPelanggan.Name = "menuPelanggan";
            this.menuPelanggan.Size = new System.Drawing.Size(137, 24);
            this.menuPelanggan.Text = "Kelola Pelanggan";
            this.menuPelanggan.Click += new System.EventHandler(this.menuPelanggan_Click);
            // 
            // menuLogout
            // 
            this.menuLogout.Name = "menuLogout";
            this.menuLogout.Size = new System.Drawing.Size(74, 24);
            this.menuLogout.Text = "Logout";
            this.menuLogout.Click += new System.EventHandler(this.menuLogout_Click);
            // 
            // menuExit
            // 
            this.menuExit.Name = "menuExit";
            this.menuExit.Size = new System.Drawing.Size(47, 24);
            this.menuExit.Text = "Exit";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
            // 
            // lblJudul
            // 
            this.lblJudul.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblJudul.Location = new System.Drawing.Point(0, 60);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(700, 35);
            this.lblJudul.TabIndex = 1;
            this.lblJudul.Text = "ADMIN DASHBOARD WARUNG";
            this.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWelcome
            // 
            this.lblWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblWelcome.Location = new System.Drawing.Point(0, 105);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(700, 28);
            this.lblWelcome.TabIndex = 2;
            this.lblWelcome.Text = "Selamat datang, Admin";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblJam
            // 
            this.lblJam.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.lblJam.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblJam.Location = new System.Drawing.Point(0, 150);
            this.lblJam.Name = "lblJam";
            this.lblJam.Size = new System.Drawing.Size(700, 45);
            this.lblJam.TabIndex = 3;
            this.lblJam.Text = "00:00:00";
            this.lblJam.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblInfo
            // 
            this.lblInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblInfo.Location = new System.Drawing.Point(75, 220);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(550, 150);
            this.lblInfo.TabIndex = 4;
            this.lblInfo.Text = "Silahkan pilih menu di atas.\r\n\r\n1. Pesanan Paket   : input pesanan pelanggan\r\n2. Kelola Pelanggan : input biodata pelanggan\r\n3. Logout          : kembali ke halaman login\r\n4. Exit            : keluar dari aplikasi";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // FormDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 420);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblJam);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblJudul);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard Warung";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormDashboard_FormClosed);
            this.Load += new System.EventHandler(this.FormDashboard_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuPesanan;
        private System.Windows.Forms.ToolStripMenuItem menuPelanggan;
        private System.Windows.Forms.ToolStripMenuItem menuLogout;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblJam;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Timer timer1;
    }
}
