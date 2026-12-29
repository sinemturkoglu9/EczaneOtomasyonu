
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using EczaneOtomasyonu.Database;

namespace EczaneOtomasyonu
{
    public partial class FrmRaporlar : Form
    {
        private Color lacivert = Color.FromArgb(23, 29, 53);
        private Color mor = Color.FromArgb(126, 87, 255);
        private Color arkaPlan = Color.FromArgb(243, 245, 252);
        private Color yazi = Color.FromArgb(43, 52, 73);
        private Color gri = Color.FromArgb(135, 144, 160);
        private Color lila = Color.FromArgb(248, 247, 255);
        private Color yesil = Color.FromArgb(40, 170, 125);
        private Color kirmizi = Color.FromArgb(220, 75, 85);

        private Panel anaPanel;

        private RoundedPanel kartGunluk;
        private RoundedPanel kartAylik;
        private RoundedPanel kartStok;
        private RoundedPanel kartKritik;

        private RoundedPanel grafikPanel;
        private RoundedPanel ilacPanel;
        private RoundedPanel tarihPanel;
        private RoundedPanel satisPanel;

        private Label lblGunluk;
        private Label lblAylik;
        private Label lblStok;
        private Label lblKritik;

        private DataGridView dgvEnCokSatilan;
        private DataGridView dgvTarihler;
        private DataGridView dgvSonSatislar;

        private ReportChartPanel satisGrafigi;

        private List<decimal> grafikVerileri = new List<decimal>();
        private List<string> grafikEtiketleri = new List<string>();

        private int pdfSayfaNo = 0;

        public FrmRaporlar()
        {
            InitializeComponent();

            Text = "Raporlar";
            BackColor = arkaPlan;
            FormBorderStyle = FormBorderStyle.None;
            Dock = DockStyle.Fill;

            ArayuzuOlustur();
            RaporlariGetir();
        }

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
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        private RoundedPanel Kart()
        {
            return new RoundedPanel
            {
                BackColor = Color.White,
                CornerRadius = 17
            };
        }

        private void ArayuzuOlustur()
        {
            Controls.Clear();

            anaPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = arkaPlan,
                AutoScroll = true,
                Padding = new Padding(25)
            };

            Controls.Add(anaPanel);

            // BAŞLIK
            Label baslik = Etiket(
                "Raporlar ve Analizler",
                25,
                yazi,
                true);

            baslik.Location = new Point(25, 20);
            anaPanel.Controls.Add(baslik);

            Label altBaslik = Etiket(
                "Eczanenizin satış, stok ve ilaç durumunu takip edin.",
                10,
                gri);

            altBaslik.Location = new Point(28, 62);
            anaPanel.Controls.Add(altBaslik);

