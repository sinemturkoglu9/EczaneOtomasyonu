using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using EczaneOtomasyonu.Business;

namespace EczaneOtomasyonu
{
    public partial class FrmIlacSorgulama : Form
    {
        private readonly Color mor = Color.FromArgb(126, 87, 255);
        private readonly Color lacivert = Color.FromArgb(23, 29, 53);
        private readonly Color arkaPlan = Color.FromArgb(240, 243, 250);
        private readonly Color kartRengi = Color.FromArgb(248, 247, 252);
        private readonly Color yazi = Color.FromArgb(45, 55, 75);
        private readonly Color gri = Color.FromArgb(110, 120, 140);

        private TextEdit txtIlacAdi;
        private SimpleButton btnSorgula;
        private LabelControl lblDurum;

        private TableLayoutPanel bilgiTablosu;
        private Panel sonucIcerik;

        private IlacSorgulamaManager manager;

        public FrmIlacSorgulama()
        {
            InitializeComponent();
            Controls.Clear();

            manager = new IlacSorgulamaManager();

            EkraniOlustur();
        }

        private LabelControl Etiket(
            string metin,
            int boyut,
            Color renk,
            bool kalin = false)
        {
            LabelControl lbl = new LabelControl();

            lbl.Text = metin;
            lbl.Appearance.Font = new Font(
                "Segoe UI",
                boyut,
                kalin ? FontStyle.Bold : FontStyle.Regular);

            lbl.Appearance.ForeColor = renk;
            lbl.AutoSizeMode = LabelAutoSizeMode.None;

            return lbl;
        }

        private void EkraniOlustur()
        {
            Text = "İlaç Sorgulama";
            BackColor = arkaPlan;
            MinimumSize = new Size(900, 650);

            Panel anaPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = arkaPlan,
                AutoScroll = true,
                Padding = new Padding(28, 20, 28, 25)
            };

            Controls.Add(anaPanel);

            // SAYFA BAŞLIĞI

            LabelControl baslik = Etiket(
                "İlaç Sorgulama",
                25,
                lacivert,
                true);

            baslik.Location = new Point(5, 5);
            baslik.Size = new Size(600, 42);
            anaPanel.Controls.Add(baslik);

            LabelControl aciklama = Etiket(
                "İlaçların kullanım ve güvenlik bilgilerini inceleyin.",
                10,
                gri);

            aciklama.Location = new Point(8, 49);
            aciklama.Size = new Size(800, 25);
            anaPanel.Controls.Add(aciklama);

            // ARAMA PANELİ

            RoundedPanel aramaKart = new RoundedPanel
            {
                BackColor = Color.White,
                CornerRadius = 16,
                Location = new Point(5, 95),
                Size = new Size(
                    anaPanel.ClientSize.Width - 55,
                    135),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            anaPanel.Controls.Add(aramaKart);

            LabelControl aramaBaslik = Etiket(
                "İlaç adını girin",
                12,
                yazi,
                true);

            aramaBaslik.Location = new Point(22, 17);
            aramaBaslik.Size = new Size(300, 25);
            aramaKart.Controls.Add(aramaBaslik);

            txtIlacAdi = new TextEdit
            {
                Location = new Point(22, 53),
                Size = new Size(aramaKart.Width - 190, 43),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            txtIlacAdi.Properties.NullValuePrompt = "Örn: Parol";
            txtIlacAdi.Properties.NullValuePromptShowForEmptyValue = true;

            txtIlacAdi.Properties.Appearance.Font =
                new Font("Segoe UI", 11);

            txtIlacAdi.Properties.Appearance.BackColor =
                Color.FromArgb(246, 247, 250);

            txtIlacAdi.Properties.BorderStyle =
                DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

            txtIlacAdi.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    BtnSorgula_Click(s, e);
                }
            };

            aramaKart.Controls.Add(txtIlacAdi);

            // SORGULA BUTONU

            btnSorgula = new SimpleButton
            {
                Text = "SORGULA",
                Size = new Size(125, 43),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(aramaKart.Width - 145, 53)
            };

