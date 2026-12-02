using System;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class OduncIslemleriForm : Form
    {
        private readonly KutuphaneYoneticisi _yonetici;
        private ComboBox cmbKitap, cmbUye;
        private DataGridView dgv;

        public OduncIslemleriForm(KutuphaneYoneticisi yonetici)
        {
            _yonetici = yonetici;
            ArayuzuOlustur();
            VerileriYukle();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Ödünç Alma ve İade İşlemleri";
            this.Size = new System.Drawing.Size(760, 440);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Controls.Add(new Label { Text = "Kitap:", Left = 20, Top = 24, Width = 60 });
            cmbKitap = new ComboBox { Left = 85, Top = 20, Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };

            this.Controls.Add(new Label { Text = "Üye:", Left = 325, Top = 24, Width = 50 });
            cmbUye = new ComboBox { Left = 380, Top = 20, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            var btnOduncVer = new Button { Text = "Ödünç Ver", Left = 20, Top = 62, Width = 130, Height = 34 };
            var btnIadeAl = new Button { Text = "İade Al", Left = 165, Top = 62, Width = 130, Height = 34 };

            btnOduncVer.Click += (s, e) =>
            {
                if (cmbKitap.SelectedValue == null || cmbUye.SelectedValue == null) return;
                MessageBox.Show(_yonetici.OduncVer((int)cmbKitap.SelectedValue, (int)cmbUye.SelectedValue));
                VerileriYukle();
            };

            btnIadeAl.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                int id = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
                MessageBox.Show(_yonetici.IadeAl(id));
                VerileriYukle();
            };

            dgv = new DataGridView
            {
                Left = 20,
                Top = 115,
                Width = 705,
                Height = 265,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            this.Controls.AddRange(new Control[] { cmbKitap, cmbUye, btnOduncVer, btnIadeAl, dgv });
        }

        private void VerileriYukle()
        {
            cmbKitap.DataSource = null;
            cmbKitap.DataSource = _yonetici.Kitaplar.ToList();
            cmbKitap.DisplayMember = "Ad";
            cmbKitap.ValueMember = "Id";

            cmbUye.DataSource = null;
            cmbUye.DataSource = _yonetici.Uyeler.ToList();
            cmbUye.DisplayMember = "AdSoyad";
            cmbUye.ValueMember = "Id";

            dgv.DataSource = null;
            dgv.DataSource = _yonetici.Oduncler.Select(x => new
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