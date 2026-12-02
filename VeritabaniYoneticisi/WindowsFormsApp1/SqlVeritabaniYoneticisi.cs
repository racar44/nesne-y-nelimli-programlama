using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace WindowsFormsApp1
{
    public class SqlVeritabaniYoneticisi
    {
        private readonly string _connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=KutuphaneOtomasyonDB;Integrated Security=True;TrustServerCertificate=True;";

        public List<Kitap> Kitaplar { get; private set; } = new List<Kitap>();
        public List<Uye> Uyeler { get; private set; } = new List<Uye>();
        public List<Odunc> Oduncler { get; private set; } = new List<Odunc>();

        public SqlVeritabaniYoneticisi()
        {
            VeritabaniVeTablolariHazirla();
            VerileriYukle();
        }

        private void VeritabaniVeTablolariHazirla()
        {
            string masterConn = @"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True;TrustServerCertificate=True;";
            using (var conn = new SqlConnection(masterConn))
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "IF DB_ID('KutuphaneOtomasyonDB') IS NULL CREATE DATABASE KutuphaneOtomasyonDB;", conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            string sql = @"
                IF OBJECT_ID('Kitaplar', 'U') IS NULL
                CREATE TABLE Kitaplar (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Ad NVARCHAR(150) NOT NULL,
                    Yazar NVARCHAR(120),
                    Kategori NVARCHAR(80),
                    StokAdedi INT NOT NULL,
                    OduncAlinmaSayisi INT NOT NULL DEFAULT 0
                );

                IF OBJECT_ID('Uyeler', 'U') IS NULL
                CREATE TABLE Uyeler (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    AdSoyad NVARCHAR(120) NOT NULL,
                    Telefon NVARCHAR(30),
                    Email NVARCHAR(120)
                );

                IF OBJECT_ID('Oduncler', 'U') IS NULL
                CREATE TABLE Oduncler (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    KitapId INT NOT NULL,
                    KitapAd NVARCHAR(150) NOT NULL,
                    UyeId INT NOT NULL,
                    UyeAdSoyad NVARCHAR(120) NOT NULL,
                    VerilisTarihi DATETIME NOT NULL,
                    IadeTarihi DATETIME NULL,
                    IadeEdildiMi BIT NOT NULL DEFAULT 0
                );";

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void VerileriYukle()
        {
            Kitaplar.Clear();
            Uyeler.Clear();
            Oduncler.Clear();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                using (var cmd = new SqlCommand("SELECT Id, Ad, Yazar, Kategori, StokAdedi, OduncAlinmaSayisi FROM Kitaplar", conn))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Kitaplar.Add(new Kitap(
                            dr.GetInt32(0), dr.GetString(1),
                            dr.IsDBNull(2) ? "" : dr.GetString(2),
                            dr.IsDBNull(3) ? "" : dr.GetString(3),
                            dr.GetInt32(4), dr.GetInt32(5)));
                    }
                }

                using (var cmd = new SqlCommand("SELECT Id, AdSoyad, Telefon, Email FROM Uyeler", conn))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Uyeler.Add(new Uye(
                            dr.GetInt32(0), dr.GetString(1),
                            dr.IsDBNull(2) ? "" : dr.GetString(2),
                            dr.IsDBNull(3) ? "" : dr.GetString(3)));
                    }
                }

                using (var cmd = new SqlCommand("SELECT Id, KitapId, KitapAd, UyeId, UyeAdSoyad, VerilisTarihi, IadeTarihi, IadeEdildiMi FROM Oduncler", conn))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var o = new Odunc(
                            dr.GetInt32(0), dr.GetInt32(1), dr.GetString(2),
                            dr.GetInt32(3), dr.GetString(4), dr.GetDateTime(5));
                        if (!dr.IsDBNull(6)) o.IadeTarihi = dr.GetDateTime(6);
                        o.IadeEdildiMi = dr.GetBoolean(7);
                        Oduncler.Add(o);
                    }
                }
            }

            if (Kitaplar.Count == 0 && Uyeler.Count == 0)
            {
                KitapEkle("Suç ve Ceza", "Dostoyevski", "Roman", 4);
                KitapEkle("1984", "George Orwell", "Bilim Kurgu", 3);
                UyeEkle("Ravza Acar", "05551112233", "ravza@ornek.com");
            }
        }

        public void KitapEkle(string ad, string yazar, string kategori, int stok)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO Kitaplar (Ad, Yazar, Kategori, StokAdedi, OduncAlinmaSayisi) VALUES (@Ad, @Yazar, @Kategori, @Stok, 0)", conn);
                cmd.Parameters.AddWithValue("@Ad", ad);
                cmd.Parameters.AddWithValue("@Yazar", yazar);
                cmd.Parameters.AddWithValue("@Kategori", kategori);
                cmd.Parameters.AddWithValue("@Stok", stok);
                cmd.ExecuteNonQuery();
            }
            VerileriYukle();
        }

        public void KitapGuncelle(int id, string ad, string yazar, string kategori, int stok)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "UPDATE Kitaplar SET Ad=@Ad, Yazar=@Yazar, Kategori=@Kategori, StokAdedi=@Stok WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Ad", ad);
                cmd.Parameters.AddWithValue("@Yazar", yazar);
                cmd.Parameters.AddWithValue("@Kategori", kategori);
                cmd.Parameters.AddWithValue("@Stok", stok);
                cmd.ExecuteNonQuery();
            }
            VerileriYukle();
        }

        public void KitapSil(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Kitaplar WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
            VerileriYukle();
        }

        public void UyeEkle(string adSoyad, string telefon, string email)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO Uyeler (AdSoyad, Telefon, Email) VALUES (@AdSoyad, @Telefon, @Email)", conn);
                cmd.Parameters.AddWithValue("@AdSoyad", adSoyad);
                cmd.Parameters.AddWithValue("@Telefon", telefon);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.ExecuteNonQuery();
            }
            VerileriYukle();
        }

        public void UyeGuncelle(int id, string adSoyad, string telefon, string email)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "UPDATE Uyeler SET AdSoyad=@AdSoyad, Telefon=@Telefon, Email=@Email WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@AdSoyad", adSoyad);
                cmd.Parameters.AddWithValue("@Telefon", telefon);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.ExecuteNonQuery();
            }
            VerileriYukle();
        }

        public void UyeSil(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Uyeler WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
            VerileriYukle();
        }

        public string OduncVer(int kitapId, int uyeId)
        {
            VerileriYukle();
            var kitap = Kitaplar.FirstOrDefault(x => x.Id == kitapId);
            var uye = Uyeler.FirstOrDefault(x => x.Id == uyeId);
            if (kitap == null || uye == null) return "Kitap veya üye seçilemedi.";
            if (kitap.StokAdedi <= 0) return "Bu kitabın stoğu kalmadı!";

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO Oduncler (KitapId, KitapAd, UyeId, UyeAdSoyad, VerilisTarihi, IadeEdildiMi) VALUES (@KitapId, @KitapAd, @UyeId, @UyeAdSoyad, @Tarih, 0);" +
                    "UPDATE Kitaplar SET StokAdedi = StokAdedi - 1, OduncAlinmaSayisi = OduncAlinmaSayisi + 1 WHERE Id = @KitapId;", conn);
                cmd.Parameters.AddWithValue("@KitapId", kitap.Id);
                cmd.Parameters.AddWithValue("@KitapAd", kitap.Ad);
                cmd.Parameters.AddWithValue("@UyeId", uye.Id);
                cmd.Parameters.AddWithValue("@UyeAdSoyad", uye.AdSoyad);
                cmd.Parameters.AddWithValue("@Tarih", DateTime.Now);
                cmd.ExecuteNonQuery();
            }
            VerileriYukle();
            return "Ödünç verildi.";
        }

        public string IadeAl(int oduncId)
        {
            VerileriYukle();
            var odunc = Oduncler.FirstOrDefault(x => x.Id == oduncId);
            if (odunc == null) return "Kayıt bulunamadı.";
            if (odunc.IadeEdildiMi) return "Zaten iade edilmiş.";

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "UPDATE Oduncler SET IadeEdildiMi = 1, IadeTarihi = @Tarih WHERE Id = @Id;" +
                    "UPDATE Kitaplar SET StokAdedi = StokAdedi + 1 WHERE Id = @KitapId;", conn);
                cmd.Parameters.AddWithValue("@Id", odunc.Id);
                cmd.Parameters.AddWithValue("@KitapId", odunc.KitapId);
                cmd.Parameters.AddWithValue("@Tarih", DateTime.Now);
                cmd.ExecuteNonQuery();
            }
            VerileriYukle();
            return "İade alındı.";
        }

        public Kitap EnCokOduncAlinanKitap()
        {
            return Kitaplar.OrderByDescending(x => x.OduncAlinmaSayisi).FirstOrDefault();
        }
    }
}