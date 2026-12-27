using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PongOyunu
{
    // FORM 5: Skor tablosu (DataGridView) ve puan grafiği (Chart) bir arada
    public partial class SkorTablosuForm : Form
    {
        private readonly Kullanici kullanici;
        private DataTable skorTablosu;

        // FORMLAR ARASI VERİ: Kullanıcı bilgisi ana menüden gelir.
        public SkorTablosuForm(Kullanici aktifKullanici)
        {
            InitializeComponent();
            kullanici = aktifKullanici;
        }

        private void SkorTablosuForm_Load(object sender, EventArgs e)
        {
            Text = "Pong - Skor Tablosu ve Grafik (" + kullanici.KullaniciAdi + ")";

            // 1) Tablo: veritabanından gelen skorlar DataGridView'e bağlanır.
            skorTablosu = Veritabani.SkorTablosu(kullanici.Id);
            dgvSkorlar.DataSource = skorTablosu;

            // 2) Grafik: oyunlar oynanma sırasıyla çizgi grafiğe eklenir.
            List<SkorKaydi> skorlar = Veritabani.KullaniciSkorlari(kullanici.Id);
            GrafigiDoldur(skorlar);

            if (skorlar.Count == 0)
            {
                lblOzet.Text = "Henüz oyun oynamadın. Tablo ve grafik oyun oynadıkça dolacak.";
            }
            else
            {
                lblOzet.Text = "Toplam oyun: " + skorlar.Count +
                               "   |   Ortalama puan: " + skorlar.Average(s => s.Puan).ToString("0.0") +
                               "   |   En yüksek: " + skorlar.Max(s => s.Puan);
            }
        }

        // Çizgi grafik: her oyunda alınan puan
        private void GrafigiDoldur(List<SkorKaydi> skorlar)
        {
            var seri = chartPuan.Series["Puan"];
            seri.Points.Clear();

            for (int i = 0; i < skorlar.Count; i++)
            {
                int nokta = seri.Points.AddXY(i + 1, skorlar[i].Puan);
                seri.Points[nokta].ToolTip = skorlar[i].Tarih + "\nPuan: " + skorlar[i].Puan +
                                             "\nSeviye: " + skorlar[i].Seviye + "\n" + skorlar[i].Sonuc;

                // Seviye 2'ye ulaşılan oyunları farklı renkte göster
                if (skorlar[i].Seviye >= 2)
                    seri.Points[nokta].MarkerColor = Color.Gold;
            }
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            SkorlariDosyayaKaydet(this, skorTablosu);
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }

        // DOSYALAMA: Skorları kullanıcının seçtiği yere CSV dosyası olarak kaydeder.
        // Ana menüdeki "Skorlarımı Dosyaya Kaydet" de bu metodu kullanır.
        public static void SkorlariDosyayaKaydet(IWin32Window sahip, DataTable tablo)
        {
            if (tablo == null || tablo.Rows.Count == 0)
            {
                MessageBox.Show(sahip, "Kaydedilecek skor yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog kaydet = new SaveFileDialog())
            {
                kaydet.Title = "Skorları Kaydet";
                kaydet.Filter = "CSV Dosyası (*.csv)|*.csv|Metin Dosyası (*.txt)|*.txt";
                kaydet.FileName = "pong_skorlar_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";

                if (kaydet.ShowDialog(sahip) != DialogResult.OK)
                    return;

                try
                {
                    DosyaIslemleri.SkorlariDisaAktar(tablo, kaydet.FileName);
                    DosyaIslemleri.LogYaz("Skorlar dosyaya aktarıldı: " + kaydet.FileName);
                    MessageBox.Show(sahip, "Skorlar kaydedildi:\n" + kaydet.FileName, "Başarılı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(sahip, "Dosya kaydedilemedi:\n" + ex.Message, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}