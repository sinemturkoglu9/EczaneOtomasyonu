
using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace EczaneOtomasyonu
{
    public partial class FrmAnaSayfa : Form
    {
        Color lacivert = Color.FromArgb(23, 29, 53);
        Color mor = Color.FromArgb(126, 87, 255);
        Color arkaPlan = Color.FromArgb(240, 243, 250);
        Color yazi = Color.FromArgb(45, 55, 75);
        Color gri = Color.FromArgb(110, 120, 140);

        Panel icerik;
        Panel anaSayfaPanel;
        Form aktifSayfa;
        RoundedPanel sonPanel;
        RoundedPanel seciliMenuSatiri;
        TableLayoutPanel kartlar;

        public FrmAnaSayfa()
        {
            InitializeComponent();
            Controls.Clear();
            AnaSayfaOlustur();
        }

        private Label Etiket(string metin, int boyut,
            Color renk, bool kalin = false)
        {
            return new Label
            {
                Text = metin,
                Font = new Font("Segoe UI", boyut,
                    kalin ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = renk,
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        private void AnaSayfaOlustur()
        {
            Text = "Akıllı Eczane - Ana Sayfa";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1150, 700);
            BackColor = arkaPlan;

            // ANA YERLEŞİM
            TableLayoutPanel anaYerlesim = new TableLayoutPanel();
            anaYerlesim.Dock = DockStyle.Fill;
            anaYerlesim.ColumnCount = 2;
            anaYerlesim.RowCount = 1;

            anaYerlesim.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 310));

            anaYerlesim.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            anaYerlesim.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            Controls.Add(anaYerlesim);

            // SOL LACİVERT MENÜ
            RoundedPanel solMenu = new RoundedPanel();
            solMenu.Dock = DockStyle.Fill;
            solMenu.Margin = new Padding(10);
            solMenu.BackColor = lacivert;
            solMenu.CornerRadius = 18;

            anaYerlesim.Controls.Add(solMenu, 0, 0);

            Label logo = Etiket(
                "✚  AKILLI ECZANE", 17, Color.White, true);

            logo.Location = new Point(20, 35);
            logo.Size = new Size(250, 35);
            solMenu.Controls.Add(logo);

            Label altLogo = Etiket(
                "ECZANE YÖNETİM PANELİ", 9, Color.LightGray);

            altLogo.Location = new Point(24, 73);
            solMenu.Controls.Add(altLogo);

            Panel logoCizgi = new Panel();
            logoCizgi.BackColor = Color.FromArgb(65, 73, 100);
            logoCizgi.Location = new Point(20, 110);
            logoCizgi.Size = new Size(250, 1);
            solMenu.Controls.Add(logoCizgi);

            // MENÜLER
            MenuButonu(solMenu, "⌂", "Ana Sayfa", 145,
                true, AnaSayfayiGoster);

            MenuButonu(solMenu, "▣", "İlaç Yönetimi", 205,
                false, IlacYonetiminiAc);

            MenuButonu(solMenu, "▤", "Stok Takibi", 265,
                false, StokTakibiniAc);

            MenuButonu(solMenu, "↗", "Satış İşlemleri", 325,
                false, SatisIslemleriniAc);

            MenuButonu(solMenu, "♧", "Tedarikçiler", 385,
                false, TedarikcileriAc);

            MenuButonu(solMenu, "▦", "Raporlar", 445,
                false, RaporlariAc);

            MenuButonu(solMenu, "✚", "İlaç Sorgulama", 505,
                false, IlacSorgulamayiAc);

            // YENİ İLAÇ ETKİLEŞİMİ MENÜSÜ
            MenuButonu(solMenu, "⚕", "İlaç Etkileşimi", 565,
                false, IlacEtkilesiminiAc);

            // ÇIKIŞ BUTONU
            SimpleButton cikis = new SimpleButton();

            cikis.Text = "↪     Çıkış Yap";
            cikis.Dock = DockStyle.Bottom;
            cikis.Height = 65;

            cikis.Appearance.Font =
                new Font("Segoe UI", 12, FontStyle.Bold);

            cikis.Appearance.ForeColor = Color.White;
            cikis.Appearance.BackColor = lacivert;

            cikis.Appearance.Options.UseFont = true;
            cikis.Appearance.Options.UseForeColor = true;
            cikis.Appearance.Options.UseBackColor = true;

            cikis.ButtonStyle =
                DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

            cikis.LookAndFeel.UseDefaultLookAndFeel = false;
            cikis.Click += (s, e) => Application.Restart();

            solMenu.Controls.Add(cikis);

            // SAĞ TARAF
            TableLayoutPanel sagYerlesim = new TableLayoutPanel();

            sagYerlesim.Dock = DockStyle.Fill;
            sagYerlesim.ColumnCount = 1;
            sagYerlesim.RowCount = 2;

            sagYerlesim.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 85));

            sagYerlesim.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            anaYerlesim.Controls.Add(sagYerlesim, 1, 0);

            // ÜST PANEL
            Panel ustPanel = new Panel();

            ustPanel.Dock = DockStyle.Fill;
            ustPanel.BackColor = Color.White;

            sagYerlesim.Controls.Add(ustPanel, 0, 0);

            Label baslik = Etiket(
                "Genel Bakış", 22, yazi, true);

            baslik.Location = new Point(35, 25);
            ustPanel.Controls.Add(baslik);

            Label kullanici = Etiket(
                "Hoş Geldiniz, Yönetici", 11, gri);

            kullanici.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            kullanici.Location = new Point(
                ustPanel.Width - 230, 32);

            ustPanel.Controls.Add(kullanici);

            ustPanel.Resize += (s, e) =>
            {
                kullanici.Location = new Point(
                    ustPanel.ClientSize.Width - 230, 32);
            };

            // İÇERİK ALANI
            icerik = new Panel();

            icerik.Dock = DockStyle.Fill;
            icerik.BackColor = arkaPlan;
            icerik.Padding = new Padding(0);
            icerik.AutoScroll = true;

            sagYerlesim.Controls.Add(icerik, 0, 1);

            // ANA SAYFA İÇERİĞİ
            anaSayfaPanel = new Panel();
            anaSayfaPanel.Dock = DockStyle.Fill;
            anaSayfaPanel.BackColor = arkaPlan;
            anaSayfaPanel.AutoScroll = true;

            icerik.Controls.Add(anaSayfaPanel);

            Label aciklama = Etiket(
                "Eczanenizin genel durumuna buradan ulaşabilirsiniz.",
                11, gri);

            aciklama.Location = new Point(30, 25);
            anaSayfaPanel.Controls.Add(aciklama);

            // ÖZET KARTLARI
            kartlar = new TableLayoutPanel();

            kartlar.Location = new Point(22, 75);
            kartlar.Height = 175;

            kartlar.Anchor =
                AnchorStyles.Top | AnchorStyles.Left |
                AnchorStyles.Right;

            kartlar.ColumnCount = 4;
            kartlar.RowCount = 1;

            for (int i = 0; i < 4; i++)
            {
                kartlar.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 25));
            }

            kartlar.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            anaSayfaPanel.Controls.Add(kartlar);

            KartOlustur(kartlar, "Toplam İlaç", "0",
                "Kayıtlı ilaç çeşidi", 0);

            KartOlustur(kartlar, "Düşük Stok", "0",
                "Kontrol edilmesi gerekenler", 1);

            KartOlustur(kartlar, "Günlük Satış", "0 TL",
                "Bugünkü satış tutarı", 2);

            KartOlustur(kartlar, "Tedarikçi", "0",
                "Kayıtlı firma sayısı", 3);

            // SON İŞLEMLER
            sonPanel = new RoundedPanel();

            sonPanel.BackColor = Color.White;
            sonPanel.CornerRadius = 18;
            sonPanel.Location = new Point(30, 285);
            sonPanel.Height = 300;

            sonPanel.Anchor =
                AnchorStyles.Top | AnchorStyles.Left |
                AnchorStyles.Right;

            anaSayfaPanel.Controls.Add(sonPanel);

            Label sonBaslik = Etiket(
                "Son İşlemler", 17, yazi, true);

            sonBaslik.Location = new Point(25, 25);
            sonPanel.Controls.Add(sonBaslik);

            Label bilgi = Etiket(
                "Henüz listelenecek bir işlem bulunmuyor.",
                11, gri);

            bilgi.Location = new Point(25, 85);
            sonPanel.Controls.Add(bilgi);

            // EKRAN GENİŞLİĞİNE GÖRE BOYUTLANDIR
            anaSayfaPanel.Resize += (s, e) =>
            {
                kartlar.Width = Math.Max(
                    700, anaSayfaPanel.ClientSize.Width - 82);

                sonPanel.Width = Math.Max(
                    700, anaSayfaPanel.ClientSize.Width - 60);
            };

            kartlar.Width = Math.Max(
                700, anaSayfaPanel.ClientSize.Width - 82);

            sonPanel.Width = Math.Max(
                700, anaSayfaPanel.ClientSize.Width - 60);
        }

        // İLAÇ YÖNETİMİ
        private void IlacYonetiminiAc()
        {
            SayfaGoster(new FrmIlacYonetimi());
        }

        // İLAÇ SORGULAMA
        private void IlacSorgulamayiAc()
        {
            SayfaGoster(new FrmIlacSorgulama());
        }

        // İLAÇ ETKİLEŞİMİ
        private void IlacEtkilesiminiAc()
        {
            SayfaGoster(new FrmIlacEtkilesimi());
        }

        // STOK TAKİBİ
        private void StokTakibiniAc()
        {
            SayfaGoster(new FrmStokTakibi());
        }

        // SATIŞ İŞLEMLERİ
        private void SatisIslemleriniAc()
        {
            SayfaGoster(new FrmSatis());
        }

        // TEDARİKÇİLER
        private void TedarikcileriAc()
        {
            SayfaGoster(new FrmTedarikciler());
        }

        // RAPORLAR
        private void RaporlariAc()
        {
            SayfaGoster(new FrmRaporlar());
        }

        // SAĞ İÇERİK ALANINDA FORM GÖSTER
        private void SayfaGoster(Form sayfa)
        {
            if (aktifSayfa != null)
            {
                aktifSayfa.Close();
                aktifSayfa.Dispose();
                aktifSayfa = null;
            }

            icerik.Controls.Clear();

            aktifSayfa = sayfa;
            aktifSayfa.TopLevel = false;
            aktifSayfa.FormBorderStyle = FormBorderStyle.None;
            aktifSayfa.WindowState = FormWindowState.Normal;
            aktifSayfa.MinimumSize = Size.Empty;
            aktifSayfa.Dock = DockStyle.Fill;

            icerik.Controls.Add(aktifSayfa);
            aktifSayfa.Show();
        }

        // ANA SAYFAYA DÖN
        private void AnaSayfayiGoster()
        {
            if (aktifSayfa != null)
            {
                aktifSayfa.Close();
                aktifSayfa.Dispose();
                aktifSayfa = null;
            }

            icerik.Controls.Clear();
            icerik.Controls.Add(anaSayfaPanel);

            anaSayfaPanel.Visible = true;
            anaSayfaPanel.Dock = DockStyle.Fill;
        }

        // HENÜZ HAZIRLANMAMIŞ MODÜLLER
        private void BosSayfaGoster(string baslik)
        {
            if (aktifSayfa != null)
            {
                aktifSayfa.Close();
                aktifSayfa.Dispose();
                aktifSayfa = null;
            }

            icerik.Controls.Clear();

            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.BackColor = arkaPlan;

            Label baslikLabel = Etiket(baslik, 25, yazi, true);
            baslikLabel.Location = new Point(30, 30);
            panel.Controls.Add(baslikLabel);

            Label bilgiLabel = Etiket(
                "Bu bölümün ekranı henüz hazırlanmadı.", 11, gri);

            bilgiLabel.Location = new Point(33, 80);
            panel.Controls.Add(bilgiLabel);

            icerik.Controls.Add(panel);
        }

        // MENÜ BUTONLARI VE SEÇİLİ MENÜ RENGİ
        private void MenuButonu(Panel panel, string ikon,
            string metin, int ust, bool secili = false,
            Action tiklama = null)
        {
            RoundedPanel menuSatiri = new RoundedPanel();

            menuSatiri.Location = new Point(5, ust);
            menuSatiri.Size = new Size(270, 48);
            menuSatiri.BackColor = secili ? mor : lacivert;
            menuSatiri.CornerRadius = 14;
            menuSatiri.Cursor = Cursors.Hand;

            panel.Controls.Add(menuSatiri);

            if (secili)
                seciliMenuSatiri = menuSatiri;

            Label ikonLabel = Etiket(
                ikon, 17, Color.White, true);

            ikonLabel.Size = new Size(38, 48);
            ikonLabel.Location = new Point(12, 0);
            ikonLabel.TextAlign = ContentAlignment.MiddleCenter;
            ikonLabel.Cursor = Cursors.Hand;

            menuSatiri.Controls.Add(ikonLabel);

            Label yaziLabel = Etiket(
                metin, 12, Color.White, true);

            yaziLabel.Location = new Point(58, 13);
            yaziLabel.Cursor = Cursors.Hand;

            menuSatiri.Controls.Add(yaziLabel);

            Action tiklamaIslemi = () =>
            {
                if (seciliMenuSatiri != null)
                {
                    seciliMenuSatiri.BackColor = lacivert;
                    seciliMenuSatiri.Invalidate();
                }

                seciliMenuSatiri = menuSatiri;
                menuSatiri.BackColor = mor;
                menuSatiri.Invalidate();

                if (tiklama != null)
                    tiklama();
            };

            menuSatiri.Click += (s, e) => tiklamaIslemi();
            ikonLabel.Click += (s, e) => tiklamaIslemi();
            yaziLabel.Click += (s, e) => tiklamaIslemi();
        }

        // ÖZET KARTLARI
        private void KartOlustur(TableLayoutPanel panel,
            string baslik, string deger,
            string aciklama, int sutun)
        {
            RoundedPanel kart = new RoundedPanel();

            kart.BackColor = Color.White;
            kart.CornerRadius = 18;
            kart.Dock = DockStyle.Fill;
            kart.Margin = new Padding(8);

            panel.Controls.Add(kart, sutun, 0);

            Label baslikLabel = Etiket(
                baslik, 12, gri, true);

            baslikLabel.Location = new Point(20, 22);
            kart.Controls.Add(baslikLabel);

            Label degerLabel = Etiket(
                deger, 27, mor, true);

            degerLabel.Location = new Point(20, 62);
            kart.Controls.Add(degerLabel);

            Label aciklamaLabel = Etiket(
                aciklama, 9, gri);

            aciklamaLabel.Location = new Point(20, 120);
            kart.Controls.Add(aciklamaLabel);
        }
    }
}
