namespace PongOyunu
{
    partial class SkorTablosuForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.dgvSkorlar = new System.Windows.Forms.DataGridView();
            this.chartPuan = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblOzet = new System.Windows.Forms.Label();
            this.btnDisaAktar = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPuan)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.lblBaslik.Location = new System.Drawing.Point(12, 9);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(876, 35);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "SKOR TABLOSU VE GRAFİK";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvSkorlar
            // 
            this.dgvSkorlar.AllowUserToAddRows = false;
            this.dgvSkorlar.AllowUserToDeleteRows = false;
            this.dgvSkorlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSkorlar.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(50)))));
            this.dgvSkorlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSkorlar.Location = new System.Drawing.Point(16, 52);
            this.dgvSkorlar.MultiSelect = false;
            this.dgvSkorlar.Name = "dgvSkorlar";
            this.dgvSkorlar.ReadOnly = true;
            this.dgvSkorlar.RowHeadersVisible = false;
            this.dgvSkorlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSkorlar.Size = new System.Drawing.Size(410, 360);
            this.dgvSkorlar.TabIndex = 1;
            // 
            // chartPuan
            // 
            chartArea1.AxisX.Interval = 1D;
            chartArea1.AxisX.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
            chartArea1.AxisX.Minimum = 1D;
            chartArea1.AxisX.Title = "Oyun No";
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
            chartArea1.AxisY.Minimum = 0D;
            chartArea1.AxisY.Title = "Puan";
            chartArea1.Name = "ChartArea1";
            this.chartPuan.ChartAreas.Add(chartArea1);
            this.chartPuan.Location = new System.Drawing.Point(436, 52);
            this.chartPuan.Name = "chartPuan";
            series1.BorderWidth = 3;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(200)))));
            series1.MarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(200)))));
            series1.MarkerSize = 9;
            series1.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series1.Name = "Puan";
            this.chartPuan.Series.Add(series1);
            this.chartPuan.Size = new System.Drawing.Size(452, 360);
            this.chartPuan.TabIndex = 2;
            title1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            title1.Name = "Title1";
            title1.Text = "Oyunlara Göre Puan (sarı nokta = Seviye 2)";
            this.chartPuan.Titles.Add(title1);
            // 
            // lblOzet
            // 
            this.lblOzet.ForeColor = System.Drawing.Color.Silver;
            this.lblOzet.Location = new System.Drawing.Point(16, 420);
            this.lblOzet.Name = "lblOzet";
            this.lblOzet.Size = new System.Drawing.Size(872, 22);
            this.lblOzet.TabIndex = 3;
            // 
            // btnDisaAktar
            // 
            this.btnDisaAktar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(200)))));
            this.btnDisaAktar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisaAktar.ForeColor = System.Drawing.Color.White;
            this.btnDisaAktar.Location = new System.Drawing.Point(16, 450);
            this.btnDisaAktar.Name = "btnDisaAktar";
            this.btnDisaAktar.Size = new System.Drawing.Size(220, 34);
            this.btnDisaAktar.TabIndex = 4;
            this.btnDisaAktar.Text = "Dosyaya Kaydet (CSV)";
            this.btnDisaAktar.UseVisualStyleBackColor = false;
            this.btnDisaAktar.Click += new System.EventHandler(this.btnDisaAktar_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(768, 450);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(120, 34);
            this.btnKapat.TabIndex = 5;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // SkorTablosuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(35)))));
            this.CancelButton = this.btnKapat;
            this.ClientSize = new System.Drawing.Size(904, 500);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnDisaAktar);
            this.Controls.Add(this.lblOzet);
            this.Controls.Add(this.chartPuan);
            this.Controls.Add(this.dgvSkorlar);
            this.Controls.Add(this.lblBaslik);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SkorTablosuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Pong - Skor Tablosu ve Grafik";
            this.Load += new System.EventHandler(this.SkorTablosuForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPuan)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.DataGridView dgvSkorlar;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPuan;
        private System.Windows.Forms.Label lblOzet;
        private System.Windows.Forms.Button btnDisaAktar;
        private System.Windows.Forms.Button btnKapat;
    }
}