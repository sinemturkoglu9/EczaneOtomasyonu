using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using EczaneOtomasyonu.Business;

namespace EczaneOtomasyonu
{
    public partial class FrmIlacEtkilesimi : Form
    {
        private readonly Color mor = Color.FromArgb(126, 87, 255);
        private readonly Color yazi = Color.FromArgb(45, 55, 75);
        private readonly Color gri = Color.FromArgb(110, 120, 140);
        private readonly Color arkaPlan = Color.FromArgb(240, 243, 250);
        private readonly Color kutuRengi = Color.FromArgb(248, 247, 252);

        private Panel anaPanel;
        private Panel girisKart;
        private Panel sonucKart;

        private FlowLayoutPanel ilacListesi;
        private TableLayoutPanel sonucTablosu;

        private RoundedButton kontrolButonu;

        private readonly List<TextEdit> ilacKutulari =
            new List<TextEdit>();

        private const int MaksimumIlac = 10;

        private IlacEtkilesimManager manager;

        public FrmIlacEtkilesimi()
        {
            InitializeComponent();
            Controls.Clear();

            manager = new IlacEtkilesimManager();

            EkraniOlustur();
        }

        // ETİKET OLUŞTURMA

        private Label Etiket(
            string metin,
            int boyut,
            Color renk,
            bool kalin = false)
        {
            return new Label
            {
                Text = metin,
                Font = new Font(
                    "Segoe UI",
                    boyut,
                    kalin ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = renk,
                AutoSize = false,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        // YUVARLATILMIŞ PANEL

        private RoundedPanel PanelOlustur(Color renk)
        {
            return new RoundedPanel
            {
                BackColor = renk,
                CornerRadius = 16
            };
        }

        // ANA EKRANI OLUŞTURMA

        private void EkraniOlustur()
        {
            Text = "İlaç Etkileşimi";
            BackColor = arkaPlan;
            MinimumSize = new Size(900, 650);

            anaPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = arkaPlan,
                Padding = new Padding(28, 20, 28, 25)
            };

            Controls.Add(anaPanel);

            // SAYFA BAŞLIĞI

            Label baslik = Etiket(
                "İlaç Etkileşimi",
                25,
                Color.FromArgb(23, 29, 53),
                true);

            baslik.Location = new Point(5, 5);
            baslik.Size = new Size(600, 42);
            anaPanel.Controls.Add(baslik);

            Label aciklama = Etiket(
                "Birlikte kullanılan ilaçların etkileşim ve güvenlik bilgilerini inceleyin.",
                10,
                gri);

            aciklama.Location = new Point(8, 49);
            aciklama.Size = new Size(850, 25);
            anaPanel.Controls.Add(aciklama);

            // İLAÇ GİRİŞ PANELİ

            girisKart = new Panel
            {
                BackColor = Color.White,
                Location = new Point(5, 95),
                Size = new Size(
                    Math.Max(600, anaPanel.ClientSize.Width - 55),
                    310),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            anaPanel.Controls.Add(girisKart);

            Label girisBaslik = Etiket(
                "Kullanılan İlaçlar",
                18,
                Color.FromArgb(23, 29, 53),
                true);

            girisBaslik.Location = new Point(23, 17);
            girisBaslik.Size = new Size(400, 35);
            girisKart.Controls.Add(girisBaslik);

            Label girisAciklama = Etiket(
                "Birlikte kullanımı kontrol edilecek ilaçları ekleyin.",
                10,
                gri);

            girisAciklama.Location = new Point(25, 53);
            girisAciklama.Size = new Size(600, 24);
            girisKart.Controls.Add(girisAciklama);

            // İLAÇ LİSTESİ

            ilacListesi = new FlowLayoutPanel
            {
                Location = new Point(22, 85),
                Size = new Size(
                    girisKart.ClientSize.Width - 44,
                    135),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right,
                BackColor = Color.White,
                WrapContents = true,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            girisKart.Controls.Add(ilacListesi);

            IlacKutusuEkle();
            IlacKutusuEkle();

            // BAŞKA İLAÇ EKLE BUTONU

            RoundedButton ekleButonu = new RoundedButton
            {
                Text = "+ Başka İlaç Ekle",
                Location = new Point(23, 245),
                Size = new Size(190, 42),
                BackColor = Color.FromArgb(240, 236, 255),
                ForeColor = mor
            };

            ekleButonu.Click += (s, e) =>
            {
                if (ilacKutulari.Count >= MaksimumIlac)
                {
                    MessageBox.Show(
                        "En fazla 10 ilaç ekleyebilirsiniz.",
                        "Bilgi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                IlacKutusuEkle();
            };

            girisKart.Controls.Add(ekleButonu);

            // ETKİLEŞİMİ KONTROL ET BUTONU

            kontrolButonu = new RoundedButton
            {
                Text = "ETKİLEŞİMİ KONTROL ET",
                Location = new Point(230, 245),
                Size = new Size(270, 42),
                BackColor = mor,
                ForeColor = Color.White
            };

            kontrolButonu.Click += KontrolEt;
            girisKart.Controls.Add(kontrolButonu);

            // SONUÇ BAŞLIĞI

            Label sonucBaslik = Etiket(
                "Etkileşim Sonuçları",
                18,
                Color.FromArgb(23, 29, 53),
                true);

            sonucBaslik.Location = new Point(5, 430);
            sonucBaslik.Size = new Size(500, 35);
            anaPanel.Controls.Add(sonucBaslik);

            Label sonucAciklama = Etiket(
                "İlaçlara ait etken madde ve güvenlik değerlendirmeleri.",
                10,
                gri);

            sonucAciklama.Location = new Point(8, 467);
            sonucAciklama.Size = new Size(700, 25);
            anaPanel.Controls.Add(sonucAciklama);

            // SONUÇ PANELİ

            sonucKart = new Panel
            {
                BackColor = Color.White,
                Location = new Point(5, 500),
                Size = new Size(
                    Math.Max(600, anaPanel.ClientSize.Width - 55),
                    790),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            anaPanel.Controls.Add(sonucKart);

            // SONUÇ TABLOSU

            sonucTablosu = new TableLayoutPanel
            {
                Location = new Point(12, 12),
                Size = new Size(
                    sonucKart.ClientSize.Width - 24,
                    766),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right,
                AutoSize = false,
                ColumnCount = 2,
                RowCount = 4,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                BackColor = Color.White,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            // SÜTUNLAR

            sonucTablosu.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            sonucTablosu.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            // SATIRLAR

            // 1. Etken Maddeler
            sonucTablosu.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 145F));

            // 2. Etkileşim ve Yan Etkiler
            sonucTablosu.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 245F));

            // 3. Risk Değerlendirmesi
            sonucTablosu.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 165F));

            // 4. Yapay Zekâ Özeti
            sonucTablosu.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 195F));

            sonucKart.Controls.Add(sonucTablosu);

            // İLK AÇILIŞTA KUTULAR BOŞ

            SonuclariGoster(
                new Dictionary<string, string>());

            // EKRAN GENİŞLİĞİNE GÖRE BOYUTLANDIRMA

            anaPanel.Resize += (s, e) =>
            {
                BoyutlariGuncelle();
            };

            girisKart.Resize += (s, e) =>
            {
                if (ilacListesi != null)
                {
                    ilacListesi.Width =
                        Math.Max(
                            200,
                            girisKart.ClientSize.Width - 44);
                }
            };

            sonucKart.Resize += (s, e) =>
            {
                if (sonucTablosu != null)
                {
                    sonucTablosu.Width =
                        Math.Max(
                            200,
                            sonucKart.ClientSize.Width - 24);
                }
            };
        }