            // YENİLE BUTONU
            Button btnYenile = new Button
            {
                Text = "⟳  RAPORLARI YENİLE",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = mor,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Size = new Size(180, 38),
                Location = new Point(anaPanel.ClientSize.Width - 220, 27),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.Click += (s, e) => RaporlariGetir();

            anaPanel.Controls.Add(btnYenile);

            // PDF BUTONU
            Button btnPdf = new Button
            {
                Text = "PDF OLARAK KAYDET",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = yesil,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Size = new Size(180, 38),
                Location = new Point(anaPanel.ClientSize.Width - 415, 27),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            btnPdf.FlatAppearance.BorderSize = 0;
            btnPdf.Click += (s, e) => PdfOlustur();

            anaPanel.Controls.Add(btnPdf);

            // ÖZET KARTLARI
            kartGunluk = Kart();
            kartAylik = Kart();
            kartStok = Kart();
            kartKritik = Kart();

            anaPanel.Controls.Add(kartGunluk);
            anaPanel.Controls.Add(kartAylik);
            anaPanel.Controls.Add(kartStok);
            anaPanel.Controls.Add(kartKritik);

            OzetKartiOlustur(
                kartGunluk,
                "BUGÜNKÜ SATIŞ",
                "0,00 ₺",
                "Günlük satış geliri",
                mor,
                out lblGunluk);

            OzetKartiOlustur(
                kartAylik,
                "BU AYKİ GELİR",
                "0,00 ₺",
                "Aylık satış geliri",
                yesil,
                out lblAylik);

            OzetKartiOlustur(
                kartStok,
                "TOPLAM İLAÇ",
                "0",
                "Kayıtlı ilaç çeşidi",
                Color.FromArgb(70, 145, 220),
                out lblStok);

            OzetKartiOlustur(
                kartKritik,
                "DÜŞÜK STOK",
                "0",
                "Kritik seviyedeki ilaçlar",
                kirmizi,
                out lblKritik);

            // SATIŞ GRAFİĞİ
            grafikPanel = Kart();
            anaPanel.Controls.Add(grafikPanel);

            Label grafikBaslik = Etiket(
                "Son 7 Günlük Satış Grafiği",
                15,
                yazi,
                true);

            grafikBaslik.Location = new Point(22, 18);
            grafikPanel.Controls.Add(grafikBaslik);

            Label grafikAciklama = Etiket(
                "Günlük satış tutarlarının karşılaştırılması",
                9,
                gri);

            grafikAciklama.Location = new Point(24, 48);
            grafikPanel.Controls.Add(grafikAciklama);

            satisGrafigi = new ReportChartPanel
            {
                Location = new Point(20, 85),
                Size = new Size(650, 235),
                BackColor = Color.White
            };

            grafikPanel.Controls.Add(satisGrafigi);

            // EN ÇOK SATILAN İLAÇLAR
            ilacPanel = Kart();
            anaPanel.Controls.Add(ilacPanel);

            Label ilacBaslik = Etiket(
                "En Çok Satılan İlaçlar",
                15,
                yazi,
                true);

            ilacBaslik.Location = new Point(22, 18);
            ilacPanel.Controls.Add(ilacBaslik);

            Label ilacAciklama = Etiket(
                "Satış miktarına göre ilk 5 ilaç",
                9,
                gri);

            ilacAciklama.Location = new Point(24, 48);
            ilacPanel.Controls.Add(ilacAciklama);

            dgvEnCokSatilan = TabloOlustur();

            dgvEnCokSatilan.Location = new Point(20, 85);
            dgvEnCokSatilan.Size = new Size(400, 235);

            ilacPanel.Controls.Add(dgvEnCokSatilan);

            // SON KULLANMA TARİHİ
            tarihPanel = Kart();
            anaPanel.Controls.Add(tarihPanel);

            Label tarihBaslik = Etiket(
                "Son Kullanma Tarihi Takibi",
                15,
                yazi,
                true);

            tarihBaslik.Location = new Point(22, 18);
            tarihPanel.Controls.Add(tarihBaslik);

            Label tarihAciklama = Etiket(
                "Süresi geçmiş veya yaklaşan ilaçlar",
                9,
                gri);

            tarihAciklama.Location = new Point(24, 48);
            tarihPanel.Controls.Add(tarihAciklama);

            dgvTarihler = TabloOlustur();

            dgvTarihler.Location = new Point(20, 85);
            dgvTarihler.Size = new Size(500, 220);

            tarihPanel.Controls.Add(dgvTarihler);

            // SON SATIŞLAR
            satisPanel = Kart();
            anaPanel.Controls.Add(satisPanel);

            Label satisBaslik = Etiket(
                "Son Satış İşlemleri",
                15,
                yazi,
                true);

            satisBaslik.Location = new Point(22, 18);
            satisPanel.Controls.Add(satisBaslik);

            Label satisAciklama = Etiket(
                "En son gerçekleştirilen satış kayıtları",
                9,
                gri);

            satisAciklama.Location = new Point(24, 48);
            satisPanel.Controls.Add(satisAciklama);

            dgvSonSatislar = TabloOlustur();

            dgvSonSatislar.Location = new Point(20, 85);
            dgvSonSatislar.Size = new Size(500, 220);

            satisPanel.Controls.Add(dgvSonSatislar);

            anaPanel.Resize += (s, e) =>
                YerlesimiAyarla();

            YerlesimiAyarla();
        }

        private void OzetKartiOlustur(
            RoundedPanel panel,
            string baslik,
            string deger,
            string aciklama,
            Color vurgu,
            out Label degerLabel)
        {
            Label baslikLabel = Etiket(
                baslik,
                9,
                gri,
                true);

            baslikLabel.Location = new Point(22, 17);
            panel.Controls.Add(baslikLabel);

            degerLabel = Etiket(deger, 23, vurgu, true);

            degerLabel.Location = new Point(22, 40);
            panel.Controls.Add(degerLabel);

            Label aciklamaLabel = Etiket(
                aciklama,
                8,
                gri);

            aciklamaLabel.Location = new Point(24, 82);
            panel.Controls.Add(aciklamaLabel);
        }

        private DataGridView TabloOlustur()
        {
            DataGridView tablo = new DataGridView
            {
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(238, 239, 246),
                RowTemplate = { Height = 36 },
                CellBorderStyle =
                    DataGridViewCellBorderStyle.SingleHorizontal
            };

            tablo.ColumnHeadersDefaultCellStyle.BackColor = lacivert;
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tablo.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            tablo.ColumnHeadersHeight = 40;

            tablo.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);
            tablo.DefaultCellStyle.ForeColor = yazi;
            tablo.DefaultCellStyle.BackColor = Color.White;
            tablo.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(239, 235, 255);
            tablo.DefaultCellStyle.SelectionForeColor = yazi;
            tablo.DefaultCellStyle.Padding =
                new Padding(6, 0, 5, 0);

            tablo.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(250, 250, 253);

            return tablo;
        }

