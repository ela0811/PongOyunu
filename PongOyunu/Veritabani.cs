using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace PongOyunu
{
    // Tüm SQLite işlemleri bu sınıfta toplanmıştır.
    public static class Veritabani
    {
        // Veritabanı dosyası, programın .exe dosyasının yanında oluşturulur.
        private static readonly string dbYolu =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pong.db");

        private static string BaglantiCumlesi
        {
            get { return "Data Source=" + dbYolu + ";Version=3;"; }
        }

        // Program ilk açıldığında veritabanını ve tabloları oluşturur.
        public static void Olustur()
        {
            if (!File.Exists(dbYolu))
                SQLiteConnection.CreateFile(dbYolu);

            using (var baglanti = new SQLiteConnection(BaglantiCumlesi))
            {
                baglanti.Open();
                string sql = @"
                    CREATE TABLE IF NOT EXISTS Kullanicilar (
                        Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT NOT NULL UNIQUE,
                        Sifre        TEXT NOT NULL,
                        KayitTarihi  TEXT NOT NULL
                    );
                    CREATE TABLE IF NOT EXISTS Skorlar (
                        Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciId INTEGER NOT NULL,
                        Puan        INTEGER NOT NULL,
                        Seviye      INTEGER NOT NULL,
                        Sonuc       TEXT NOT NULL,
                        Tarih       TEXT NOT NULL,
                        FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id)
                    );";
                using (var komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.ExecuteNonQuery();
                }
            }
        }

        public static bool KullaniciVarMi(string kullaniciAdi)
        {
            using (var baglanti = new SQLiteConnection(BaglantiCumlesi))
            {
                baglanti.Open();
                string sql = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @ad";
                using (var komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", kullaniciAdi);
                    return Convert.ToInt32(komut.ExecuteScalar()) > 0;
                }
            }
        }

        // Yeni kullanıcı ekler. Kullanıcı adı zaten varsa false döner.
        public static bool KayitOl(string kullaniciAdi, string sifre)
        {
            if (KullaniciVarMi(kullaniciAdi))
                return false;

            using (var baglanti = new SQLiteConnection(BaglantiCumlesi))
            {
                baglanti.Open();
                string sql = "INSERT INTO Kullanicilar (KullaniciAdi, Sifre, KayitTarihi) " +
                             "VALUES (@ad, @sifre, @tarih)";
                using (var komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", kullaniciAdi);
                    komut.Parameters.AddWithValue("@sifre", sifre);
                    komut.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    komut.ExecuteNonQuery();
                }
            }
            return true;
        }

        // Bilgiler doğruysa Kullanici nesnesi, yanlışsa null döner.
        public static Kullanici GirisYap(string kullaniciAdi, string sifre)
        {
            using (var baglanti = new SQLiteConnection(BaglantiCumlesi))
            {
                baglanti.Open();
                string sql = "SELECT Id, KullaniciAdi, KayitTarihi FROM Kullanicilar " +
                             "WHERE KullaniciAdi = @ad AND Sifre = @sifre";
                using (var komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", kullaniciAdi);
                    komut.Parameters.AddWithValue("@sifre", sifre);
                    using (SQLiteDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            return new Kullanici
                            {
                                Id = Convert.ToInt32(okuyucu["Id"]),
                                KullaniciAdi = okuyucu["KullaniciAdi"].ToString(),
                                KayitTarihi = okuyucu["KayitTarihi"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        public static void SkorKaydet(int kullaniciId, int puan, int seviye, string sonuc)
        {
            using (var baglanti = new SQLiteConnection(BaglantiCumlesi))
            {
                baglanti.Open();
                string sql = "INSERT INTO Skorlar (KullaniciId, Puan, Seviye, Sonuc, Tarih) " +
                             "VALUES (@kid, @puan, @seviye, @sonuc, @tarih)";
                using (var komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@kid", kullaniciId);
                    komut.Parameters.AddWithValue("@puan", puan);
                    komut.Parameters.AddWithValue("@seviye", seviye);
                    komut.Parameters.AddWithValue("@sonuc", sonuc);
                    komut.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    komut.ExecuteNonQuery();
                }
            }
        }

        // Skor tablosu: giriş yapan kullanıcının skorları, en yüksek puandan düşüğe.
        public static DataTable SkorTablosu(int kullaniciId)
        {
            string sql = "SELECT Puan AS 'Puan', Seviye AS 'Seviye', Sonuc AS 'Sonuç', Tarih AS 'Tarih' " +
                         "FROM Skorlar WHERE KullaniciId = @kid " +
                         "ORDER BY Puan DESC, Tarih DESC";

            DataTable tablo = new DataTable();
            using (var baglanti = new SQLiteConnection(BaglantiCumlesi))
            {
                baglanti.Open();
                using (var komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@kid", kullaniciId);
                    using (var adaptor = new SQLiteDataAdapter(komut))
                    {
                        adaptor.Fill(tablo);
                    }
                }
            }
            return tablo;
        }

        // Grafik için kullanıcının bütün oyunları, oynanma sırasına göre.
        public static List<SkorKaydi> KullaniciSkorlari(int kullaniciId)
        {
            List<SkorKaydi> liste = new List<SkorKaydi>();
            using (var baglanti = new SQLiteConnection(BaglantiCumlesi))
            {
                baglanti.Open();
                string sql = "SELECT Puan, Seviye, Sonuc, Tarih FROM Skorlar " +
                             "WHERE KullaniciId = @kid ORDER BY Id";
                using (var komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@kid", kullaniciId);
                    using (SQLiteDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            liste.Add(new SkorKaydi
                            {
                                Puan = Convert.ToInt32(okuyucu["Puan"]),
                                Seviye = Convert.ToInt32(okuyucu["Seviye"]),
                                Sonuc = okuyucu["Sonuc"].ToString(),
                                Tarih = okuyucu["Tarih"].ToString()
                            });
                        }
                    }
                }
            }
            return liste;
        }

        public static int EnYuksekSkor(int kullaniciId)
        {
            return TekDegerGetir("SELECT IFNULL(MAX(Puan), 0) FROM Skorlar WHERE KullaniciId = @kid", kullaniciId);
        }

        public static int OyunSayisi(int kullaniciId)
        {
            return TekDegerGetir("SELECT COUNT(*) FROM Skorlar WHERE KullaniciId = @kid", kullaniciId);
        }

        private static int TekDegerGetir(string sql, int kullaniciId)
        {
            using (var baglanti = new SQLiteConnection(BaglantiCumlesi))
            {
                baglanti.Open();
                using (var komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@kid", kullaniciId);
                    return Convert.ToInt32(komut.ExecuteScalar());
                }
            }
        }
    }
}