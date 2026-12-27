using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

namespace PongOyunu
{
    // Dosyalama işlemleri: oyun geçmişi (log) ve skorları CSV dosyasına aktarma.
    public static class DosyaIslemleri
    {
        private static readonly string logDosyasi =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "oyun_gecmisi.txt");

        // Her önemli olayı (giriş, kayıt, oyun sonucu) tarihiyle birlikte dosyaya ekler.
        public static void LogYaz(string mesaj)
        {
            string satir = "[" + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + "] " + mesaj;
            File.AppendAllText(logDosyasi, satir + Environment.NewLine, Encoding.UTF8);
        }

        // Log dosyasının son satırlarını okur.
        public static string SonLoglariOku(int satirSayisi)
        {
            if (!File.Exists(logDosyasi))
                return "Henüz kayıt yok.";

            string[] satirlar = File.ReadAllLines(logDosyasi, Encoding.UTF8);
            return string.Join(Environment.NewLine, satirlar.Skip(Math.Max(0, satirlar.Length - satirSayisi)));
        }

        // DataTable içeriğini Excel'de açılabilen bir CSV dosyasına yazar.
        public static void SkorlariDisaAktar(DataTable tablo, string dosyaYolu)
        {
            using (StreamWriter yazici = new StreamWriter(dosyaYolu, false, new UTF8Encoding(true)))
            {
                string[] basliklar = tablo.Columns.Cast<DataColumn>()
                                          .Select(s => s.ColumnName).ToArray();
                yazici.WriteLine(string.Join(";", basliklar));

                foreach (DataRow satir in tablo.Rows)
                {
                    string[] degerler = satir.ItemArray.Select(d => Convert.ToString(d)).ToArray();
                    yazici.WriteLine(string.Join(";", degerler));
                }
            }
        }
    }
}