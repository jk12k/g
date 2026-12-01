namespace WarungMakan
{
    partial class FormPaket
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
            this.lblInfo = new System.Windows.Forms.Label();
            this.lstPaket = new System.Windows.Forms.ListBox();
            this.btnTutup = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblJudul
            // 
            this.lblJudul.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold);
            this.lblJudul.Location = new System.Drawing.Point(0, 20);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(560, 30);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "DAFTAR PAKET WARUNG";
            this.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblInfo
            // 
            this.lblInfo.Location = new System.Drawing.Point(30, 60);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(500, 25);
            this.lblInfo.TabIndex = 1;
            this.lblInfo.Text = "Halaman user, hanya bisa melihat daftar paket.";
            // 
            // lstPaket
            // 
            this.lstPaket.FormattingEnabled = true;
            this.lstPaket.ItemHeight = 20;
            this.lstPaket.Location = new System.Drawing.Point(30, 95);
            this.lstPaket.Name = "lstPaket";
            this.lstPaket.Size = new System.Drawing.Size(500, 204);
            this.lstPaket.TabIndex = 2;
            // 
            // btnTutup
            // 
            this.btnTutup.BackColor = System.Drawing.Color.Salmon;
            this.btnTutup.Location = new System.Drawing.Point(410, 320);
            this.btnTutup.Name = "btnTutup";
            this.btnTutup.Size = new System.Drawing.Size(120, 40);
            this.btnTutup.TabIndex = 3;
            this.btnTutup.Text = "Tutup";
            this.btnTutup.UseVisualStyleBackColor = false;
            this.btnTutup.Click += new System.EventHandler(this.btnTutup_Click);
            // 
            // FormPaket
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 380);
            this.Controls.Add(this.btnTutup);
            this.Controls.Add(this.lstPaket);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblJudul);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.Name = "FormPaket";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Daftar Paket";
            this.Load += new System.EventHandler(this.FormPaket_Load);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.ListBox lstPaket;
        private System.Windows.Forms.Button btnTutup;
    }
}