        private void YerlesimiAyarla()
        {
            if (anaPanel == null ||
                grafikPanel == null ||
                satisGrafigi == null)
                return;

            int genislik = anaPanel.ClientSize.Width - 50;

            if (genislik < 700)
                return;

            int bosluk = 15;
            int kartGenislik = (genislik - bosluk * 3) / 4;

            kartGunluk.Location = new Point(25, 100);
            kartGunluk.Size = new Size(kartGenislik, 115);

            kartAylik.Location =
                new Point(25 + kartGenislik + bosluk, 100);
            kartAylik.Size = new Size(kartGenislik, 115);

            kartStok.Location =
                new Point(25 + (kartGenislik + bosluk) * 2, 100);
            kartStok.Size = new Size(kartGenislik, 115);

            kartKritik.Location =
                new Point(25 + (kartGenislik + bosluk) * 3, 100);
            kartKritik.Size = new Size(kartGenislik, 115);

            int ilkSatirY = 235;
            int ilkSatirYukseklik = 390;

            int grafikGenislik = (genislik - 20) * 62 / 100;
            int ilacGenislik = genislik - grafikGenislik - 20;

            grafikPanel.Location = new Point(25, ilkSatirY);
            grafikPanel.Size =
                new Size(grafikGenislik, ilkSatirYukseklik);

            ilacPanel.Location =
                new Point(25 + grafikGenislik + 20, ilkSatirY);
            ilacPanel.Size =
                new Size(ilacGenislik, ilkSatirYukseklik);

            satisGrafigi.Size =
                new Size(grafikGenislik - 40, 270);

            dgvEnCokSatilan.Size =
                new Size(ilacGenislik - 40, 270);

            int ikinciSatirY = ilkSatirY + ilkSatirYukseklik + 20;
            int ikinciGenislik = (genislik - 20) / 2;

            tarihPanel.Location = new Point(25, ikinciSatirY);
            tarihPanel.Size =
                new Size(ikinciGenislik, 360);

            satisPanel.Location =
                new Point(25 + ikinciGenislik + 20, ikinciSatirY);
            satisPanel.Size =
                new Size(ikinciGenislik, 360);

            dgvTarihler.Size =
                new Size(ikinciGenislik - 40, 245);

            dgvSonSatislar.Size =
                new Size(ikinciGenislik - 40, 245);
        }

