using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using EczaneOtomasyonu.Database;
using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EczaneOtomasyonu
{
    public partial class FrmIlacYonetimi : Form
    {
        private Color mor = Color.FromArgb(126, 87, 255);
        private Color arkaPlan = Color.FromArgb(244, 246, 253);
        private Color yazi = Color.FromArgb(55, 65, 90);
        private Color gri = Color.FromArgb(130, 138, 155);
        private Color alanRengi = Color.FromArgb(239, 242, 253);

        private Panel anaPanel;

        private RoundedPanel kartToplam, kartDusuk, kartSuresi;
        private RoundedPanel listePanel, formPanel;
        private RoundedPanel aramaPanel, bosPanel;

        private RoundedPanel panelAd, panelBarkod;
        private RoundedPanel panelEtken, panelKategori;
        private RoundedPanel panelFiyat, panelStok;
        private RoundedPanel panelMinimum, panelTarih;

        private LabelControl lblToplam, lblDusuk, lblSuresi;
        private LabelControl lblKayitSayisi, lblBosMesaj;
        private LabelControl lblFormBaslik;

        private LabelControl lblAd, lblBarkod;
        private LabelControl lblEtken, lblKategori;
        private LabelControl lblFiyat, lblStok;
        private LabelControl lblMinimum, lblTarih;

        private TextEdit txtArama, txtAd, txtBarkod, txtEtkenMadde;
        private ComboBoxEdit cmbKategori;
        private SpinEdit numFiyat, numStok, numMinimum;
        private DateEdit dtpTarih;

        private GridControl gridIlaclar;
        private GridView gridView;

        private SimpleButton btnEkle, btnGuncelle, btnSil, btnTemizle;

        private int seciliIlacId = 0;

        public FrmIlacYonetimi()
        {
            InitializeComponent();
            Controls.Clear();

            EkraniOlustur();
            IlaclariListele();
            OzetleriGuncelle();
        }

        private LabelControl Etiket(
            string metin, int boyut, Color renk, bool kalin)
        {
            LabelControl lbl = new LabelControl();

            lbl.Text = metin;
            lbl.Appearance.ForeColor = renk;
            lbl.Appearance.Font = new Font(
                "Segoe UI",
                boyut,
                kalin ? FontStyle.Bold : FontStyle.Regular);

            lbl.AutoSizeMode = LabelAutoSizeMode.None;

            return lbl;
        }

        private void EkraniOlustur()
        {
            Text = "Akıllı Eczane - İlaç Yönetimi";
            WindowState = FormWindowState.Normal;
            StartPosition = FormStartPosition.Manual;
            MinimumSize = Size.Empty;
            BackColor = arkaPlan;

            anaPanel = new Panel();
            anaPanel.Dock = DockStyle.Fill;
            anaPanel.AutoScroll = true;
            anaPanel.BackColor = arkaPlan;
            Controls.Add(anaPanel);

            LabelControl baslik = Etiket(
                "İlaç Yönetimi", 25, yazi, true);

            baslik.Location = new Point(32, 18);
            baslik.Size = new Size(450, 42);
            anaPanel.Controls.Add(baslik);

            LabelControl altBaslik = Etiket(
                "İlaç kayıtlarını görüntüleyin ve yönetin.",
                11, gri, false);

            altBaslik.Location = new Point(35, 60);
            altBaslik.Size = new Size(450, 25);
            anaPanel.Controls.Add(altBaslik);

            // ÖZET KARTLARI

            kartToplam = OzetKartiOlustur(
                "Toplam İlaç", "0", "Kayıtlı ilaç çeşidi",
                Color.FromArgb(126, 87, 255), out lblToplam);

            kartDusuk = OzetKartiOlustur(
                "Düşük Stok", "0", "Kontrol edilmesi gerekenler",
                Color.FromArgb(225, 165, 50), out lblDusuk);

            kartSuresi = OzetKartiOlustur(
                "Süresi Dolan", "0", "Son kullanma tarihi geçmiş",
                Color.FromArgb(220, 85, 105), out lblSuresi);

            anaPanel.Controls.Add(kartToplam);
            anaPanel.Controls.Add(kartDusuk);
            anaPanel.Controls.Add(kartSuresi);

            // İLAÇ LİSTESİ

            listePanel = new RoundedPanel();
            listePanel.BackColor = Color.White;
            listePanel.CornerRadius = 18;
            listePanel.Location = new Point(28, 245);
            listePanel.Size = new Size(1000, 285);
            anaPanel.Controls.Add(listePanel);

            LabelControl listeBaslik = Etiket(
                "İlaç Listesi", 17, yazi, true);

            listeBaslik.Location = new Point(25, 17);
            listeBaslik.Size = new Size(300, 32);
            listePanel.Controls.Add(listeBaslik);

            LabelControl rozet = Etiket(
                "Kayıt ekranı", 10,
                Color.FromArgb(39, 160, 100), true);

            rozet.Appearance.BackColor =
                Color.FromArgb(222, 248, 235);

            rozet.Appearance.Options.UseBackColor = true;

            rozet.Appearance.TextOptions.HAlignment =
                DevExpress.Utils.HorzAlignment.Center;

            rozet.Location = new Point(850, 18);
            rozet.Size = new Size(115, 28);
            listePanel.Controls.Add(rozet);

            // ARAMA PANELİ

            aramaPanel = YuvarlakPanelOlustur(
                25, 62, 940, 48, 12, alanRengi);

            listePanel.Controls.Add(aramaPanel);

            txtArama = new TextEdit();

            txtArama.Properties.NullValuePrompt =
                "⌕   İlaç adı veya barkod ile ara...";

            txtArama.Properties.NullValuePromptShowForEmptyValue = true;

            EditorStili(txtArama);
            txtArama.Dock = DockStyle.Fill;

            aramaPanel.Padding = new Padding(10, 3, 10, 3);
            aramaPanel.Controls.Add(txtArama);

            txtArama.TextChanged += TxtArama_TextChanged;

            LabelControl kayitliBaslik = Etiket(
                "Kayıtlı ilaçlar", 12, yazi, true);

            kayitliBaslik.Location = new Point(25, 122);
            kayitliBaslik.Size = new Size(250, 25);
            listePanel.Controls.Add(kayitliBaslik);

            lblKayitSayisi = Etiket(
                "0 kayıt", 10, gri, false);

            lblKayitSayisi.Location = new Point(850, 122);
            lblKayitSayisi.Size = new Size(110, 25);
            listePanel.Controls.Add(lblKayitSayisi);

            // GRID

            gridIlaclar = new GridControl();
            gridView = new GridView(gridIlaclar);

            gridIlaclar.MainView = gridView;
            gridIlaclar.ViewCollection.Add(gridView);

            gridIlaclar.Location = new Point(25, 155);
            gridIlaclar.Size = new Size(940, 100);

            listePanel.Controls.Add(gridIlaclar);

            gridView.OptionsBehavior.Editable = false;
            gridView.OptionsView.ShowGroupPanel = false;
            gridView.OptionsView.ShowIndicator = false;
            gridView.OptionsSelection.EnableAppearanceFocusedCell = false;

            gridView.Appearance.Row.Font = new Font("Segoe UI", 9);
            gridView.Appearance.Row.Options.UseFont = true;
            gridView.RowHeight = 32;

            gridView.FocusedRowChanged += GridView_FocusedRowChanged;

            // BOŞ LİSTE PANELİ

            bosPanel = YuvarlakPanelOlustur(
                25, 160, 940, 75, 12, alanRengi);

            bosPanel.Padding = new Padding(10);
            listePanel.Controls.Add(bosPanel);

            lblBosMesaj = Etiket(
                "Henüz ilaç kaydı bulunmuyor.",
                12, gri, false);

            lblBosMesaj.Dock = DockStyle.Fill;

            lblBosMesaj.Appearance.TextOptions.HAlignment =
                DevExpress.Utils.HorzAlignment.Center;

            lblBosMesaj.Appearance.TextOptions.VAlignment =
                DevExpress.Utils.VertAlignment.Center;

            bosPanel.Controls.Add(lblBosMesaj);

            // YENİ İLAÇ FORMU

            formPanel = new RoundedPanel();
            formPanel.BackColor = Color.White;
            formPanel.CornerRadius = 18;
            formPanel.Location = new Point(28, 550);
            formPanel.Size = new Size(1000, 590);

            anaPanel.Controls.Add(formPanel);

            lblFormBaslik = Etiket(
                "Yeni İlaç Ekle", 20, yazi, true);

            lblFormBaslik.Location = new Point(25, 20);
            lblFormBaslik.Size = new Size(400, 35);
            formPanel.Controls.Add(lblFormBaslik);

            LabelControl formAciklama = Etiket(
                "İlaç bilgilerini aşağıdaki alanlara girin.",
                11, gri, false);

            formAciklama.Location = new Point(27, 57);
            formAciklama.Size = new Size(450, 25);
            formPanel.Controls.Add(formAciklama);

            // SOL SÜTUN

            txtAd = MetinAlani(
                "İlaç adı", "İlaç adını girin",
                25, 105, out lblAd, out panelAd);

            txtEtkenMadde = MetinAlani(
                "Etken madde", "Etken madde",
                25, 195, out lblEtken, out panelEtken);

            numFiyat = SayiAlani(
                "Fiyat (TL)", 25, 285, true,
                out lblFiyat, out panelFiyat);

            numMinimum = SayiAlani(
                "Minimum stok", 25, 375, false,
                out lblMinimum, out panelMinimum);

            // SAĞ SÜTUN

            txtBarkod = MetinAlani(
                "Barkod", "Barkod numarası",
                510, 105, out lblBarkod, out panelBarkod);

            EtiketEkle(
                "Kategori", 510, 195,
                out lblKategori);

            cmbKategori = new ComboBoxEdit();

            cmbKategori.Properties.NullValuePrompt = "Kategori seçin";

            cmbKategori.Properties.TextEditStyle =
                DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;

            cmbKategori.Properties.Items.AddRange(new object[]
            {
                "Ağrı Kesici",
                "Antibiyotik",
                "Vitamin",
                "Soğuk Algınlığı",
                "Mide İlacı",
                "Diğer"
            });

            EditorStili(cmbKategori);

            panelKategori = YuvarlakPanelOlustur(
                510, 221, 440, 48, 12, alanRengi);

            panelKategori.Padding = new Padding(10, 3, 10, 3);
            cmbKategori.Dock = DockStyle.Fill;
            panelKategori.Controls.Add(cmbKategori);
            formPanel.Controls.Add(panelKategori);

            numStok = SayiAlani(
                "Stok miktarı", 510, 285, false,
                out lblStok, out panelStok);

            EtiketEkle(
                "Son kullanma tarihi", 510, 375,
                out lblTarih);

            dtpTarih = new DateEdit();

            dtpTarih.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
            dtpTarih.Properties.DisplayFormat.FormatType =
                DevExpress.Utils.FormatType.DateTime;

            dtpTarih.Properties.EditFormat.FormatString = "dd.MM.yyyy";
            dtpTarih.Properties.EditFormat.FormatType =
                DevExpress.Utils.FormatType.DateTime;

            dtpTarih.EditValue = DateTime.Today;

            EditorStili(dtpTarih);

            panelTarih = YuvarlakPanelOlustur(
                510, 401, 440, 48, 12, alanRengi);

            panelTarih.Padding = new Padding(10, 3, 10, 3);
            dtpTarih.Dock = DockStyle.Fill;
            panelTarih.Controls.Add(dtpTarih);
            formPanel.Controls.Add(panelTarih);

            // BUTONLAR

            btnEkle = Buton("＋   İLAÇ EKLE", mor);
            btnEkle.Location = new Point(25, 500);
            btnEkle.Size = new Size(940, 60);
            btnEkle.Click += BtnEkle_Click;
            formPanel.Controls.Add(btnEkle);

            btnGuncelle = Buton(
                "GÜNCELLE", Color.FromArgb(65, 155, 220));

            btnGuncelle.Location = new Point(25, 500);
            btnGuncelle.Size = new Size(440, 60);
            btnGuncelle.Visible = false;
            btnGuncelle.Click += BtnGuncelle_Click;
            formPanel.Controls.Add(btnGuncelle);

            btnSil = Buton(
                "SİL", Color.FromArgb(220, 80, 95));

            btnSil.Location = new Point(480, 500);
            btnSil.Size = new Size(200, 60);
            btnSil.Visible = false;
            btnSil.Click += BtnSil_Click;
            formPanel.Controls.Add(btnSil);

            btnTemizle = Buton(
                "TEMİZLE", Color.FromArgb(112, 120, 140));

            btnTemizle.Location = new Point(695, 500);
            btnTemizle.Size = new Size(270, 60);
            btnTemizle.Click += BtnTemizle_Click;
            formPanel.Controls.Add(btnTemizle);

            anaPanel.Resize += AnaPanel_Resize;
            Shown += FrmIlacYonetimi_Shown;
        }

        private RoundedPanel YuvarlakPanelOlustur(
            int x, int y, int width, int height,
            int radius, Color renk)
        {
            RoundedPanel panel = new RoundedPanel();

            panel.CornerRadius = radius;
            panel.BackColor = renk;
            panel.Location = new Point(x, y);
            panel.Size = new Size(width, height);

            return panel;
        }

        private RoundedPanel OzetKartiOlustur(
            string baslik,
            string deger,
            string aciklama,
            Color renk,
            out LabelControl sayi)
        {
            RoundedPanel kart = new RoundedPanel();

            kart.BackColor = Color.White;
            kart.CornerRadius = 18;
            kart.Size = new Size(300, 112);

            LabelControl lblBaslik = Etiket(
                baslik, 12, gri, true);

            lblBaslik.Location = new Point(20, 14);
            lblBaslik.Size = new Size(260, 24);

            sayi = Etiket(deger, 26, renk, true);
            sayi.Location = new Point(20, 40);
            sayi.Size = new Size(250, 36);

            LabelControl lblAciklama = Etiket(
                aciklama, 10, gri, false);

            lblAciklama.Location = new Point(20, 80);
            lblAciklama.Size = new Size(270, 20);

            kart.Controls.Add(lblBaslik);
            kart.Controls.Add(sayi);
            kart.Controls.Add(lblAciklama);

            return kart;
        }

        private void EtiketEkle(
            string metin, int x, int y,
            out LabelControl sonuc)
        {
            sonuc = Etiket(metin, 11, gri, true);

            sonuc.Location = new Point(x, y);
            sonuc.Size = new Size(440, 24);

            formPanel.Controls.Add(sonuc);
        }

        private TextEdit MetinAlani(
            string baslik,
            string ipucu,
            int x,
            int y,
            out LabelControl etiket,
            out RoundedPanel panel)
        {
            EtiketEkle(baslik, x, y, out etiket);

            TextEdit alan = new TextEdit();

            alan.Properties.NullValuePrompt = ipucu;
            alan.Properties.NullValuePromptShowForEmptyValue = true;

            EditorStili(alan);

            panel = YuvarlakPanelOlustur(
                x, y + 26, 440, 48, 12, alanRengi);

            panel.Padding = new Padding(10, 3, 10, 3);

            alan.Dock = DockStyle.Fill;
            panel.Controls.Add(alan);

            formPanel.Controls.Add(panel);

            return alan;
        }

        private SpinEdit SayiAlani(
            string baslik,
            int x,
            int y,
            bool ondalikli,
            out LabelControl etiket,
            out RoundedPanel panel)
        {
            EtiketEkle(baslik, x, y, out etiket);

            SpinEdit alan = new SpinEdit();

            alan.Properties.MinValue = 0;
            alan.Properties.MaxValue = 1000000;
            alan.Properties.IsFloatValue = ondalikli;

            EditorStili(alan);

            panel = YuvarlakPanelOlustur(
                x, y + 26, 440, 48, 12, alanRengi);

            panel.Padding = new Padding(10, 3, 10, 3);

            alan.Dock = DockStyle.Fill;
            panel.Controls.Add(alan);

            formPanel.Controls.Add(panel);

            return alan;
        }

        private void EditorStili(TextEdit alan)
        {
            alan.Properties.Appearance.Font =
                new Font("Segoe UI", 12);

            alan.Properties.Appearance.BackColor = alanRengi;
            alan.Properties.Appearance.Options.UseBackColor = true;

            alan.Properties.BorderStyle =
                DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        }

        private void EditorStili(ComboBoxEdit alan)
        {
            alan.Properties.Appearance.Font =
                new Font("Segoe UI", 12);

            alan.Properties.Appearance.BackColor = alanRengi;
            alan.Properties.Appearance.Options.UseBackColor = true;

            alan.Properties.BorderStyle =
                DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        }

        private void EditorStili(SpinEdit alan)
        {
            alan.Properties.Appearance.Font =
                new Font("Segoe UI", 12);

            alan.Properties.Appearance.BackColor = alanRengi;
            alan.Properties.Appearance.Options.UseBackColor = true;

            alan.Properties.BorderStyle =
                DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        }

        private void EditorStili(DateEdit alan)
        {
            alan.Properties.Appearance.Font =
                new Font("Segoe UI", 12);

            alan.Properties.Appearance.BackColor = alanRengi;
            alan.Properties.Appearance.Options.UseBackColor = true;

            alan.Properties.BorderStyle =
                DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        }

        private SimpleButton Buton(string metin, Color renk)
        {
            SimpleButton btn = new SimpleButton();

            btn.Text = metin;

            btn.Appearance.BackColor = renk;
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;

            btn.ButtonStyle =
                DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

            btn.LookAndFeel.UseDefaultLookAndFeel = false;

            btn.Resize += (s, e) =>
            {
                if (btn.Width <= 0 || btn.Height <= 0)
                    return;

                using (GraphicsPath path = new GraphicsPath())
                {
                    int radius = 14;
                    int cap = radius * 2;

                    path.AddArc(0, 0, cap, cap, 180, 90);

                    path.AddArc(
                        btn.Width - cap - 1, 0,
                        cap, cap, 270, 90);

                    path.AddArc(
                        btn.Width - cap - 1,
                        btn.Height - cap - 1,
                        cap, cap, 0, 90);

                    path.AddArc(
                        0, btn.Height - cap - 1,
                        cap, cap, 90, 90);

                    path.CloseFigure();

                    btn.Region = new Region(path);
                }
            };

            return btn;
        }

        private void FrmIlacYonetimi_Shown(
            object sender, EventArgs e)
        {
            YerlesimiAyarla();
        }

        private void AnaPanel_Resize(
            object sender, EventArgs e)
        {
            YerlesimiAyarla();
        }

        private void YerlesimiAyarla()
        {
            if (anaPanel == null || listePanel == null)
                return;

            int genislik = Math.Max(
                700, anaPanel.ClientSize.Width - 56);

            int kartBosluk = 12;

            int kartGenislik =
                (genislik - 2 * kartBosluk) / 3;

            kartToplam.Location = new Point(28, 115);

            kartDusuk.Location = new Point(
                28 + kartGenislik + kartBosluk, 115);

            kartSuresi.Location = new Point(
                28 + (kartGenislik + kartBosluk) * 2, 115);

            kartToplam.Size = new Size(kartGenislik, 112);
            kartDusuk.Size = new Size(kartGenislik, 112);
            kartSuresi.Size = new Size(kartGenislik, 112);

            listePanel.Width = genislik;
            formPanel.Width = genislik;

            int icerik = genislik - 50;

            aramaPanel.Width = icerik;
            bosPanel.Width = icerik;

            gridIlaclar.Width = icerik;
            lblKayitSayisi.Left = icerik - 110;

            listePanel.Controls[1].Left = genislik - 145;

            int sutun = (icerik - 35) / 2;
            int sagX = 25 + sutun + 35;

            // SOL SÜTUN
            panelAd.Left = 25;
            panelAd.Width = sutun;
            lblAd.Left = 25;

            panelEtken.Left = 25;
            panelEtken.Width = sutun;
            lblEtken.Left = 25;

            panelFiyat.Left = 25;
            panelFiyat.Width = sutun;
            lblFiyat.Left = 25;

            panelMinimum.Left = 25;
            panelMinimum.Width = sutun;
            lblMinimum.Left = 25;

            // SAĞ SÜTUN
            panelBarkod.Left = sagX;
            panelBarkod.Width = sutun;
            lblBarkod.Left = sagX;

            panelKategori.Left = sagX;
            panelKategori.Width = sutun;
            lblKategori.Left = sagX;

            panelStok.Left = sagX;
            panelStok.Width = sutun;
            lblStok.Left = sagX;

            panelTarih.Left = sagX;
            panelTarih.Width = sutun;
            lblTarih.Left = sagX;

            btnEkle.Width = icerik;
        }

        private void IlaclariListele()
        {
            try
            {
                using (SQLiteConnection con =
                    DatabaseHelper.GetConnection())
                {
                    con.Open();

                    string sql = @"
                        SELECT
                            Id,
                            Name AS 'İlaç Adı',
                            Barcode AS 'Barkod',
                            ActiveIngredient AS 'Etken Madde',
                            Category AS 'Kategori',
                            Price AS 'Fiyat (TL)',
                            Stock AS 'Stok',
                            MinimumStock AS 'Minimum Stok',
                            ExpiryDate AS 'Son Kullanma Tarihi'
                        FROM Medicines
                        WHERE Name LIKE @arama
                           OR Barcode LIKE @arama
                        ORDER BY Name;";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(sql, con))
                    {
                        string arama = txtArama == null
                            ? ""
                            : txtArama.Text.Trim();

                        cmd.Parameters.AddWithValue(
                            "@arama", "%" + arama + "%");

                        using (SQLiteDataAdapter adapter =
                            new SQLiteDataAdapter(cmd))
                        {
                            DataTable tablo = new DataTable();
                            adapter.Fill(tablo);
                            gridIlaclar.DataSource = tablo;
                        }
                    }

                    if (gridView.Columns["Id"] != null)
                        gridView.Columns["Id"].Visible = false;

                    lblKayitSayisi.Text =
                        gridView.RowCount + " kayıt";

                    bool bos = gridView.RowCount == 0;

                    bosPanel.Visible = bos;
                    gridIlaclar.Visible = !bos;
                }

                OzetleriGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "İlaçlar listelenirken hata oluştu: " +
                    ex.Message);
            }
        }

        private void OzetleriGuncelle()
        {
            try
            {
                using (SQLiteConnection con =
                    DatabaseHelper.GetConnection())
                {
                    con.Open();

                    string sql = @"
                        SELECT
                            COUNT(*) AS Toplam,
                            SUM(CASE
                                WHEN Stock <= MinimumStock
                                THEN 1 ELSE 0
                            END) AS Dusuk,
                            SUM(CASE
                                WHEN date(ExpiryDate) < date('now')
                                THEN 1 ELSE 0
                            END) AS Suresi
                        FROM Medicines;";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(sql, con))
                    using (SQLiteDataReader reader =
                        cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblToplam.Text =
                                reader["Toplam"].ToString();

                            lblDusuk.Text =
                                reader["Dusuk"] == DBNull.Value
                                ? "0" : reader["Dusuk"].ToString();

                            lblSuresi.Text =
                                reader["Suresi"] == DBNull.Value
                                ? "0" : reader["Suresi"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Özet bilgiler alınamadı: " + ex.Message);
            }
        }

        private void TxtArama_TextChanged(
            object sender, EventArgs e)
        {
            IlaclariListele();
        }

        private void GridView_FocusedRowChanged(
            object sender, FocusedRowChangedEventArgs e)
        {
            IlacSecildi();
        }

        private void IlacSecildi()
        {
            int satir = gridView.FocusedRowHandle;

            if (satir < 0)
                return;

            object id = gridView.GetRowCellValue(satir, "Id");

            if (id == null || id == DBNull.Value)
                return;

            seciliIlacId = Convert.ToInt32(id);

            txtAd.Text = Convert.ToString(
                gridView.GetRowCellValue(satir, "İlaç Adı"));

            txtBarkod.Text = Convert.ToString(
                gridView.GetRowCellValue(satir, "Barkod"));

            txtEtkenMadde.Text = Convert.ToString(
                gridView.GetRowCellValue(satir, "Etken Madde"));

            cmbKategori.Text = Convert.ToString(
                gridView.GetRowCellValue(satir, "Kategori"));

            object fiyat =
                gridView.GetRowCellValue(satir, "Fiyat (TL)");

            object stok =
                gridView.GetRowCellValue(satir, "Stok");

            object minimum =
                gridView.GetRowCellValue(satir, "Minimum Stok");

            numFiyat.Value =
                fiyat == null || fiyat == DBNull.Value
                ? 0 : Convert.ToDecimal(fiyat);

            numStok.Value =
                stok == null || stok == DBNull.Value
                ? 0 : Convert.ToDecimal(stok);

            numMinimum.Value =
                minimum == null || minimum == DBNull.Value
                ? 0 : Convert.ToDecimal(minimum);

            DateTime tarih;

            object tarihDegeri =
                gridView.GetRowCellValue(
                    satir, "Son Kullanma Tarihi");

            if (DateTime.TryParse(
                Convert.ToString(tarihDegeri), out tarih))
            {
                dtpTarih.DateTime = tarih;
            }

            lblFormBaslik.Text =
                "İlaç Bilgilerini Düzenle";

            btnEkle.Visible = false;
            btnGuncelle.Visible = true;
            btnSil.Visible = true;
        }

        private void FormuTemizle()
        {
            seciliIlacId = 0;

            txtAd.EditValue = null;
            txtBarkod.EditValue = null;
            txtEtkenMadde.EditValue = null;

            cmbKategori.SelectedIndex = -1;

            numFiyat.Value = 0;
            numStok.Value = 0;
            numMinimum.Value = 0;

            dtpTarih.EditValue = DateTime.Today;

            lblFormBaslik.Text = "Yeni İlaç Ekle";

            btnEkle.Visible = true;
            btnGuncelle.Visible = false;
            btnSil.Visible = false;

            gridView.ClearSelection();
        }

        private void BtnTemizle_Click(
            object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void ParametreleriEkle(SQLiteCommand cmd)
        {
            cmd.Parameters.AddWithValue(
                "@name", txtAd.Text.Trim());

            cmd.Parameters.AddWithValue(
                "@barcode",
                string.IsNullOrWhiteSpace(txtBarkod.Text)
                ? (object)DBNull.Value
                : txtBarkod.Text.Trim());

            cmd.Parameters.AddWithValue(
                "@active", txtEtkenMadde.Text.Trim());

            cmd.Parameters.AddWithValue(
                "@category", cmbKategori.Text);

            cmd.Parameters.AddWithValue(
                "@price", numFiyat.Value);

            cmd.Parameters.AddWithValue(
                "@stock", Convert.ToInt32(numStok.Value));

            cmd.Parameters.AddWithValue(
                "@minimum", Convert.ToInt32(numMinimum.Value));

            cmd.Parameters.AddWithValue(
                "@expiry",
                dtpTarih.DateTime.ToString("yyyy-MM-dd"));
        }

        private bool IlacKontrol()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show("İlaç adı boş bırakılamaz.");
                txtAd.Focus();
                return false;
            }

            return true;
        }

        private void BtnEkle_Click(
            object sender, EventArgs e)
        {
            if (!IlacKontrol())
                return;

            try
            {
                using (SQLiteConnection con =
                    DatabaseHelper.GetConnection())
                {
                    con.Open();

                    string sql = @"
                        INSERT INTO Medicines
                        (Name, Barcode, ActiveIngredient, Category,
                         Price, Stock, MinimumStock, ExpiryDate)
                        VALUES
                        (@name, @barcode, @active, @category,
                         @price, @stock, @minimum, @expiry);";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(sql, con))
                    {
                        ParametreleriEkle(cmd);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("İlaç başarıyla eklendi.");

                FormuTemizle();
                IlaclariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kayıt hatası: " + ex.Message);
            }
        }

        private void BtnGuncelle_Click(
            object sender, EventArgs e)
        {
            if (seciliIlacId == 0 || !IlacKontrol())
                return;

            try
            {
                using (SQLiteConnection con =
                    DatabaseHelper.GetConnection())
                {
                    con.Open();

                    string sql = @"
                        UPDATE Medicines SET
                            Name = @name,
                            Barcode = @barcode,
                            ActiveIngredient = @active,
                            Category = @category,
                            Price = @price,
                            Stock = @stock,
                            MinimumStock = @minimum,
                            ExpiryDate = @expiry
                        WHERE Id = @id;";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(sql, con))
                    {
                        ParametreleriEkle(cmd);

                        cmd.Parameters.AddWithValue(
                            "@id", seciliIlacId);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "İlaç bilgileri güncellendi.");

                FormuTemizle();
                IlaclariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Güncelleme hatası: " + ex.Message);
            }
        }

        private void BtnSil_Click(
            object sender, EventArgs e)
        {
            if (seciliIlacId == 0)
                return;

            DialogResult cevap = MessageBox.Show(
                "Seçili ilacı silmek istediğine emin misin?",
                "İlaç Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (cevap != DialogResult.Yes)
                return;

            try
            {
                using (SQLiteConnection con =
                    DatabaseHelper.GetConnection())
                {
                    con.Open();

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(
                            "DELETE FROM Medicines WHERE Id=@id;",
                            con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@id", seciliIlacId);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("İlaç silindi.");

                FormuTemizle();
                IlaclariListele();
            }
            catch (SQLiteException)
            {
                MessageBox.Show(
                    "Bu ilaç başka işlemlerde kullanıldığı için silinemiyor.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Silme hatası: " + ex.Message);
            }
        }
    }
}
