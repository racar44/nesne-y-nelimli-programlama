using System;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class UyeIslemleriForm : Form
    {
        private readonly KutuphaneYoneticisi _yonetici;
        private int _seciliId = 0;

        private TextBox txtAdSoyad, txtTelefon, txtEmail;
        private DataGridView dgv;

        public UyeIslemleriForm(KutuphaneYoneticisi yonetici)
        {
            _yonetici = yonetici;
            ArayuzuOlustur();
            Listele();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Üye İşlemleri";
            this.Size = new System.Drawing.Size(700, 440);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Controls.Add(new Label { Text = "Ad Soyad:", Left = 20, Top = 22, Width = 80 });
            txtAdSoyad = new TextBox { Left = 105, Top = 20, Width = 180 };

            this.Controls.Add(new Label { Text = "Telefon:", Left = 20, Top = 57, Width = 80 });
            txtTelefon = new TextBox { Left = 105, Top = 55, Width = 180 };

            this.Controls.Add(new Label { Text = "E-posta:", Left = 20, Top = 92, Width = 80 });
            txtEmail = new TextBox { Left = 105, Top = 90, Width = 180 };

            var btnEkle = new Button { Text = "Kaydet", Left = 315, Top = 20, Width = 100, Height = 30 };
            var btnGuncelle = new Button { Text = "Güncelle", Left = 315, Top = 58, Width = 100, Height = 30 };
            var btnSil = new Button { Text = "Sil", Left = 315, Top = 96, Width = 100, Height = 30 };

            btnEkle.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtAdSoyad.Text)) return;
                _yonetici.UyeEkle(txtAdSoyad.Text.Trim(), txtTelefon.Text.Trim(), txtEmail.Text.Trim());
                Listele();
                Temizle();
            };

            btnGuncelle.Click += (s, e) =>
            {
                if (_seciliId == 0) return;
                _yonetici.UyeGuncelle(_seciliId, txtAdSoyad.Text.Trim(), txtTelefon.Text.Trim(), txtEmail.Text.Trim());
                Listele();
                Temizle();
            };

            btnSil.Click += (s, e) =>
            {
                if (_seciliId == 0) return;
                _yonetici.UyeSil(_seciliId);
                Listele();
                Temizle();
            };

            dgv = new DataGridView
            {
                Left = 20,
                Top = 145,
                Width = 645,
                Height = 235,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgv.CurrentRow != null)
                {
                    _seciliId = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
                    txtAdSoyad.Text = dgv.CurrentRow.Cells["AdSoyad"].Value?.ToString();
                    txtTelefon.Text = dgv.CurrentRow.Cells["Telefon"].Value?.ToString();
                    txtEmail.Text = dgv.CurrentRow.Cells["Email"].Value?.ToString();
                }
            };

            this.Controls.AddRange(new Control[] { txtAdSoyad, txtTelefon, txtEmail, btnEkle, btnGuncelle, btnSil, dgv });
        }

        private void Listele()
        {
            dgv.DataSource = _yonetici.Uyeler.Select(x => new { x.Id, x.AdSoyad, x.Telefon, x.Email }).ToList();
        }

        private void Temizle()
        {
            _seciliId = 0;
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();
        }
    }
}