        // BOYUTLANDIRMA

        private void BoyutlariGuncelle()
        {
            if (anaPanel == null ||
                girisKart == null ||
                sonucKart == null)
                return;

            int genislik = Math.Max(
                600,
                anaPanel.ClientSize.Width - 55);

            girisKart.Width = genislik;
            sonucKart.Width = genislik;

            if (ilacListesi != null)
            {
                ilacListesi.Width =
                    Math.Max(
                        200,
                        girisKart.ClientSize.Width - 44);
            }

            if (sonucTablosu != null)
            {
                sonucTablosu.Width =
                    Math.Max(
                        200,
                        sonucKart.ClientSize.Width - 24);
            }
        }

        // İLAÇ GİRİŞ KUTUSU

        private void IlacKutusuEkle()
        {
            Panel satir = new Panel
            {
                Size = new Size(390, 65),
                BackColor = kutuRengi,
                Margin = new Padding(0, 0, 12, 8)
            };

            Label etiket = Etiket(
                "İlaç " + (ilacKutulari.Count + 1),
                10,
                mor,
                true);

            etiket.Location = new Point(12, 5);
            etiket.Size = new Size(350, 20);

            satir.Controls.Add(etiket);

            TextEdit kutu = new TextEdit
            {
                Location = new Point(12, 28),
                Size = new Size(355, 27)
            };

            kutu.Properties.NullValuePrompt = "Örn: Parol";

            kutu.Properties.NullValuePromptShowForEmptyValue = true;

            kutu.Properties.Appearance.Font =
                new Font("Segoe UI", 10);

            kutu.Properties.BorderStyle =
                DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

            kutu.Properties.Appearance.BackColor =
                Color.FromArgb(246, 247, 250);

            satir.Controls.Add(kutu);

            ilacKutulari.Add(kutu);
            ilacListesi.Controls.Add(satir);
        }