            btnSorgula.Appearance.BackColor = mor;
            btnSorgula.Appearance.ForeColor = Color.White;
            btnSorgula.Appearance.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            btnSorgula.Appearance.Options.UseBackColor = true;
            btnSorgula.Appearance.Options.UseForeColor = true;
            btnSorgula.Appearance.Options.UseFont = true;

            btnSorgula.ButtonStyle =
                DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

            btnSorgula.Click += BtnSorgula_Click;
            aramaKart.Controls.Add(btnSorgula);

            // DURUM BİLGİSİ

            lblDurum = Etiket(
                "Sorgulamak istediğiniz ilacın adını girin.",
                9,
                gri);

            lblDurum.Location = new Point(24, 103);
            lblDurum.Size = new Size(750, 22);
            aramaKart.Controls.Add(lblDurum);

            // SONUÇ PANELİ

            RoundedPanel sonucKart = new RoundedPanel
            {
                BackColor = Color.White,
                CornerRadius = 16,
                Location = new Point(5, 250),
                Size = new Size(
                    anaPanel.ClientSize.Width - 55,
                    760),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            anaPanel.Controls.Add(sonucKart);

            LabelControl sonucBaslik = Etiket(
                "İlaç Bilgileri",
                20,
                lacivert,
                true);

            sonucBaslik.Location = new Point(23, 20);
            sonucBaslik.Size = new Size(400, 35);
            sonucKart.Controls.Add(sonucBaslik);

            sonucIcerik = new Panel
            {
                Location = new Point(22, 68),
                Size = new Size(
                    sonucKart.Width - 44,
                    670),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Bottom |
                         AnchorStyles.Left |
                         AnchorStyles.Right,
                AutoScroll = true,
                BackColor = Color.White
            };

            sonucKart.Controls.Add(sonucIcerik);

            // BİLGİ TABLOSU

            bilgiTablosu = new TableLayoutPanel
            {
                Location = new Point(0, 0),
                Width = sonucIcerik.ClientSize.Width - 15,
                Height = 570,
                ColumnCount = 2,
                RowCount = 3,
                BackColor = Color.White,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize
            };

            bilgiTablosu.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            bilgiTablosu.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            bilgiTablosu.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 155));