        // TÜM RAPORLARI YENİLE
        private void RaporlariGetir()
        {
            try
            {
                GunlukSatisGetir();
                AylikSatisGetir();
                StokBilgileriniGetir();
                DusukStokGetir();
                EnCokSatilanlariGetir();
                SonKullanmaTarihleriniGetir();
                SonSatislariGetir();
                GrafikVerileriniGetir();

                satisGrafigi.VerileriAyarla(
                    grafikVerileri,
                    grafikEtiketleri);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Raporlar yüklenirken hata oluştu:\n" + ex.Message,
                    "Rapor Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // GÜNLÜK SATIŞ
        private void GunlukSatisGetir()
        {
            using (SQLiteConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                string sql = @"
                    SELECT COALESCE(SUM(TotalAmount), 0)
                    FROM Sales
                    WHERE date(SaleDate) = date('now','localtime');";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
                {
                    decimal toplam =
                        Convert.ToDecimal(cmd.ExecuteScalar());

                    lblGunluk.Text =
                        toplam.ToString("N2") + " ₺";
                }
            }
        }

        // AYLIK SATIŞ
        private void AylikSatisGetir()
        {
            using (SQLiteConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                string sql = @"
                    SELECT COALESCE(SUM(TotalAmount), 0)
                    FROM Sales
                    WHERE strftime('%Y-%m', SaleDate, 'localtime') =
                          strftime('%Y-%m','now','localtime');";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
                {
                    decimal toplam =
                        Convert.ToDecimal(cmd.ExecuteScalar());

                    lblAylik.Text =
                        toplam.ToString("N2") + " ₺";
                }
            }
        }

        // TOPLAM İLAÇ SAYISI
        private void StokBilgileriniGetir()
        {
            using (SQLiteConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                string sql =
                    "SELECT COUNT(*) FROM Medicines;";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
                {
                    lblStok.Text =
                        Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                }
            }
        }

        // DÜŞÜK STOK SAYISI
        private void DusukStokGetir()
        {
            using (SQLiteConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                string sql = @"
                    SELECT COUNT(*)
                    FROM Medicines
                    WHERE Stock <= MinimumStock;";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
                {
                    lblKritik.Text =
                        Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                }
            }
        }

        // EN ÇOK SATILAN İLAÇLAR
        private void EnCokSatilanlariGetir()
        {
            using (SQLiteConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                string sql = @"
                    SELECT
                        m.Name AS 'İlaç Adı',
                        SUM(sd.Quantity) AS 'Satış Adedi',
                        SUM(sd.Quantity * sd.UnitPrice) AS 'Satış Tutarı'
                    FROM SaleDetails sd
                    INNER JOIN Medicines m ON m.Id = sd.MedicineId
                    GROUP BY m.Id, m.Name
                    ORDER BY SUM(sd.Quantity) DESC
                    LIMIT 5;";

                using (SQLiteDataAdapter adapter =
                    new SQLiteDataAdapter(sql, con))
                {
                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvEnCokSatilan.DataSource = tablo;

                    if (dgvEnCokSatilan.Columns["Satış Tutarı"] != null)
                        dgvEnCokSatilan.Columns["Satış Tutarı"].DefaultCellStyle.Format = "N2";
                }
            }
        }

        // SON KULLANMA TARİHLERİ
        private void SonKullanmaTarihleriniGetir()
        {
            using (SQLiteConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                string sql = @"
                    SELECT
                        Name AS 'İlaç Adı',
                        ExpiryDate AS 'Son Kullanma Tarihi',
                        Stock AS 'Stok',
                        CASE
                            WHEN date(ExpiryDate) < date('now','localtime')
                                THEN 'Süresi Geçmiş'
                            WHEN date(ExpiryDate) <= date('now','localtime','+30 days')
                                THEN 'Yaklaşıyor'
                            ELSE 'Normal'
                        END AS 'Durum'
                    FROM Medicines
                    WHERE ExpiryDate IS NOT NULL
                      AND ExpiryDate <> ''
                      AND date(ExpiryDate) <= date('now','localtime','+30 days')
                    ORDER BY date(ExpiryDate)
                    LIMIT 20;";

                using (SQLiteDataAdapter adapter =
                    new SQLiteDataAdapter(sql, con))
                {
                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvTarihler.DataSource = tablo;
                }
            }
        }

        // SON SATIŞLAR
        private void SonSatislariGetir()
        {
            using (SQLiteConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                string sql = @"
                    SELECT
                        Id AS 'Satış No',
                        SaleDate AS 'Satış Tarihi',
                        TotalAmount AS 'Toplam Tutar'
                    FROM Sales
                    ORDER BY Id DESC
                    LIMIT 10;";

                using (SQLiteDataAdapter adapter =
                    new SQLiteDataAdapter(sql, con))
                {
                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvSonSatislar.DataSource = tablo;

                    if (dgvSonSatislar.Columns["Toplam Tutar"] != null)
                        dgvSonSatislar.Columns["Toplam Tutar"].DefaultCellStyle.Format = "N2";
                }
            }
        }

        // SON 7 GÜNÜN GRAFİK VERİLERİ
        private void GrafikVerileriniGetir()
        {
            grafikVerileri.Clear();
            grafikEtiketleri.Clear();

            Dictionary<string, decimal> satislar =
                new Dictionary<string, decimal>();

            DateTime baslangic = DateTime.Today.AddDays(-6);

            using (SQLiteConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                string sql = @"
                    SELECT
                        date(SaleDate) AS Gun,
                        COALESCE(SUM(TotalAmount), 0) AS Toplam
                    FROM Sales
                    WHERE date(SaleDate) >= @baslangic
                      AND date(SaleDate) <= date('now','localtime')
                    GROUP BY date(SaleDate);";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@baslangic",
                        baslangic.ToString("yyyy-MM-dd"));

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string gun = reader["Gun"].ToString();

                            decimal tutar =
                                Convert.ToDecimal(reader["Toplam"]);

                            satislar[gun] = tutar;
                        }
                    }
                }
            }

