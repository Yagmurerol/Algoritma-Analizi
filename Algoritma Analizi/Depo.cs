using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Xml.Serialization;

namespace Algoritma_Analizi
{
    public class Kullanici
    {
        public string KullaniciAdi { get; set; }
        public string AdSoyad { get; set; }
        public string SifreHash { get; set; }
        public bool Yonetici { get; set; }
    }

    public class Film
    {
        public string Ad { get; set; }
        public string Yonetmen { get; set; }
        public string Konu { get; set; }
        public string Oyuncular { get; set; }
        public string Salon { get; set; }

        public override string ToString()
        {
            return Ad + (string.IsNullOrEmpty(Salon) ? "" : " (" + Salon + ")");
        }
    }

    public class Rezervasyon
    {
        public string KullaniciAdi { get; set; }
        public string AdSoyad { get; set; }
        public string Film { get; set; }
        public string Salon { get; set; }
        public string Seans { get; set; }
        public DateTime Tarih { get; set; }
        public string Koltuk { get; set; }
        public int Ucret { get; set; }

        public override string ToString()
        {
            return Tarih.ToString("dd.MM.yyyy") + " " + Seans + " | " + Film + " | " + Salon + " | " + Koltuk + " | " + AdSoyad + " | " + Ucret + " TL";
        }
    }

    public class Veri
    {
        public List<Kullanici> Kullanicilar { get; set; } = new List<Kullanici>();
        public List<Film> Filmler { get; set; } = new List<Film>();
        public List<Rezervasyon> Rezervasyonlar { get; set; } = new List<Rezervasyon>();
    }

    /// <summary>Verileri kullanıcının AppData klasöründeki tek bir XML dosyasında saklar.</summary>
    public static class Depo
    {
        public const string YoneticiAdi = "Admin";
        public const int EnKisaSifre = 8;

        private const int Tekrar = 600000;
        private static readonly string Dosya = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SinemaRezervasyon", "veri.xml");

        public static readonly Veri Veri = Yukle();

        /// <summary>Oturumu açık olan kullanıcı.</summary>
        public static Kullanici Aktif { get; set; }

        private static Veri Yukle()
        {
            if (File.Exists(Dosya))
            {
                using (var akis = File.OpenRead(Dosya))
                    return (Veri)new XmlSerializer(typeof(Veri)).Deserialize(akis);
            }

            var veri = new Veri();
            foreach (var ad in new[] { "Uykucu", "Yan Yana", "Evcil Hayvanlar Yolda", "İbi:Uzay Görevi", "Ölüme Koşan Adam" })
                veri.Filmler.Add(new Film { Ad = ad });
            return veri;
        }

        public static void Kaydet()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Dosya));

            // Önce geçici dosyaya yazılır; yazma yarıda kalırsa eski veri bozulmaz
            var gecici = Dosya + ".tmp";
            using (var akis = File.Create(gecici))
                new XmlSerializer(typeof(Veri)).Serialize(akis, Veri);
            if (File.Exists(Dosya)) File.Replace(gecici, Dosya, null);
            else File.Move(gecici, Dosya);
        }

        public static Kullanici Bul(string kullaniciAdi)
        {
            return Veri.Kullanicilar.FirstOrDefault(k =>
                string.Equals(k.KullaniciAdi, kullaniciAdi, StringComparison.OrdinalIgnoreCase));
        }

        /// <returns>Hata mesajı; kayıt başarılıysa null.</returns>
        public static string KullaniciEkle(string kullaniciAdi, string adSoyad, string sifre, bool yonetici = false)
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi)) return "Kullanıcı adı boş olamaz.";
            if (sifre.Length < EnKisaSifre) return "Şifre en az " + EnKisaSifre + " karakter olmalı.";
            if (Bul(kullaniciAdi) != null) return "Bu kullanıcı adı alınmış.";
            if (!yonetici && string.Equals(kullaniciAdi, YoneticiAdi, StringComparison.OrdinalIgnoreCase))
                return "Bu kullanıcı adı yöneticiye ayrılmış.";

            Veri.Kullanicilar.Add(new Kullanici
            {
                KullaniciAdi = kullaniciAdi, AdSoyad = adSoyad, SifreHash = Hashle(sifre), Yonetici = yonetici
            });
            Kaydet();
            return null;
        }

        public static bool SifreDogru(Kullanici kullanici, string sifre)
        {
            var parca = kullanici.SifreHash.Split(':');
            var beklenen = Convert.FromBase64String(parca[1]);
            var hesaplanan = Turet(sifre, Convert.FromBase64String(parca[0]));
            var fark = 0;
            for (var i = 0; i < beklenen.Length; i++) fark |= beklenen[i] ^ hesaplanan[i];
            return fark == 0;
        }

        public static IEnumerable<string> DoluKoltuklar(string film, string salon, string seans, DateTime tarih)
        {
            return Veri.Rezervasyonlar
                .Where(r => r.Film == film && r.Salon == salon && r.Seans == seans && r.Tarih.Date == tarih.Date)
                .Select(r => r.Koltuk);
        }

        private static string Hashle(string sifre)
        {
            var tuz = new byte[16];
            using (var uretec = RandomNumberGenerator.Create()) uretec.GetBytes(tuz);
            return Convert.ToBase64String(tuz) + ":" + Convert.ToBase64String(Turet(sifre, tuz));
        }

        private static byte[] Turet(string sifre, byte[] tuz)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(sifre, tuz, Tekrar, HashAlgorithmName.SHA256))
                return pbkdf2.GetBytes(32);
        }
    }
}