            bilgiTablosu.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 220));

            bilgiTablosu.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 195));

            sonucIcerik.Controls.Add(bilgiTablosu);

            // İLK AÇILIŞTA KUTULAR BOŞ

            SonuclariGoster(new Dictionary<string, string>());
        }

        // BİLGİ GETİR

        private string BilgiGetir(
            Dictionary<string, string> bilgiler,
            string alan)
        {
            if (bilgiler != null &&
                bilgiler.ContainsKey(alan) &&
                !string.IsNullOrWhiteSpace(bilgiler[alan]))
            {
                return bilgiler[alan].Trim();
            }

            // Bilgi yoksa kutu boş kalacak.
            return "";
        }

        // RİSK BİLGİLERİ

        private string RiskBilgileriniBirleştir(
            Dictionary<string, string> bilgiler)
        {
            return BilgiGetir(
                bilgiler,
                "Riskli Durumlar");
        }

        // BİLGİ KARTI OLUŞTURMA

        private RoundedPanel BilgiKartiOlustur(
            string baslik,
            string icerik)
        {
            RoundedPanel kart = new RoundedPanel
            {
                BackColor = kartRengi,
                CornerRadius = 16,
                Dock = DockStyle.Fill,
                Margin = new Padding(7)
            };

            LabelControl lblBaslik = Etiket(
                baslik,
                12,
                mor,
                true);

            lblBaslik.Location = new Point(18, 15);
            lblBaslik.Size = new Size(450, 28);

            lblBaslik.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;

            kart.Controls.Add(lblBaslik);

            MemoEdit memo = new MemoEdit
            {
                Location = new Point(15, 47),
                Size = new Size(
                    kart.Width - 30,
                    kart.Height - 58),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Bottom |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            memo.Text = icerik ?? "";

            memo.Properties.ReadOnly = true;

            memo.Properties.BorderStyle =
                DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

            memo.Properties.ScrollBars = ScrollBars.Vertical;
            memo.Properties.WordWrap = true;

            memo.Properties.Appearance.Font =
                new Font("Segoe UI", 10);

            memo.Properties.Appearance.ForeColor = yazi;
            memo.Properties.Appearance.BackColor = kartRengi;

            memo.Properties.AppearanceFocused.BackColor = kartRengi;

            kart.Controls.Add(memo);

            return kart;
        }

        // SONUÇLARI GÖSTER

        private void SonuclariGoster(
            Dictionary<string, string> bilgiler)
        {
            bilgiTablosu.Controls.Clear();

            // ETKEN MADDE

            RoundedPanel etkenKart = BilgiKartiOlustur(
                "Etken Madde",
                BilgiGetir(
                    bilgiler,
                    "Etken Madde"));

            bilgiTablosu.Controls.Add(etkenKart, 0, 0);

            // KULLANIM AMACI

            RoundedPanel kullanimKart = BilgiKartiOlustur(
                "Kullanım Amacı",
                BilgiGetir(
                    bilgiler,
                    "Kullanım Amacı"));

            bilgiTablosu.Controls.Add(kullanimKart, 1, 0);

            // RİSKLİ DURUMLAR

            RoundedPanel riskKart = BilgiKartiOlustur(
                "Riskli Durumlar",
                RiskBilgileriniBirleştir(bilgiler));

            bilgiTablosu.Controls.Add(riskKart, 0, 1);
            bilgiTablosu.SetColumnSpan(riskKart, 2);

            // YAPAY ZEKÂ ÖZETİ

            string aiOzeti = BilgiGetir(
                bilgiler,
                "Yapay Zekâ Özeti");

            if (string.IsNullOrWhiteSpace(aiOzeti))
            {
                aiOzeti = BilgiGetir(
                    bilgiler,
                    "Türkçe Açıklama");
            }

            RoundedPanel aiKart = BilgiKartiOlustur(
                "Yapay Zekâ Özeti",
                aiOzeti);

            bilgiTablosu.Controls.Add(aiKart, 0, 2);
            bilgiTablosu.SetColumnSpan(aiKart, 2);
        }

        // İLAÇ SORGULAMA

        private async void BtnSorgula_Click(
            object sender,
            EventArgs e)
        {
            string ilacAdi = txtIlacAdi.Text.Trim();

            if (string.IsNullOrWhiteSpace(ilacAdi))
            {
                MessageBox.Show(
                    "Lütfen bir ilaç adı girin.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            btnSorgula.Enabled = false;
            btnSorgula.Text = "ARANIYOR...";

            lblDurum.Text = "İlaç bilgileri aranıyor...";

            try
            {
                Dictionary<string, string> bilgiler =
                    await manager.IlacSorgulaAsync(ilacAdi);

                if (bilgiler == null)
                {
                    bilgiler = new Dictionary<string, string>();
                }

                SonuclariGoster(bilgiler);

                // GERÇEK DURUM MESAJI

                string durum = BilgiGetir(
                    bilgiler,
                    "Durum");

                if (string.IsNullOrWhiteSpace(durum))
                {
                    lblDurum.Text = "Sorgulama tamamlandı.";
                }
                else
                {
                    lblDurum.Text = durum;
                }

                // HATA AYRINTILARI

                StringBuilder hatalar = new StringBuilder();

                foreach (KeyValuePair<string, string> bilgi in bilgiler)
                {
                    if (bilgi.Key.Contains("Hatası") &&
                        !string.IsNullOrWhiteSpace(bilgi.Value))
                    {
                        hatalar.AppendLine(bilgi.Key + ":");
                        hatalar.AppendLine(bilgi.Value);
                        hatalar.AppendLine();
                    }
                }

                if (hatalar.Length > 0)
                {
                    MessageBox.Show(
                        hatalar.ToString(),
                        "Sorgulama Hata Ayrıntıları",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Sorgulama hatası:\n" + ex.ToString(),
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                lblDurum.Text = "Sorgulama başarısız.";
            }
            finally
            {
                btnSorgula.Enabled = true;
                btnSorgula.Text = "SORGULA";
            }
        }
    }
}