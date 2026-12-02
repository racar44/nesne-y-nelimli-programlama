using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace WindowsFormsApp1
{
    public class Kitap
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Yazar { get; set; }
        public string Kategori { get; set; }
        public int StokAdedi { get; set; }
        public int OduncAlinmaSayisi { get; set; }

        public Kitap() { }

        public Kitap(int id, string ad, string yazar, string kategori, int stokAdedi, int oduncAlinmaSayisi = 0)
        {
            Id = id;
            Ad = ad;
            Yazar = yazar;
            Kategori = kategori;
            StokAdedi = stokAdedi;
            OduncAlinmaSayisi = oduncAlinmaSayisi;
        }
    }

    public class Uye
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }

        public Uye() { }

        public Uye(int id, string adSoyad, string telefon, string email)
        {
            Id = id;
            AdSoyad = adSoyad;
            Telefon = telefon;
            Email = email;
        }
    }

    public class Odunc
    {
        public int Id { get; set; }
        public int KitapId { get; set; }
        public string KitapAd { get; set; }
        public int UyeId { get; set; }
        public string UyeAdSoyad { get; set; }
        public DateTime VerilisTarihi { get; set; }
        public DateTime? IadeTarihi { get; set; }
        public bool IadeEdildiMi { get; set; }

        public Odunc() { }

        public Odunc(int id, int kitapId, string kitapAd, int uyeId, string uyeAdSoyad, DateTime verilisTarihi)
        {
            Id = id;
            KitapId = kitapId;
            KitapAd = kitapAd;
            UyeId = uyeId;
            UyeAdSoyad = uyeAdSoyad;
            VerilisTarihi = verilisTarihi;
            IadeTarihi = null;
            IadeEdildiMi = false;
        }
    }

    public class KutuphaneYoneticisi
    {
        private readonly string _dosyaYolu = "kutuphane_verisi.txt";

        public List<Kitap> Kitaplar { get; private set; }
        public List<Uye> Uyeler { get; private set; }
        public List<Odunc> Oduncler { get; private set; }

        public KutuphaneYoneticisi()
        {
            Kitaplar = new List<Kitap>();
            Uyeler = new List<Uye>();
            Oduncler = new List<Odunc>();
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            if (!File.Exists(_dosyaYolu))
            {
                OrnekVeriEkle();
                VerileriKaydet();
                return;
            }

            foreach (string satir in File.ReadAllLines(_dosyaYolu))
            {
                if (string.IsNullOrWhiteSpace(satir)) continue;
                string[] p = satir.Split('|');
                if (p[0] == "KITAP" && p.Length >= 7)
                {
                    Kitaplar.Add(new Kitap(
                        int.Parse(p[1]), p[2], p[3], p[4],
                        int.Parse(p[5]), int.Parse(p[6])));
                }
                else if (p[0] == "UYE" && p.Length >= 5)
                {
                    Uyeler.Add(new Uye(
                        int.Parse(p[1]), p[2], p[3], p[4]));
                }
                else if (p[0] == "ODUNC" && p.Length >= 8)
                {
                    var o = new Odunc(
                        int.Parse(p[1]), int.Parse(p[2]), p[3],
                        int.Parse(p[4]), p[5], DateTime.Parse(p[6]));
                    o.IadeEdildiMi = bool.Parse(p[7]);
                    if (p.Length >= 9 && DateTime.TryParse(p[8], out DateTime iadeDt))
                        o.IadeTarihi = iadeDt;
                    Oduncler.Add(o);
                }
            }
        }

        private void OrnekVeriEkle()
        {
            Kitaplar.Add(new Kitap(1, "Suç ve Ceza", "Dostoyevski", "Roman", 4, 3));
            Kitaplar.Add(new Kitap(2, "1984", "George Orwell", "Bilim Kurgu", 3, 5));
            Kitaplar.Add(new Kitap(3, "Nutuk", "M. Kemal Atatürk", "Tarih", 5, 2));

            Uyeler.Add(new Uye(1, "Ravza Acar", "05551112233", "ravza@ornek.com"));
            Uyeler.Add(new Uye(2, "Ahmet Yılmaz", "05554445566", "ahmet@ornek.com"));

            Oduncler.Add(new Odunc(1, 2, "1984", 1, "Ravza Acar", DateTime.Now.AddDays(-4)));
        }

        public void VerileriKaydet()
        {
            var satirlar = new List<string>();
            foreach (var k in Kitaplar)
                satirlar.Add($"KITAP|{k.Id}|{k.Ad}|{k.Yazar}|{k.Kategori}|{k.StokAdedi}|{k.OduncAlinmaSayisi}");
            foreach (var u in Uyeler)
                satirlar.Add($"UYE|{u.Id}|{u.AdSoyad}|{u.Telefon}|{u.Email}");
            foreach (var o in Oduncler)
                satirlar.Add($"ODUNC|{o.Id}|{o.KitapId}|{o.KitapAd}|{o.UyeId}|{o.UyeAdSoyad}|{o.VerilisTarihi:O}|{o.IadeEdildiMi}|{o.IadeTarihi?.ToString("O") ?? ""}");

            File.WriteAllLines(_dosyaYolu, satirlar);
        }

        public void KitapEkle(string ad, string yazar, string kategori, int stok)
        {
            int id = Kitaplar.Count > 0 ? Kitaplar.Max(x => x.Id) + 1 : 1;
            Kitaplar.Add(new Kitap(id, ad, yazar, kategori, stok));
            VerileriKaydet();
        }

        public void KitapGuncelle(int id, string ad, string yazar, string kategori, int stok)
        {
            var k = Kitaplar.FirstOrDefault(x => x.Id == id);
            if (k == null) return;
            k.Ad = ad;
            k.Yazar = yazar;
            k.Kategori = kategori;
            k.StokAdedi = stok;
            VerileriKaydet();
        }

        public void KitapSil(int id)
        {
            var k = Kitaplar.FirstOrDefault(x => x.Id == id);
            if (k == null) return;
            Kitaplar.Remove(k);
            VerileriKaydet();
        }

        public void UyeEkle(string adSoyad, string telefon, string email)
        {
            int id = Uyeler.Count > 0 ? Uyeler.Max(x => x.Id) + 1 : 1;
            Uyeler.Add(new Uye(id, adSoyad, telefon, email));
            VerileriKaydet();
        }

        public void UyeGuncelle(int id, string adSoyad, string telefon, string email)
        {
            var u = Uyeler.FirstOrDefault(x => x.Id == id);
            if (u == null) return;
            u.AdSoyad = adSoyad;
            u.Telefon = telefon;
            u.Email = email;
            VerileriKaydet();
        }

        public void UyeSil(int id)
        {
            var u = Uyeler.FirstOrDefault(x => x.Id == id);
            if (u == null) return;
            Uyeler.Remove(u);
            VerileriKaydet();
        }

        public string OduncVer(int kitapId, int uyeId)
        {
            var kitap = Kitaplar.FirstOrDefault(x => x.Id == kitapId);
            var uye = Uyeler.FirstOrDefault(x => x.Id == uyeId);
            if (kitap == null || uye == null) return "Kitap veya üye seçilemedi.";
            if (kitap.StokAdedi <= 0) return "Bu kitabın stoğu kalmadı!";

            int id = Oduncler.Count > 0 ? Oduncler.Max(x => x.Id) + 1 : 1;
            Oduncler.Add(new Odunc(id, kitap.Id, kitap.Ad, uye.Id, uye.AdSoyad, DateTime.Now));
            kitap.StokAdedi -= 1;
            kitap.OduncAlinmaSayisi += 1;
            VerileriKaydet();
            return "Ödünç verildi.";
        }

        public string IadeAl(int oduncId)
        {
            var odunc = Oduncler.FirstOrDefault(x => x.Id == oduncId);
            if (odunc == null) return "Kayıt bulunamadı.";
            if (odunc.IadeEdildiMi) return "Zaten iade edilmiş.";

            odunc.IadeEdildiMi = true;
            odunc.IadeTarihi = DateTime.Now;

            var kitap = Kitaplar.FirstOrDefault(x => x.Id == odunc.KitapId);
            if (kitap != null) kitap.StokAdedi += 1;

            VerileriKaydet();
            return "İade alındı.";
        }

        public Kitap EnCokOduncAlinanKitap()
        {
            return Kitaplar.OrderByDescending(x => x.OduncAlinmaSayisi).FirstOrDefault();
        }
    }
}