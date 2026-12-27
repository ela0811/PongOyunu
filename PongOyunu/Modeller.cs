namespace PongOyunu
{
    // Giriş yapan kullanıcının bilgileri. Formlar arasında bu nesne taşınır.
    public class Kullanici
    {
        public int Id { get; set; }
        public string KullaniciAdi { get; set; }
        public string KayitTarihi { get; set; }
    }

    // Veritabanındaki tek bir skor kaydı (grafik için kullanılır).
    public class SkorKaydi
    {
        public int Puan { get; set; }
        public int Seviye { get; set; }
        public string Sonuc { get; set; }
        public string Tarih { get; set; }
    }

    // Oyun formu kapanırken ana menüye geri gönderdiği sonuç.
    public class OyunSonucu
    {
        public int Puan { get; set; }
        public int UlasilanSeviye { get; set; }
        public string Durum { get; set; }   // "Kazandı", "Kaybetti" veya "Yarıda Bıraktı"
    }
}