using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class RaporlarForm : Form
    {
        private readonly KutuphaneYoneticisi _yonetici;
        private ComboBox cmbDurum;
        private TextBox txtAra;
        private Label lblEnCok;
        private DataGridView dgv;

        public RaporlarForm(KutuphaneYoneticisi yonetici)
        {
            _yonetici = yonetici;
            ArayuzuOlustur();
            EnCokKitapGuncelle();
            Filtrele();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Raporlar";
            this.Size = new System.Drawing.Size(760, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Controls.Add(new Label { Text = "Durum:", Left = 20, Top = 24, Width = 55 });
            cmbDurum = new ComboBox { Left = 80, Top = 20, Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDurum.Items.AddRange(new object[] { "Tümü", "Ödünçte", "İade Edildi" });
            cmbDurum.SelectedIndex = 0;

            this.Controls.Add(new Label { Text = "Kitap/Üye:", Left = 235, Top = 24, Width = 75 });
            txtAra = new TextBox { Left = 315, Top = 22, Width = 170 };

            var btnFiltrele = new Button { Text = "Filtrele", Left = 500, Top = 20, Width = 100, Height = 28 };
            btnFiltrele.Click += (s, e) =>
            {
                Filtrele();
                EnCokKitapGuncelle();
            };

            lblEnCok = new Label
            {
                Left = 20,
                Top = 62,
                Width = 680,
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold)
            };

            dgv = new DataGridView
            {
                Left = 20,
                Top = 100,
                Width = 705,
                Height = 290,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            this.Controls.AddRange(new Control[] { cmbDurum, txtAra, btnFiltrele, lblEnCok, dgv });
        }

        private void EnCokKitapGuncelle()
        {
            var enCok = _yonetici.EnCokOduncAlinanKitap();
            lblEnCok.Text = enCok != null
                ? $"En Çok Ödünç Alınan Kitap: {enCok.Ad} ({enCok.OduncAlinmaSayisi} kez)"
                : "En Çok Ödünç Alınan Kitap: Yok";
        }

        private void Filtrele()
        {
            var sorgu = _yonetici.Oduncler.AsEnumerable();
            string durum = cmbDurum.SelectedItem?.ToString();
            string arama = txtAra.Text.Trim().ToLower();

            if (durum == "Ödünçte") sorgu = sorgu.Where(x => !x.IadeEdildiMi);
            else if (durum == "İade Edildi") sorgu = sorgu.Where(x => x.IadeEdildiMi);

            if (!string.IsNullOrWhiteSpace(arama))
                sorgu = sorgu.Where(x => x.KitapAd.ToLower().Contains(arama) || x.UyeAdSoyad.ToLower().Contains(arama));

            dgv.DataSource = sorgu.Select(x => new
            {
                x.Id,
                x.KitapAd,
                x.UyeAdSoyad,
                x.VerilisTarihi,
                x.IadeTarihi,
                Durum = x.IadeEdildiMi ? "İade Edildi" : "Ödünçte"
            }).ToList();
        }
    }
}