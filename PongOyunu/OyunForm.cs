using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PongOyunu
{
    // FORM 4: Oyun ekranı (seviye ve puan sistemi burada)
    public partial class OyunForm : Form
    {
        // ----- Oyun kuralları -----
        private const int SeviyeAtlamaGolu = 1;   // Bir sonraki seviyeye geçmek için gereken gol
        private const int SonSeviye = 2;
        private const int BaslangicCani = 3;
        private const int OyuncuHizi = 9;
        private const int MaksimumTopHizi = 15;   // Seviye 2'de top en fazla bu hıza çıkar

        private readonly Kullanici kullanici;
        private readonly Random rastgele = new Random();

        private int seviye;
        private int puan;
        private int can;
        private int oyuncuGol;       // Bu seviyede atılan gol sayısı

        private int temelTopHizi;    // Seviyeye göre değişir
        private int bilgisayarHizi;  // Seviyeye göre değişir
        private int topHizX;
        private int topHizY;

        private bool yukari;
        private bool asagi;
        private bool topHarekette;

        // Oyun bitince ana menü bu özelliği okur (formlar arası veri alışverişi).
        public OyunSonucu Sonuc { get; private set; }

        private int OyunAlaniUst { get { return pnlUst.Height; } }
        private int OyunAlaniAlt { get { return ClientSize.Height; } }

        // FORMLAR ARASI VERİ: Kullanıcı bilgisi ana menüden gelir.
        public OyunForm(Kullanici oyuncu)
        {
            InitializeComponent();
            DoubleBuffered = true;   // Titremeyi azaltır
            kullanici = oyuncu;
        }

        private void OyunForm_Load(object sender, EventArgs e)
        {
            // Topu yuvarlak göstermek için PictureBox'ın şeklini daire yapıyoruz.
            GraphicsPath daire = new GraphicsPath();
            daire.AddEllipse(0, 0, picTop.Width, picTop.Height);
            picTop.Region = new Region(daire);

            lblOyuncu.Text = "Oyuncu: " + kullanici.KullaniciAdi;
            puan = 0;
            can = BaslangicCani;

            SeviyeAyarla(1);   // Oyun her zaman Seviye 1'den başlar
            TopuOrtala("Başlamak için SPACE tuşuna bas");
            oyunTimer.Start();
        }

        // Seviyeye göre zorluğu ayarlar.
        private void SeviyeAyarla(int yeniSeviye)
        {
            seviye = yeniSeviye;
            oyuncuGol = 0;

            if (seviye == 1)
            {
                // SEVİYE 1 (kolay): top yavaş, rakip yavaş, raketin uzun
                temelTopHizi = 7 ;
                bilgisayarHizi = 4;
                picOyuncu.Height = 100;
                picBilgisayar.Height = 90;
                picTop.BackColor = Color.White;
                picBilgisayar.BackColor = Color.FromArgb(255, 90, 90);
            }
            else
            {
                // SEVİYE 2 (zor): top iki kat hızlı ve her vuruşta daha da hızlanır,
                // rakip hızlı, raketin kısa
                temelTopHizi = 10;
                bilgisayarHizi = 7;
                picOyuncu.Height = 75;
                picBilgisayar.Height = 100;
                picTop.BackColor = Color.Gold;
                picBilgisayar.BackColor = Color.OrangeRed;
            }

            EtiketleriGuncelle();
        }

        // Topu ortaya koyar ve oyuncunun SPACE'e basmasını bekler.
        private void TopuOrtala(string mesaj)
        {
            picTop.Left = (ClientSize.Width - picTop.Width) / 2;
            picTop.Top = OyunAlaniUst + (OyunAlaniAlt - OyunAlaniUst - picTop.Height) / 2;

            topHizX = (rastgele.Next(2) == 0 ? -1 : 1) * temelTopHizi;
            topHizY = rastgele.Next(-temelTopHizi / 2, temelTopHizi / 2 + 1);
            if (topHizY == 0) topHizY = 2;

            topHarekette = false;
            lblMesaj.Text = mesaj;
            lblMesaj.Visible = true;
        }

        private void EtiketleriGuncelle()
        {
            lblSeviye.Text = "Seviye: " + seviye + " / " + SonSeviye;
            lblPuan.Text = "Puan: " + puan;
            lblCan.Text = "Can: " + new string('♥', can);
            lblGol.Text = "Gol: " + oyuncuGol + " / " + SeviyeAtlamaGolu;
        }

        // Oyunun ana döngüsü: Timer her çalıştığında (yaklaşık 60 kez/saniye) burası çalışır.
        private void oyunTimer_Tick(object sender, EventArgs e)
        {
            OyuncuyuHareketEttir();

            if (!topHarekette)
                return;

            // Topu hareket ettir
            picTop.Left += topHizX;
            picTop.Top += topHizY;

            // Üst ve alt duvardan sekme
            if (picTop.Top <= OyunAlaniUst)
            {
                picTop.Top = OyunAlaniUst;
                topHizY = Math.Abs(topHizY);
            }
            else if (picTop.Bottom >= OyunAlaniAlt)
            {
                picTop.Top = OyunAlaniAlt - picTop.Height;
                topHizY = -Math.Abs(topHizY);
            }

            BilgisayariHareketEttir();
            CarpismalariKontrolEt();
            GolKontrolEt();
        }

        private void OyuncuyuHareketEttir()
        {
            if (yukari)
                picOyuncu.Top = Math.Max(OyunAlaniUst, picOyuncu.Top - OyuncuHizi);
            if (asagi)
                picOyuncu.Top = Math.Min(OyunAlaniAlt - picOyuncu.Height, picOyuncu.Top + OyuncuHizi);
        }

        // Basit yapay zeka: bilgisayar raketi topun yüksekliğini takip eder.
        private void BilgisayariHareketEttir()
        {
            int hedef;
            if (topHizX > 0)
                hedef = picTop.Top + picTop.Height / 2;                 // Top geliyorsa topu takip et
            else
                hedef = OyunAlaniUst + (OyunAlaniAlt - OyunAlaniUst) / 2; // Değilse ortaya dön

            int merkez = picBilgisayar.Top + picBilgisayar.Height / 2;
            if (hedef < merkez - 10)
                picBilgisayar.Top -= bilgisayarHizi;
            else if (hedef > merkez + 10)
                picBilgisayar.Top += bilgisayarHizi;

            if (picBilgisayar.Top < OyunAlaniUst)
                picBilgisayar.Top = OyunAlaniUst;
            if (picBilgisayar.Bottom > OyunAlaniAlt)
                picBilgisayar.Top = OyunAlaniAlt - picBilgisayar.Height;
        }

        private void CarpismalariKontrolEt()
        {
            // Oyuncunun raketine çarptı
            if (topHizX < 0 && picTop.Bounds.IntersectsWith(picOyuncu.Bounds))
            {
                picTop.Left = picOyuncu.Right;
                topHizX = Math.Abs(topHizX);

                // Seviye 2'de top her vuruşta 1 birim hızlanır (en fazla MaksimumTopHizi).
                if (seviye == 2 && topHizX < MaksimumTopHizi)
                    topHizX++;

                AciyiHesapla(picOyuncu);

                puan += seviye;   // Her vuruş: Seviye 1 = +1, Seviye 2 = +2 puan
                EtiketleriGuncelle();
            }
            // Bilgisayarın raketine çarptı
            else if (topHizX > 0 && picTop.Bounds.IntersectsWith(picBilgisayar.Bounds))
            {
                picTop.Left = picBilgisayar.Left - picTop.Width;
                topHizX = -Math.Abs(topHizX);
                AciyiHesapla(picBilgisayar);
            }
        }

        // Top raketin ucuna çarparsa daha dik, ortasına çarparsa daha düz gider.
        private void AciyiHesapla(PictureBox raket)
        {
            double topMerkez = picTop.Top + picTop.Height / 2.0;
            double raketMerkez = raket.Top + raket.Height / 2.0;
            double oran = (topMerkez - raketMerkez) / (raket.Height / 2.0);   // -1 ile +1 arası
            oran = Math.Max(-1, Math.Min(1, oran));

            topHizY = (int)Math.Round(oran * temelTopHizi);
            if (topHizY == 0)
                topHizY = rastgele.Next(2) == 0 ? -1 : 1;
        }

        private void GolKontrolEt()
        {
            // Top sol taraftan çıktı: bilgisayar gol attı
            if (picTop.Right < 0)
            {
                can--;
                EtiketleriGuncelle();

                if (can <= 0)
                    OyunuBitir(false);
                else
                    TopuOrtala("Gol yedin! Kalan can: " + can + "   (SPACE)");
            }
            // Top sağ taraftan çıktı: oyuncu gol attı
            else if (picTop.Left > ClientSize.Width)
            {
                oyuncuGol++;
                puan += 10 * seviye;
                EtiketleriGuncelle();

                if (oyuncuGol >= SeviyeAtlamaGolu)
                {
                    if (seviye < SonSeviye)
                    {
                        SeviyeAyarla(seviye + 1);
                        TopuOrtala("SEVİYE " + seviye + "! Top ve rakip hızlandı   (SPACE)");
                    }
                    else
                    {
                        OyunuBitir(true);
                    }
                }
                else
                {
                    TopuOrtala("GOL! +" + (10 * seviye) + " puan   (SPACE)");
                }
            }
        }

        private void OyunuBitir(bool kazandi)
        {
            oyunTimer.Stop();
            topHarekette = false;

            string mesaj;
            if (kazandi)
            {
                int bonus = can * 20;
                puan += bonus;
                mesaj = "TEBRİKLER, KAZANDIN!\n\nKalan can bonusu: +" + bonus;
            }
            else
            {
                mesaj = "OYUN BİTTİ! Bütün canların tükendi.";
            }
            EtiketleriGuncelle();

            Sonuc = new OyunSonucu
            {
                Puan = puan,
                UlasilanSeviye = seviye,
                Durum = kazandi ? "Kazandı" : "Kaybetti"
            };

            MessageBox.Show(mesaj + "\n\nToplam puan: " + puan + "\nUlaşılan seviye: " + seviye,
                "Oyun Sonu", MessageBoxButtons.OK,
                kazandi ? MessageBoxIcon.Information : MessageBoxIcon.Exclamation);
            Close();
        }

        private void OyunForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                case Keys.W:
                    yukari = true;
                    break;
                case Keys.Down:
                case Keys.S:
                    asagi = true;
                    break;
                case Keys.Space:
                    if (!topHarekette)
                    {
                        topHarekette = true;
                        lblMesaj.Visible = false;
                    }
                    break;
                case Keys.Escape:
                    Close();
                    break;
            }
            e.Handled = true;
        }

        // Yön tuşlarının (↑ ↓) Windows tarafından odak değiştirmek için kullanılmasını engeller.
        protected override bool IsInputKey(Keys keyData)
        {
            if (keyData == Keys.Up || keyData == Keys.Down)
                return true;
            return base.IsInputKey(keyData);
        }

        private void OyunForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W)
                yukari = false;
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S)
                asagi = false;
        }

        // Oyun bitmeden pencere kapatılırsa (ESC veya X), onay alınıp puan kaydedilir.
        private void OyunForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Sonuc != null)
                return;

            // Soru sorulurken oyun akmasın diye Timer'ı geçici olarak durdur.
            oyunTimer.Stop();
            yukari = false;
            asagi = false;

            DialogResult cevap = MessageBox.Show(
                "Oyundan çıkmak istiyor musun?\nŞu anki puanın (" + puan + ") kaydedilecek.",
                "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.No)
            {
                e.Cancel = true;
                oyunTimer.Start();
                return;
            }

            Sonuc = new OyunSonucu { Puan = puan, UlasilanSeviye = seviye, Durum = "Yarıda Bıraktı" };
        }

        // Saha ortasına kesikli çizgi çizer.
        private void OyunForm_Paint(object sender, PaintEventArgs e)
        {
            using (Pen kalem = new Pen(Color.FromArgb(70, 70, 90), 3))
            {
                kalem.DashStyle = DashStyle.Dash;
                int x = ClientSize.Width / 2;
                e.Graphics.DrawLine(kalem, x, OyunAlaniUst, x, OyunAlaniAlt);
            }
        }
    }
}