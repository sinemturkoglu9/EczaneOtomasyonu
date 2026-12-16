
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
        Panel sonPanel;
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
            MinimumSize = new Size(1100, 700);
            BackColor = arkaPlan;

            // ANA YERLEŞİM
            TableLayoutPanel anaYerlesim = new TableLayoutPanel();
            anaYerlesim.Dock = DockStyle.Fill;
            anaYerlesim.ColumnCount = 2;
            anaYerlesim.RowCount = 1;
            anaYerlesim.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 265));
            anaYerlesim.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));
            anaYerlesim.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));
            Controls.Add(anaYerlesim);

            // SOL MENÜ
            Panel solMenu = new Panel();
            solMenu.Dock = DockStyle.Fill;
            solMenu.BackColor = lacivert;
            anaYerlesim.Controls.Add(solMenu, 0, 0);

            Label logo = Etiket("✚  AKILLI ECZANE",
                19, Color.White, true);
            logo.Location = new Point(25, 35);
            solMenu.Controls.Add(logo);

            Label altLogo = Etiket("ECZANE YÖNETİM PANELİ",
                9, Color.LightGray);
            altLogo.Location = new Point(29, 73);
            solMenu.Controls.Add(altLogo);

            Panel logoCizgi = new Panel();
            logoCizgi.BackColor = Color.FromArgb(65, 73, 100);
            logoCizgi.Location = new Point(20, 110);
            logoCizgi.Size = new Size(225, 1);
            solMenu.Controls.Add(logoCizgi);

            MenuButonu(solMenu, "⌂", "Ana Sayfa", 145, true);
            MenuButonu(solMenu, "▣", "İlaç Yönetimi", 205);
            MenuButonu(solMenu, "▤", "Stok Takibi", 265);
            MenuButonu(solMenu, "↗", "Satış İşlemleri", 325);
            MenuButonu(solMenu, "♧", "Tedarikçiler", 385);
            MenuButonu(solMenu, "▦", "Raporlar", 445);
            MenuButonu(solMenu, "✚", "İlaç Etkileşimi", 505);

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

            Label baslik = Etiket("Genel Bakış",
                22, yazi, true);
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

            // İÇERİK
            icerik = new Panel();
            icerik.Dock = DockStyle.Fill;
            icerik.BackColor = arkaPlan;
            icerik.Padding = new Padding(30);
            icerik.AutoScroll = true;
            sagYerlesim.Controls.Add(icerik, 0, 1);

            Label aciklama = Etiket(
                "Eczanenizin genel durumuna buradan ulaşabilirsiniz.",
                11, gri);
            aciklama.Location = new Point(30, 25);
            icerik.Controls.Add(aciklama);

            // ÖZET KARTLARI
            kartlar = new TableLayoutPanel();
            kartlar.Location = new Point(22, 75);
            kartlar.Height = 175;
            kartlar.Anchor =
                AnchorStyles.Top | AnchorStyles.Left |
                AnchorStyles.Right;
            kartlar.ColumnCount = 4;
            kartlar.RowCount = 1;
            kartlar.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25));
            kartlar.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25));
            kartlar.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25));
            kartlar.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25));
            kartlar.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            icerik.Controls.Add(kartlar);

            KartOlustur(kartlar, "Toplam İlaç", "0",
                "Kayıtlı ilaç çeşidi", 0);
            KartOlustur(kartlar, "Düşük Stok", "0",
                "Kontrol edilmesi gerekenler", 1);
            KartOlustur(kartlar, "Günlük Satış", "0 TL",
                "Bugünkü satış tutarı", 2);
            KartOlustur(kartlar, "Tedarikçi", "0",
                "Kayıtlı firma sayısı", 3);

            // SON İŞLEMLER
            sonPanel = new Panel();
            sonPanel.BackColor = Color.White;
            sonPanel.Location = new Point(30, 285);
            sonPanel.Height = 300;
            sonPanel.Anchor =
                AnchorStyles.Top | AnchorStyles.Left |
                AnchorStyles.Right;
            icerik.Controls.Add(sonPanel);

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
            icerik.Resize += (s, e) =>
            {
                kartlar.Width = Math.Max(
                    700, icerik.ClientSize.Width - 82);

                sonPanel.Width = Math.Max(
                    700, icerik.ClientSize.Width - 60);
            };

            kartlar.Width = Math.Max(
                700, icerik.ClientSize.Width - 82);

            sonPanel.Width = Math.Max(
                700, icerik.ClientSize.Width - 60);
        }

        private void MenuButonu(Panel panel, string ikon,
            string metin, int ust, bool secili = false)
        {
            Panel menuSatiri = new Panel();
            menuSatiri.Location = new Point(15, ust);
            menuSatiri.Size = new Size(235, 48);
            menuSatiri.BackColor = secili ? mor : lacivert;
            panel.Controls.Add(menuSatiri);

            Label ikonLabel = Etiket(
                ikon, 17, Color.White, true);
            ikonLabel.Size = new Size(38, 48);
            ikonLabel.Location = new Point(12, 0);
            ikonLabel.TextAlign = ContentAlignment.MiddleCenter;
            menuSatiri.Controls.Add(ikonLabel);

            Label yaziLabel = Etiket(
                metin, 12, Color.White, true);
            yaziLabel.Location = new Point(58, 13);
            menuSatiri.Controls.Add(yaziLabel);
        }

        private void KartOlustur(TableLayoutPanel panel,
            string baslik, string deger,
            string aciklama, int sutun)
        {
            Panel kart = new Panel();
            kart.BackColor = Color.White;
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



