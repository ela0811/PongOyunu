namespace PongOyunu
{
    partial class OyunForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblGol = new System.Windows.Forms.Label();
            this.lblCan = new System.Windows.Forms.Label();
            this.lblPuan = new System.Windows.Forms.Label();
            this.lblSeviye = new System.Windows.Forms.Label();
            this.lblOyuncu = new System.Windows.Forms.Label();
            this.picOyuncu = new System.Windows.Forms.PictureBox();
            this.picBilgisayar = new System.Windows.Forms.PictureBox();
            this.picTop = new System.Windows.Forms.PictureBox();
            this.lblMesaj = new System.Windows.Forms.Label();
            this.oyunTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOyuncu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBilgisayar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTop)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(50)))));
            this.pnlUst.Controls.Add(this.lblGol);
            this.pnlUst.Controls.Add(this.lblCan);
            this.pnlUst.Controls.Add(this.lblPuan);
            this.pnlUst.Controls.Add(this.lblSeviye);
            this.pnlUst.Controls.Add(this.lblOyuncu);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(800, 40);
            this.pnlUst.TabIndex = 0;
            // 
            // lblOyuncu
            // 
            this.lblOyuncu.ForeColor = System.Drawing.Color.White;
            this.lblOyuncu.Location = new System.Drawing.Point(10, 10);
            this.lblOyuncu.Name = "lblOyuncu";
            this.lblOyuncu.Size = new System.Drawing.Size(200, 22);
            this.lblOyuncu.TabIndex = 0;
            this.lblOyuncu.Text = "Oyuncu:";
            // 
            // lblSeviye
            // 
            this.lblSeviye.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.lblSeviye.Location = new System.Drawing.Point(215, 10);
            this.lblSeviye.Name = "lblSeviye";
            this.lblSeviye.Size = new System.Drawing.Size(110, 22);
            this.lblSeviye.TabIndex = 1;
            this.lblSeviye.Text = "Seviye: 1 / 2";
            // 
            // lblPuan
            // 
            this.lblPuan.ForeColor = System.Drawing.Color.Gold;
            this.lblPuan.Location = new System.Drawing.Point(335, 10);
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new System.Drawing.Size(120, 22);
            this.lblPuan.TabIndex = 2;
            this.lblPuan.Text = "Puan: 0";
            // 
            // lblGol
            // 
            this.lblGol.ForeColor = System.Drawing.Color.LightGreen;
            this.lblGol.Location = new System.Drawing.Point(465, 10);
            this.lblGol.Name = "lblGol";
            this.lblGol.Size = new System.Drawing.Size(110, 22);
            this.lblGol.TabIndex = 3;
            this.lblGol.Text = "Gol: 0 / 3";
            // 
            // lblCan
            // 
            this.lblCan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblCan.Location = new System.Drawing.Point(585, 10);
            this.lblCan.Name = "lblCan";
            this.lblCan.Size = new System.Drawing.Size(200, 22);
            this.lblCan.TabIndex = 4;
            this.lblCan.Text = "Can:";
            // 
            // picOyuncu
            // 
            this.picOyuncu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.picOyuncu.Location = new System.Drawing.Point(20, 240);
            this.picOyuncu.Name = "picOyuncu";
            this.picOyuncu.Size = new System.Drawing.Size(15, 100);
            this.picOyuncu.TabIndex = 1;
            this.picOyuncu.TabStop = false;
            // 
            // picBilgisayar
            // 
            this.picBilgisayar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.picBilgisayar.Location = new System.Drawing.Point(765, 240);
            this.picBilgisayar.Name = "picBilgisayar";
            this.picBilgisayar.Size = new System.Drawing.Size(15, 90);
            this.picBilgisayar.TabIndex = 2;
            this.picBilgisayar.TabStop = false;
            // 
            // picTop
            // 
            this.picTop.BackColor = System.Drawing.Color.White;
            this.picTop.Location = new System.Drawing.Point(391, 281);
            this.picTop.Name = "picTop";
            this.picTop.Size = new System.Drawing.Size(18, 18);
            this.picTop.TabIndex = 3;
            this.picTop.TabStop = false;
            // 
            // lblMesaj
            // 
            this.lblMesaj.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(50)))));
            this.lblMesaj.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblMesaj.ForeColor = System.Drawing.Color.White;
            this.lblMesaj.Location = new System.Drawing.Point(150, 160);
            this.lblMesaj.Name = "lblMesaj";
            this.lblMesaj.Size = new System.Drawing.Size(500, 50);
            this.lblMesaj.TabIndex = 4;
            this.lblMesaj.Text = "Başlamak için SPACE tuşuna bas";
            this.lblMesaj.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // oyunTimer
            // 
            this.oyunTimer.Interval = 16;
            this.oyunTimer.Tick += new System.EventHandler(this.oyunTimer_Tick);
            // 
            // OyunForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(22)))));
            this.ClientSize = new System.Drawing.Size(800, 540);
            this.Controls.Add(this.lblMesaj);
            this.Controls.Add(this.picTop);
            this.Controls.Add(this.picBilgisayar);
            this.Controls.Add(this.picOyuncu);
            this.Controls.Add(this.pnlUst);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "OyunForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pong - Oyun   (↑/↓ hareket, SPACE başlat, ESC çıkış)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OyunForm_FormClosing);
            this.Load += new System.EventHandler(this.OyunForm_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.OyunForm_Paint);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OyunForm_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.OyunForm_KeyUp);
            this.pnlUst.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picOyuncu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBilgisayar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTop)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblOyuncu;
        private System.Windows.Forms.Label lblSeviye;
        private System.Windows.Forms.Label lblPuan;
        private System.Windows.Forms.Label lblGol;
        private System.Windows.Forms.Label lblCan;
        private System.Windows.Forms.PictureBox picOyuncu;
        private System.Windows.Forms.PictureBox picBilgisayar;
        private System.Windows.Forms.PictureBox picTop;
        private System.Windows.Forms.Label lblMesaj;
        private System.Windows.Forms.Timer oyunTimer;
    }
}