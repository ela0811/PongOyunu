using System;
using System.Windows.Forms;

namespace PongOyunu
{
    // FORM 2: Yeni kullanıcı kaydı
    public partial class KayitForm : Form
    {
        // Kayıt başarılı olunca giriş formu bu özelliği okur (formlar arası veri alışverişi).
        public string KayitOlanKullaniciAdi { get; private set; }

        public KayitForm()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string ad = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;
            string sifreTekrar = txtSifreTekrar.Text;

            if (ad.Length < 3)
            {
                Uyar("Kullanıcı adı en az 3 karakter olmalıdır.");
                txtKullaniciAdi.Focus();
                return;
            }
            if (sifre.Length < 4)
            {
                Uyar("Şifre en az 4 karakter olmalıdır.");
                txtSifre.Focus();
                return;
            }
            if (sifre != sifreTekrar)
            {
                Uyar("Şifreler birbiriyle uyuşmuyor.");
                txtSifreTekrar.Clear();
                txtSifreTekrar.Focus();
                return;
            }

            if (!Veritabani.KayitOl(ad, sifre))
            {
                Uyar("Bu kullanıcı adı zaten alınmış. Başka bir ad deneyin.");
                txtKullaniciAdi.Focus();
                return;
            }

            DosyaIslemleri.LogYaz("Yeni kullanıcı kaydoldu: " + ad);
            MessageBox.Show("Kayıt başarılı! Şimdi giriş yapabilirsiniz.", "Kayıt",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            KayitOlanKullaniciAdi = ad;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void Uyar(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}