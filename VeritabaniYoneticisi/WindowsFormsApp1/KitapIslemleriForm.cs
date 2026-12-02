using System;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class KitapIslemleriForm : Form
    {
        private readonly KutuphaneYoneticisi _yonetici;
        private int _seciliId = 0;

        private TextBox txtAd, txtYazar, txtKategori, txtArama;
        private NumericUpDown numStok;
        private DataGridView dgv;

        public KitapIslemleriForm(KutuphaneYoneticisi yonetici)
        {
          
            _yonetici = yonetici;
            ArayuzuOlustur();
            Listele();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Kitap İşlemleri";
            this.Size = new System.Drawing.Size(760, 480);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Controls.Add(new Label { Text = "Kitap Adı:", Left = 20, Top = 22, Width = 80 });
            txtAd = new TextBox { Left = 105, Top = 20, Width = 170 };

            this.Controls.Add(new Label { Text = "Yazar:", Left = 20, Top = 57, Width = 80 });
            txtYazar = new TextBox { Left = 105, Top = 55, Width = 170 };

            this.Controls.Add(new Label { Text = "Kategori:", Left = 20, Top = 92, Width = 80 });
            txtKategori = new TextBox { Left = 105, Top = 90, Width = 170 };

            this.Controls.Add(new Label { Text = "Stok:", Left = 20, Top = 127, Width = 80 });
            numStok = new NumericUpDown { Left = 105, Top = 125, Width = 80, Minimum = 0, Maximum = 9999, Value = 1 };

            var btnEkle = new Button { Text = "Ekle", Left = 295, Top = 20, Width = 100, Height = 30 };
            var btnGuncelle = new Button { Text = "Güncelle", Left = 295, Top = 58, Width = 100, Height = 30 };
            var btnSil = new Button { Text = "Sil", Left = 295, Top = 96, Width = 100, Height = 30 };

            btnEkle.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtAd.Text)) return;
                _yonetici.KitapEkle(txtAd.Text.Trim(), txtYazar.Text.Trim(), txtKategori.Text.Trim(), (int)numStok.Value);
                Listele(txtArama.Text);
                Temizle();
            };

            btnGuncelle.Click += (s, e) =>
            {
                if (_seciliId == 0) return;
                _yonetici.KitapGuncelle(_seciliId, txtAd.Text.Trim(), txtYazar.Text.Trim(), txtKategori.Text.Trim(), (int)numStok.Value);
                Listele(txtArama.Text);
                Temizle();
            };

            btnSil.Click += (s, e) =>
            {
                if (_seciliId == 0) return;
                _yonetici.KitapSil(_seciliId);
                Listele(txtArama.Text);
                Temizle();
            };

            this.Controls.Add(new Label { Text = "Ara:", Left = 430, Top = 24, Width = 40 });
            txtArama = new TextBox { Left = 475, Top = 22, Width = 160 };
            var btnAra = new Button { Text = "Ara", Left = 645, Top = 20, Width = 80, Height = 28 };
            btnAra.Click += (s, e) => Listele(txtArama.Text);

            dgv = new DataGridView
            {
                Left = 20,
                Top = 170,
                Width = 705,
                Height = 250,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgv.CurrentRow != null)
                {
                    _seciliId = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
                    txtAd.Text = dgv.CurrentRow.Cells["Ad"].Value?.ToString();
                    txtYazar.Text = dgv.CurrentRow.Cells["Yazar"].Value?.ToString();
                    txtKategori.Text = dgv.CurrentRow.Cells["Kategori"].Value?.ToString();
                    numStok.Value = Convert.ToDecimal(dgv.CurrentRow.Cells["StokAdedi"].Value);
                }
            };

            this.Controls.AddRange(new Control[] { txtAd, txtYazar, txtKategori, numStok, btnEkle, btnGuncelle, btnSil, txtArama, btnAra, dgv });
        }

        private void Listele(string filtre = "")
        {
            var liste = _yonetici.Kitaplar.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(filtre))
            {
                filtre = filtre.ToLower();
                liste = liste.Where(x =>
                    x.Ad.ToLower().Contains(filtre) ||
                    x.Yazar.ToLower().Contains(filtre) ||
                    x.Kategori.ToLower().Contains(filtre));
            }
            dgv.DataSource = liste.Select(x => new { x.Id, x.Ad, x.Yazar, x.Kategori, x.StokAdedi, x.OduncAlinmaSayisi }).ToList();
        }

        private void Temizle()
        {
            _seciliId = 0;
            txtAd.Clear();
            txtYazar.Clear();
            txtKategori.Clear();
            numStok.Value = 1;
        }
    }
}