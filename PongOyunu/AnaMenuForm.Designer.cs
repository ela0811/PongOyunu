namespace PongOyunu
{
    partial class AnaMenuForm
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.oyunToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yeniOyunToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.cikisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kayitlarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.skorTablosuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.oyunGecmisiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.disaAktarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.lblEnYuksek = new System.Windows.Forms.Label();
            this.lblOyunSayisi = new System.Windows.Forms.Label();
            this.lblSonOyun = new System.Windows.Forms.Label();
            this.btnOyna = new System.Windows.Forms.Button();
            this.btnSkorTablosu = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.oyunToolStripMenuItem,
            this.kayitlarToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(460, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // oyunToolStripMenuItem
            // 
            this.oyunToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.yeniOyunToolStripMenuItem,
            this.toolStripSeparator1,
            this.cikisToolStripMenuItem});
            this.oyunToolStripMenuItem.Name = "oyunToolStripMenuItem";
            this.oyunToolStripMenuItem.Size = new System.Drawing.Size(57, 24);
            this.oyunToolStripMenuItem.Text = "&Oyun";
            // 
            // yeniOyunToolStripMenuItem
            // 
            this.yeniOyunToolStripMenuItem.Name = "yeniOyunToolStripMenuItem";
            this.yeniOyunToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.yeniOyunToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            this.yeniOyunToolStripMenuItem.Text = "Yeni Oyun";
            this.yeniOyunToolStripMenuItem.Click += new System.EventHandler(this.yeniOyunToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(207, 6);
            // 
            // cikisToolStripMenuItem
            // 
            this.cikisToolStripMenuItem.Name = "cikisToolStripMenuItem";
            this.cikisToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            this.cikisToolStripMenuItem.Text = "Çıkış";
            this.cikisToolStripMenuItem.Click += new System.EventHandler(this.cikisToolStripMenuItem_Click);
            // 
            // kayitlarToolStripMenuItem
            // 
            this.kayitlarToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.skorTablosuToolStripMenuItem,
            this.toolStripSeparator2,
            this.oyunGecmisiToolStripMenuItem,
            this.disaAktarToolStripMenuItem});
            this.kayitlarToolStripMenuItem.Name = "kayitlarToolStripMenuItem";
            this.kayitlarToolStripMenuItem.Size = new System.Drawing.Size(73, 24);
            this.kayitlarToolStripMenuItem.Text = "&Kayıtlar";
            // 
            // skorTablosuToolStripMenuItem
            // 
            this.skorTablosuToolStripMenuItem.Name = "skorTablosuToolStripMenuItem";
            this.skorTablosuToolStripMenuItem.Size = new System.Drawing.Size(292, 26);
            this.skorTablosuToolStripMenuItem.Text = "Skor Tablosu ve Grafik";
            this.skorTablosuToolStripMenuItem.Click += new System.EventHandler(this.skorTablosuToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(289, 6);
            // 
            // oyunGecmisiToolStripMenuItem
            // 
            this.oyunGecmisiToolStripMenuItem.Name = "oyunGecmisiToolStripMenuItem";
            this.oyunGecmisiToolStripMenuItem.Size = new System.Drawing.Size(292, 26);
            this.oyunGecmisiToolStripMenuItem.Text = "Oyun Geçmişi (Dosyadan Oku)";
            this.oyunGecmisiToolStripMenuItem.Click += new System.EventHandler(this.oyunGecmisiToolStripMenuItem_Click);
            // 
            // disaAktarToolStripMenuItem
            // 
            this.disaAktarToolStripMenuItem.Name = "disaAktarToolStripMenuItem";
            this.disaAktarToolStripMenuItem.Size = new System.Drawing.Size(292, 26);
            this.disaAktarToolStripMenuItem.Text = "Skorlarımı Dosyaya Kaydet...";
            this.disaAktarToolStripMenuItem.Click += new System.EventHandler(this.disaAktarToolStripMenuItem_Click);
            // 
            // lblHosgeldin
            // 
            this.lblHosgeldin.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHosgeldin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.lblHosgeldin.Location = new System.Drawing.Point(20, 40);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(420, 40);
            this.lblHosgeldin.TabIndex = 1;
            this.lblHosgeldin.Text = "Hoş geldin!";
            this.lblHosgeldin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEnYuksek
            // 
            this.lblEnYuksek.ForeColor = System.Drawing.Color.White;
            this.lblEnYuksek.Location = new System.Drawing.Point(20, 90);
            this.lblEnYuksek.Name = "lblEnYuksek";
            this.lblEnYuksek.Size = new System.Drawing.Size(420, 22);
            this.lblEnYuksek.TabIndex = 2;
            this.lblEnYuksek.Text = "En yüksek skorun: 0";
            this.lblEnYuksek.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOyunSayisi
            // 
            this.lblOyunSayisi.ForeColor = System.Drawing.Color.White;
            this.lblOyunSayisi.Location = new System.Drawing.Point(20, 114);
            this.lblOyunSayisi.Name = "lblOyunSayisi";
            this.lblOyunSayisi.Size = new System.Drawing.Size(420, 22);
            this.lblOyunSayisi.TabIndex = 3;
            this.lblOyunSayisi.Text = "Oynadığın oyun sayısı: 0";
            this.lblOyunSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSonOyun
            // 
            this.lblSonOyun.ForeColor = System.Drawing.Color.Gold;
            this.lblSonOyun.Location = new System.Drawing.Point(20, 138);
            this.lblSonOyun.Name = "lblSonOyun";
            this.lblSonOyun.Size = new System.Drawing.Size(420, 22);
            this.lblSonOyun.TabIndex = 4;
            this.lblSonOyun.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnOyna
            // 
            this.btnOyna.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(200)))));
            this.btnOyna.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOyna.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnOyna.ForeColor = System.Drawing.Color.White;
            this.btnOyna.Location = new System.Drawing.Point(80, 175);
            this.btnOyna.Name = "btnOyna";
            this.btnOyna.Size = new System.Drawing.Size(300, 45);
            this.btnOyna.TabIndex = 5;
            this.btnOyna.Text = "OYNA";
            this.btnOyna.UseVisualStyleBackColor = false;
            this.btnOyna.Click += new System.EventHandler(this.yeniOyunToolStripMenuItem_Click);
            // 
            // btnSkorTablosu
            // 
            this.btnSkorTablosu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSkorTablosu.ForeColor = System.Drawing.Color.White;
            this.btnSkorTablosu.Location = new System.Drawing.Point(80, 230);
            this.btnSkorTablosu.Name = "btnSkorTablosu";
            this.btnSkorTablosu.Size = new System.Drawing.Size(300, 36);
            this.btnSkorTablosu.TabIndex = 6;
            this.btnSkorTablosu.Text = "Skor Tablosu ve Grafik";
            this.btnSkorTablosu.UseVisualStyleBackColor = true;
            this.btnSkorTablosu.Click += new System.EventHandler(this.skorTablosuToolStripMenuItem_Click);
            // 
            // AnaMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(460, 290);
            this.Controls.Add(this.btnSkorTablosu);
            this.Controls.Add(this.btnOyna);
            this.Controls.Add(this.lblSonOyun);
            this.Controls.Add(this.lblOyunSayisi);
            this.Controls.Add(this.lblEnYuksek);
            this.Controls.Add(this.lblHosgeldin);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "AnaMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pong - Ana Menü";
            this.Load += new System.EventHandler(this.AnaMenuForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem oyunToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yeniOyunToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem cikisToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kayitlarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem skorTablosuToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem oyunGecmisiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem disaAktarToolStripMenuItem;
        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.Label lblEnYuksek;
        private System.Windows.Forms.Label lblOyunSayisi;
        private System.Windows.Forms.Label lblSonOyun;
        private System.Windows.Forms.Button btnOyna;
        private System.Windows.Forms.Button btnSkorTablosu;
    }
}