        // SONUÇ KARTI OLUŞTURMA

        private RoundedPanel BilgiKartiOlustur(
            string baslik,
            string icerik)
        {
            RoundedPanel kart = PanelOlustur(kutuRengi);

            kart.Dock = DockStyle.Fill;
            kart.Margin = new Padding(7);
            kart.Padding = new Padding(14, 10, 14, 10);

            // KART BAŞLIĞI

            Label lblBaslik = Etiket(
                baslik,
                11,
                mor,
                true);

            lblBaslik.Dock = DockStyle.Top;
            lblBaslik.Height = 27;

            // KART İÇERİĞİ

            MemoEdit memo = new MemoEdit();

            memo.Dock = DockStyle.Fill;
            memo.Text = icerik ?? "";

            memo.Properties.ReadOnly = true;

            memo.Properties.BorderStyle =
                DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

            memo.Properties.ScrollBars = ScrollBars.Vertical;
            memo.Properties.WordWrap = true;

            memo.Properties.Appearance.Font =
                new Font("Segoe UI", 10);

            memo.Properties.Appearance.ForeColor = yazi;
            memo.Properties.Appearance.BackColor = kutuRengi;

            memo.Properties.Appearance.Options.UseFont = true;
            memo.Properties.Appearance.Options.UseForeColor = true;
            memo.Properties.Appearance.Options.UseBackColor = true;

            kart.Controls.Add(memo);
            kart.Controls.Add(lblBaslik);

            return kart;
        }

        // TAM GENİŞLİK KART EKLEME

        private void GenisKartEkle(
            int satir,
            string baslik,
            string icerik)
        {
            RoundedPanel kart = BilgiKartiOlustur(
                baslik,
                icerik);

            sonucTablosu.Controls.Add(kart, 0, satir);

            sonucTablosu.SetColumnSpan(kart, 2);
        }

        // YAN YANA KART EKLEME

        private void IkiliKartEkle(
            int satir,
            string baslik1,
            string icerik1,
            string baslik2,
            string icerik2)
        {
            RoundedPanel kart1 = BilgiKartiOlustur(
                baslik1,
                icerik1);

            RoundedPanel kart2 = BilgiKartiOlustur(
                baslik2,
                icerik2);

            sonucTablosu.Controls.Add(kart1, 0, satir);
            sonucTablosu.Controls.Add(kart2, 1, satir);
        }

        // BİLGİ GETİRME

        private string BilgiGetir(
            Dictionary<string, string> bilgiler,
            string alan)
        {
            if (bilgiler != null &&
                bilgiler.ContainsKey(alan) &&
                !string.IsNullOrWhiteSpace(bilgiler[alan]))
            {
                return bilgiler[alan];
            }

            return "";
        }