            for (int i = 0; i < 7; i++)
            {
                DateTime tarih = baslangic.AddDays(i);
                string anahtar = tarih.ToString("yyyy-MM-dd");

                decimal tutar = 0;

                if (satislar.ContainsKey(anahtar))
                    tutar = satislar[anahtar];

                grafikVerileri.Add(tutar);

                grafikEtiketleri.Add(
                    tarih.ToString("ddd", new CultureInfo("tr-TR")));
            }
        }

        // PDF OLARAK DIŞA AKTAR
        private void PdfOlustur()
        {
            using (PrintDocument belge = new PrintDocument())
            using (PrintDialog yazdirma = new PrintDialog())
            {
                belge.DocumentName = "Akilli Eczane Raporlari";
                belge.DefaultPageSettings.Landscape = true;
                belge.DefaultPageSettings.Margins =
                    new Margins(45, 45, 45, 45);

                pdfSayfaNo = 0;
                belge.PrintPage += PdfBelgesi_PrintPage;

                yazdirma.Document = belge;
                yazdirma.UseEXDialog = true;

                if (yazdirma.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        belge.PrinterSettings = yazdirma.PrinterSettings;
                        belge.Print();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "PDF oluşturulurken hata oluştu:\n" + ex.Message,
                            "PDF Hatası",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }

                belge.PrintPage -= PdfBelgesi_PrintPage;
            }
        }

        private void PdfBelgesi_PrintPage(
            object sender,
            PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle alan = e.MarginBounds;
            int x = alan.Left;
            int y = alan.Top;
            int genislik = alan.Width;

            using (Font baslikFont = new Font("Segoe UI", 20, FontStyle.Bold))
            using (Font altBaslikFont = new Font("Segoe UI", 12, FontStyle.Bold))
            using (Font normalFont = new Font("Segoe UI", 10))
            using (Font kucukFont = new Font("Segoe UI", 8))
            using (Brush lacivertFirca = new SolidBrush(lacivert))
            using (Brush morFirca = new SolidBrush(mor))
            using (Brush yaziFirca = new SolidBrush(yazi))
            using (Pen ayirici = new Pen(Color.LightGray, 1))
            {
                g.DrawString(
                    "AKILLI ECZANE - RAPORLAR",
                    baslikFont,
                    lacivertFirca,
                    x,
                    y);

                y += 38;

                g.DrawString(
                    "Rapor tarihi: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
                    normalFont,
                    yaziFirca,
                    x,
                    y);

                y += 28;
                g.DrawLine(ayirici, x, y, x + genislik, y);
                y += 18;

                if (pdfSayfaNo == 0)
                {
                    g.DrawString("GENEL ÖZET", altBaslikFont, morFirca, x, y);
                    y += 30;

                    g.DrawString("Bugünkü Satış: " + lblGunluk.Text,
                        normalFont, yaziFirca, x, y);
                    y += 23;

                    g.DrawString("Bu Ayki Gelir: " + lblAylik.Text,
                        normalFont, yaziFirca, x, y);
                    y += 23;

                    g.DrawString("Toplam İlaç: " + lblStok.Text,
                        normalFont, yaziFirca, x, y);
                    y += 23;

                    g.DrawString("Düşük Stok: " + lblKritik.Text,
                        normalFont, yaziFirca, x, y);
                    y += 35;

                    g.DrawString("EN ÇOK SATILAN İLAÇLAR",
                        altBaslikFont, morFirca, x, y);
                    y += 28;

                    PdfTabloCiz(g, dgvEnCokSatilan, x, y,
                        genislik, kucukFont, normalFont, out int tabloY1);
                }
                else if (pdfSayfaNo == 1)
                {
                    g.DrawString("SON KULLANMA TARİHİ TAKİBİ",
                        altBaslikFont, morFirca, x, y);
                    y += 30;

                    PdfTabloCiz(g, dgvTarihler, x, y,
                        genislik, kucukFont, normalFont, out int tabloY2);
                }
                else
                {
                    g.DrawString("SON SATIŞ İŞLEMLERİ",
                        altBaslikFont, morFirca, x, y);
                    y += 30;

                    PdfTabloCiz(g, dgvSonSatislar, x, y,
                        genislik, kucukFont, normalFont, out int tabloY3);
                }

                y = alan.Bottom - 18;

                g.DrawLine(ayirici, x, y, x + genislik, y);

                g.DrawString(
                    "Akıllı Eczane Otomasyonu - Sayfa " +
                    (pdfSayfaNo + 1).ToString(),
                    kucukFont,
                    yaziFirca,
                    x,
                    y + 4);
            }

            pdfSayfaNo++;
            e.HasMorePages = pdfSayfaNo < 3;
        }

        private void PdfTabloCiz(
            Graphics g,
            DataGridView tablo,
            int x,
            int y,
            int genislik,
            Font hucreFont,
            Font baslikFont,
            out int bitisY)
        {
            bitisY = y;

            if (tablo == null || tablo.Columns.Count == 0)
            {
                g.DrawString(
                    "Gösterilecek kayıt bulunmuyor.",
                    hucreFont,
                    Brushes.Gray,
                    x,
                    y);

                bitisY = y + 25;
                return;
            }

            int sutunSayisi = tablo.Columns.Count;
            int sutunGenisligi = Math.Max(1, genislik / sutunSayisi);
            int baslikYukseklik = 28;
            int satirYukseklik = 25;



            using (Brush yaziFirca = new SolidBrush(yazi))
            using (Brush baslikArkaPlan = new SolidBrush(lacivert))
            using (Brush beyazFirca = new SolidBrush(Color.White))
            using (Brush satirArkaPlan =
                new SolidBrush(Color.FromArgb(245, 242, 255)))
            using (Pen kenarlik = new Pen(Color.LightGray))
            {
                g.FillRectangle(
                    baslikArkaPlan,
                    x,
                    y,
                    genislik,
                    baslikYukseklik);

                for (int i = 0; i < sutunSayisi; i++)
                {
                    Rectangle hucre = new Rectangle(
                        x + i * sutunGenisligi,
                        y,
                        i == sutunSayisi - 1
                            ? genislik - i * sutunGenisligi
                            : sutunGenisligi,
                        baslikYukseklik);

                    g.DrawString(
                        tablo.Columns[i].HeaderText,
                        baslikFont,
                        beyazFirca,
                        new RectangleF(
                            hucre.X + 6,
                            hucre.Y + 6,
                            hucre.Width - 10,
                            hucre.Height - 8));

                    g.DrawRectangle(kenarlik, hucre);
                }

                y += baslikYukseklik;

                int satirIndex = 0;

                foreach (DataGridViewRow satir in tablo.Rows)
                {
                    if (satir.IsNewRow)
                        continue;

                    Brush arkaPlanFirca =
                        satirIndex % 2 == 0
                            ? satirArkaPlan
                            : Brushes.White;

                    g.FillRectangle(
                        arkaPlanFirca,
                        x,
                        y,
                        genislik,
                        satirYukseklik);

                    for (int i = 0; i < sutunSayisi; i++)
                    {
                        int hucreX = x + i * sutunGenisligi;

                        int hucreGenislik = i == sutunSayisi - 1
                            ? genislik - i * sutunGenisligi
                            : sutunGenisligi;

                        string deger = Convert.ToString(
                            satir.Cells[i].FormattedValue);

                        RectangleF metinAlani = new RectangleF(
                            hucreX + 6,
                            y + 5,
                            Math.Max(1, hucreGenislik - 10),
                            satirYukseklik - 7);

                        g.DrawString(
                            deger,
                            hucreFont,
                            yaziFirca,
                            metinAlani);

                        g.DrawRectangle(
                            kenarlik,
                            hucreX,
                            y,
                            hucreGenislik,
                            satirYukseklik);
                    }

                    y += satirYukseklik;
                    satirIndex++;
                }
            }

            bitisY = y;
        }
    }

    // SATIŞ GRAFİĞİ
    public class ReportChartPanel : Panel
    {
        private List<decimal> degerler = new List<decimal>();
        private List<string> etiketler = new List<string>();

        private Color mor = Color.FromArgb(126, 87, 255);
        private Color gri = Color.FromArgb(145, 150, 165);
        private Color cizgi = Color.FromArgb(235, 236, 244);

        public ReportChartPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        public void VerileriAyarla(
            List<decimal> yeniDegerler,
            List<string> yeniEtiketler)
        {
            degerler = new List<decimal>(yeniDegerler);
            etiketler = new List<string>(yeniEtiketler);

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (Width < 100 || Height < 100)
                return;

            int sol = 65;
            int sag = Width - 20;
            int ust = 20;
            int alt = Height - 45;

            if (degerler.Count == 0)
                return;

            decimal enYuksek = 0;

            foreach (decimal deger in degerler)
            {
                if (deger > enYuksek)
                    enYuksek = deger;
            }

            if (enYuksek <= 0)
                enYuksek = 100;

            using (Pen gridPen = new Pen(cizgi, 1))
            using (Pen grafikPen = new Pen(mor, 3))
            using (SolidBrush noktaBrush = new SolidBrush(mor))
            using (SolidBrush yaziBrush = new SolidBrush(gri))
            using (Font yaziFont = new Font("Segoe UI", 8))
            {
                // YATAY IZGARA ÇİZGİLERİ
                for (int i = 0; i <= 4; i++)
                {
                    int y = alt - ((alt - ust) * i / 4);

                    e.Graphics.DrawLine(
                        gridPen,
                        sol,
                        y,
                        sag,
                        y);

                    decimal deger = enYuksek * i / 4;

                    e.Graphics.DrawString(
                        deger.ToString("N0"),
                        yaziFont,
                        yaziBrush,
                        2,
                        y - 8);
                }

                // NOKTALAR
                List<PointF> noktalar = new List<PointF>();

                float aralik = (float)(sag - sol) /
                    Math.Max(1, degerler.Count - 1);

                for (int i = 0; i < degerler.Count; i++)
                {
                    float x = sol + i * aralik;

                    float y = alt -
                        (float)(degerler[i] / enYuksek) *
                        (alt - ust);

                    noktalar.Add(new PointF(x, y));

                    if (i < etiketler.Count)
                    {
                        SizeF boyut = e.Graphics.MeasureString(
                            etiketler[i],
                            yaziFont);

                        e.Graphics.DrawString(
                            etiketler[i],
                            yaziFont,
                            yaziBrush,
                            x - boyut.Width / 2,
                            alt + 10);
                    }
                }

                // GRAFİK ÇİZGİSİ
                if (noktalar.Count > 1)
                    e.Graphics.DrawLines(grafikPen, noktalar.ToArray());

                // NOKTA İŞARETLERİ
                foreach (PointF nokta in noktalar)
                {
                    e.Graphics.FillEllipse(
                        noktaBrush,
                        nokta.X - 4,
                        nokta.Y - 4,
                        8,
                        8);
                }
            }
        }
    }
}
