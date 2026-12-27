using System;
using System.Drawing;
using System.Windows.Forms;

namespace PongOyunu
{
    // FORM 3: Ana menü (MenuStrip burada kullanılıyor)
    public partial class AnaMenuForm : Form
    {
        private readonly Kullanici kullanici;

        // FORMLAR ARASI VERİ: Kullanıcı bilgisi giriş formundan constructor ile gelir.
        public AnaMenuForm(Kullanici girisYapanKullanici)
        {
            InitializeComponent();
            kullanici = girisYapanKullanici;
            MenuyuRenklendir();
        }

        // Menünün renklerini oyunun koyu temasına uydurur.
        private void MenuyuRenklendir()
        {
            // Renkler KoyuMenuRenkleri sınıfından gelir (bu dosyanın en altında).
            menuStrip1.Renderer = new ToolStripProfessionalRenderer(new KoyuMenuRenkleri());

            // Yazı renkleri: üst menüler ve açılan alt menülerdeki bütün yazılar beyaz olsun.
            foreach (ToolStripMenuItem ustMenu in menuStrip1.Items)
            {
                ustMenu.ForeColor = Color.White;
                foreach (ToolStripItem altMenu in ustMenu.DropDownItems)
                    altMenu.ForeColor = Color.White;
            }
        }

        private void AnaMenuForm_Load(object sender, EventArgs e)
        {
            Text = "Pong - Ana Menü (" + kullanici.KullaniciAdi + ")";
            lblHosgeldin.Text = "Hoş geldin, " + kullanici.KullaniciAdi + "!";
            BilgileriGuncelle();
        }

        private void BilgileriGuncelle()
        {
            lblEnYuksek.Text = "En yüksek skorun: " + Veritabani.EnYuksekSkor(kullanici.Id);
            lblOyunSayisi.Text = "Oynadığın oyun sayısı: " + Veritabani.OyunSayisi(kullanici.Id);
        }

        // Oyun formunu açar, kapanınca sonucu geri alır ve veritabanına kaydeder.
        private void yeniOyunToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OyunForm oyun = new OyunForm(kullanici))
            {
                Hide();
                oyun.ShowDialog();
                Show();

                // FORMLAR ARASI VERİ: Oyun formunun sonucu ana menüye geri döner.
                OyunSonucu sonuc = oyun.Sonuc;
                if (sonuc == null)
                    return;

                Veritabani.SkorKaydet(kullanici.Id, sonuc.Puan, sonuc.UlasilanSeviye, sonuc.Durum);
                DosyaIslemleri.LogYaz(kullanici.KullaniciAdi + " oyunu bitirdi. Sonuç: " + sonuc.Durum +
                                      ", Puan: " + sonuc.Puan + ", Seviye: " + sonuc.UlasilanSeviye);

                lblSonOyun.Text = "Son oyun: " + sonuc.Durum + " - " + sonuc.Puan +
                                  " puan (Seviye " + sonuc.UlasilanSeviye + ")";
                BilgileriGuncelle();
            }
        }

        private void cikisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void skorTablosuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SkorTablosuForm form = new SkorTablosuForm(kullanici))
            {
                form.ShowDialog(this);
            }
        }

        private void oyunGecmisiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // DOSYALAMA: oyun_gecmisi.txt dosyasından son 15 satır okunur.
            MessageBox.Show(DosyaIslemleri.SonLoglariOku(15), "Oyun Geçmişi (oyun_gecmisi.txt)",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void disaAktarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SkorTablosuForm.SkorlariDosyayaKaydet(this, Veritabani.SkorTablosu(kullanici.Id));
        }
    }

    // Menünün renk ayarları. Renkleri değiştirmek için sadece bu 3 satırı değiştirmeniz yeterli.
    public class KoyuMenuRenkleri : ProfessionalColorTable
    {
        private readonly Color arkaPlan = Color.FromArgb(35, 35, 50);    // Menü çubuğu ve alt menülerin zemini
        private readonly Color secili = Color.FromArgb(0, 150, 200);   // Fare üzerine gelince / tıklanınca
        private readonly Color cizgi = Color.FromArgb(70, 70, 90);    // Kenarlık ve ayırıcı çizgi

        // Menü çubuğunun zemini
        public override Color MenuStripGradientBegin { get { return arkaPlan; } }
        public override Color MenuStripGradientEnd { get { return arkaPlan; } }

        // Açılan alt menünün zemini
        public override Color ToolStripDropDownBackground { get { return arkaPlan; } }
        public override Color ImageMarginGradientBegin { get { return arkaPlan; } }
        public override Color ImageMarginGradientMiddle { get { return arkaPlan; } }
        public override Color ImageMarginGradientEnd { get { return arkaPlan; } }

        // Fare üzerine gelince
        public override Color MenuItemSelected { get { return secili; } }
        public override Color MenuItemSelectedGradientBegin { get { return secili; } }
        public override Color MenuItemSelectedGradientEnd { get { return secili; } }

        // Üst menüye tıklanıp açık kalınca
        public override Color MenuItemPressedGradientBegin { get { return secili; } }
        public override Color MenuItemPressedGradientMiddle { get { return secili; } }
        public override Color MenuItemPressedGradientEnd { get { return secili; } }

        // Kenarlıklar ve ayırıcı çizgi
        public override Color MenuItemBorder { get { return secili; } }
        public override Color MenuBorder { get { return cizgi; } }
        public override Color SeparatorDark { get { return cizgi; } }
        public override Color SeparatorLight { get { return cizgi; } }
    }
}