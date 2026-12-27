using System;
using System.Windows.Forms;

namespace PongOyunu
{
    // FORM 1: Kullanıcı girişi
    public partial class GirisForm : Form
    {
        public GirisForm()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string ad = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (ad == "" || sifre == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Kullanici kullanici = Veritabani.GirisYap(ad, sifre);
            if (kullanici == null)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Giriş Başarısız",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSifre.Clear();
                txtSifre.Focus();
                return;
            }

            DosyaIslemleri.LogYaz(kullanici.KullaniciAdi + " giriş yaptı.");

            // FORMLAR ARASI VERİ: Giriş yapan kullanıcı ana menü formuna gönderilir.
            Hide();
            using (AnaMenuForm menu = new AnaMenuForm(kullanici))
            {
                menu.ShowDialog();
            }
            Close();   // Ana menü kapanınca program da kapanır.
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            using (KayitForm kayit = new KayitForm())
            {
                // FORMLAR ARASI VERİ: Kayıt formundan yeni kullanıcı adı geri alınır.
                if (kayit.ShowDialog(this) == DialogResult.OK)
                {
                    txtKullaniciAdi.Text = kayit.KayitOlanKullaniciAdi;
                    txtSifre.Clear();
                    txtSifre.Focus();
                }
            }
        }
    }
}