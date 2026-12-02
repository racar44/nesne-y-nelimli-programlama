using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly KutuphaneYoneticisi _yonetici;

        public Form1()
        {
            InitializeComponent();
            _yonetici = new KutuphaneYoneticisi();
            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Kütüphane Otomasyonu - Ana Form";
            this.Size = new System.Drawing.Size(360, 320);
            this.StartPosition = FormStartPosition.CenterScreen;

            string[] basliklar = { "Kitap İşlemleri", "Üye İşlemleri", "Ödünç İşlemleri", "Raporlar" };
            EventHandler[] olaylar =
            {
                (s, e) => { using (var f = new KitapIslemleriForm(_yonetici)) f.ShowDialog(); },
                (s, e) => { using (var f = new UyeIslemleriForm(_yonetici)) f.ShowDialog(); },
                (s, e) => { using (var f = new OduncIslemleriForm(_yonetici)) f.ShowDialog(); },
                (s, e) => { using (var f = new RaporlarForm(_yonetici)) f.ShowDialog(); }
            };

            for (int i = 0; i < basliklar.Length; i++)
            {
                var btn = new Button
                {
                    Text = basliklar[i],
                    Left = 60,
                    Top = 30 + (i * 55),
                    Width = 220,
                    Height = 40
                };
                btn.Click += olaylar[i];
                this.Controls.Add(btn);
            }
        }
    }
}