        // TABLOYU TEMİZLEME

        private void TabloyuTemizle()
        {
            if (sonucTablosu == null)
                return;

            while (sonucTablosu.Controls.Count > 0)
            {
                Control kontrol = sonucTablosu.Controls[0];

                sonucTablosu.Controls.RemoveAt(0);
                kontrol.Dispose();
            }
        }

        // SONUÇLARI GÖSTERME

        private void SonuclariGoster(
            Dictionary<string, string> bilgiler)
        {
            TabloyuTemizle();

            // 1. ETKEN MADDELER - TAM GENİŞLİK

            GenisKartEkle(
                0,
                "Etken Maddeler",
                BilgiGetir(
                    bilgiler,
                    "Etken Maddeler"));

            // 2. ETKİLEŞİM VE YAN ETKİLER - YAN YANA

            IkiliKartEkle(
                1,
                "Etkileşim Sonuçları",
                BilgiGetir(
                    bilgiler,
                    "Etkileşim Sonuçları"),

                "Oluşabilecek Yan Etkiler",
                BilgiGetir(
                    bilgiler,
                    "Olası Yan Etkiler"));

            // 3. RİSK DEĞERLENDİRMESİ - TAM GENİŞLİK

            GenisKartEkle(
                2,
                "Risk Değerlendirmesi",
                BilgiGetir(
                    bilgiler,
                    "Risk Değerlendirmesi"));

            // 4. YAPAY ZEKÂ ÖZETİ - EN ALTTA

            GenisKartEkle(
                3,
                "Yapay Zekâ Özeti",
                BilgiGetir(
                    bilgiler,
                    "Yapay Zekâ Değerlendirmesi"));
        }

        // İLAÇ ETKİLEŞİM SORGULAMA

        private async void KontrolEt(
            object sender,
            EventArgs e)
        {
            List<string> girilenIlaclar =
                new List<string>();

            foreach (TextEdit kutu in ilacKutulari)
            {
                if (!string.IsNullOrWhiteSpace(kutu.Text))
                {
                    girilenIlaclar.Add(kutu.Text.Trim());
                }
            }

            if (girilenIlaclar.Count < 2)
            {
                MessageBox.Show(
                    "En az iki ilaç girmelisiniz.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            kontrolButonu.Enabled = false;
            kontrolButonu.Text = "SORGULANIYOR...";

            try
            {
                Dictionary<string, string> sonuc =
                    await manager.IlaclariKarsilastirAsync(
                        girilenIlaclar);

                if (sonuc == null)
                {
                    sonuc = new Dictionary<string, string>();
                }

                SonuclariGoster(sonuc);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Sorgulama sırasında hata oluştu:\r\n" +
                    ex.Message,
                    "Sorgulama Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                SonuclariGoster(
                    new Dictionary<string, string>());
            }
            finally
            {
                kontrolButonu.Enabled = true;
                kontrolButonu.Text = "ETKİLEŞİMİ KONTROL ET";
            }
        }
    }

    // YUVARLATILMIŞ BUTON

    public class RoundedButton : Button
    {
        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;

            Font = new Font(
                "Segoe UI",
                10,
                FontStyle.Bold);

            Cursor = Cursors.Hand;
            UseVisualStyleBackColor = false;

            Resize += (s, e) => Yuvarlat();
        }

        private void Yuvarlat()
        {
            if (Width <= 0 || Height <= 0)
                return;

            using (GraphicsPath yol = new GraphicsPath())
            {
                int r = 14;

                yol.AddArc(0, 0, r, r, 180, 90);

                yol.AddArc(
                    Width - r,
                    0,
                    r,
                    r,
                    270,
                    90);

                yol.AddArc(
                    Width - r,
                    Height - r,
                    r,
                    r,
                    0,
                    90);

                yol.AddArc(
                    0,
                    Height - r,
                    r,
                    r,
                    90,
                    90);

                yol.CloseFigure();

                Region = new Region(yol);
            }
        }
    }
}