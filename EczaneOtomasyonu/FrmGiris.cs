
using System;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using EczaneOtomasyonu.Database;

namespace EczaneOtomasyonu
{
    public partial class FrmGiris : Form
    {
        private readonly Color lacivert = Color.FromArgb(12, 27, 55);
        private readonly Color koyuMavi = Color.FromArgb(8, 24, 48);
        private readonly Color mor = Color.FromArgb(126, 87, 255);
        private readonly Color lila = Color.FromArgb(161, 139, 255);
        private readonly Color yazi = Color.FromArgb(35, 43, 65);
        private readonly Color gri = Color.FromArgb(120, 130, 150);

        private Panel anaPanel, solPanel, sagPanel, kartPanel;
        private PictureBox eczaneResmi;

        private LabelControl logoBaslik, logoAltBaslik;
        private LabelControl tanitimBaslik, tanitimAciklama;
        private LabelControl ikon, hosgeldin, aciklama;
        private LabelControl adSoyadBaslik, kullaniciBaslik;
        private LabelControl sifreBaslik, sifreTekrarBaslik;
        private LabelControl lblMesaj;

        private Panel ozellik1, ozellik2, ozellik3;

        private TextEdit txtAdSoyad, txtKullanici;
        private TextEdit txtSifre, txtSifreTekrar;

        private SimpleButton btnAna, btnSifreGoster;

        private CheckBox chkBeniHatirla;
        private LinkLabel linkHesap;

        private bool kayitModu = false;
        private bool sifreGorunur = false;

        public FrmGiris()
        {
            InitializeComponent();
            Controls.Clear();

            FormuHazirla();
            EkraniOlustur();

            Resize += (s, e) => EkraniBoyutlandir();
            EkraniBoyutlandir();
        }

        private void FormuHazirla()
        {
            Text = "Akıllı Eczane | Güvenli Giriş";
            StartPosition = FormStartPosition.CenterScreen;

            ClientSize = new Size(1450, 850);
            MinimumSize = new Size(1100, 700);

            BackColor = koyuMavi;
            Font = new Font("Segoe UI", 10);

            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
        }

        private LabelControl LabelOlustur(
            string metin, int boyut,
            FontStyle stil, Color renk)
        {
            LabelControl lbl = new LabelControl();

            lbl.Text = metin;
            lbl.Appearance.Font =
                new Font("Segoe UI", boyut, stil);

            lbl.Appearance.ForeColor = renk;
            lbl.Appearance.Options.UseFont = true;
            lbl.Appearance.Options.UseForeColor = true;

            lbl.AutoSizeMode = LabelAutoSizeMode.None;

            return lbl;
        }

        private TextEdit TextOlustur(
            string ipucu, bool sifre = false)
        {
            TextEdit txt = new TextEdit();

            txt.Properties.NullValuePrompt = ipucu;
            txt.Properties.NullValuePromptShowForEmptyValue = true;

            txt.Properties.Appearance.Font =
                new Font("Segoe UI", 11);

            txt.Properties.Appearance.BackColor =
                Color.FromArgb(248, 249, 252);

            txt.Properties.Appearance.ForeColor = yazi;

            txt.Properties.Appearance.Options.UseBackColor = true;
            txt.Properties.Appearance.Options.UseForeColor = true;
            txt.Properties.Appearance.Options.UseFont = true;

            txt.Properties.BorderStyle =
                DevExpress.XtraEditors.Controls.BorderStyles.Simple;

            txt.Properties.AutoHeight = false;
            txt.Properties.UseSystemPasswordChar = sifre;

            return txt;
        }

        private SimpleButton ButonOlustur(string metin)
        {
            SimpleButton btn = new SimpleButton();

            btn.Text = metin;
            btn.Appearance.BackColor = mor;
            btn.Appearance.ForeColor = Color.White;

            btn.Appearance.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;

            btn.ButtonStyle =
                DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

            btn.Cursor = Cursors.Hand;

            return btn;
        }

        private void EkraniOlustur()
        {
            anaPanel = new Panel();
            anaPanel.BackColor = koyuMavi;
            Controls.Add(anaPanel);

            solPanel = new Panel();
            solPanel.BackColor = lacivert;

            sagPanel = new Panel();
            sagPanel.BackColor = koyuMavi;

            anaPanel.Controls.Add(solPanel);
            anaPanel.Controls.Add(sagPanel);

            SolTarafiOlustur();
            SagTarafiOlustur();
        }

        private void SolTarafiOlustur()
        {
            eczaneResmi = new PictureBox();
            eczaneResmi.BackColor = lacivert;
            eczaneResmi.SizeMode = PictureBoxSizeMode.Zoom;

            string resimYolu = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Images",
                "eczane_illustrasyon.png");

            if (File.Exists(resimYolu))
            {
                using (Image img = Image.FromFile(resimYolu))
                {
                    eczaneResmi.Image = new Bitmap(img);
                }
            }

            solPanel.Controls.Add(eczaneResmi);

            logoBaslik = LabelOlustur(
                "AKILLI ECZANE", 29,
                FontStyle.Bold, Color.White);

            logoBaslik.Appearance.TextOptions.HAlignment =
                DevExpress.Utils.HorzAlignment.Center;

            solPanel.Controls.Add(logoBaslik);

            logoAltBaslik = LabelOlustur(
                "ECZANE YÖNETİM SİSTEMİ", 11,
                FontStyle.Regular,
                Color.FromArgb(205, 211, 230));

            logoAltBaslik.Appearance.TextOptions.HAlignment =
                DevExpress.Utils.HorzAlignment.Center;

            solPanel.Controls.Add(logoAltBaslik);

            tanitimBaslik = LabelOlustur(
                "Eczaneniz için akıllı çözümler.",
                17, FontStyle.Bold, Color.White);

            tanitimBaslik.Appearance.TextOptions.HAlignment =
                DevExpress.Utils.HorzAlignment.Center;

            solPanel.Controls.Add(tanitimBaslik);

            tanitimAciklama = LabelOlustur(
                "İlaç yönetimi, stok takibi ve ilaç etkileşimlerini\n" +
                "tek bir platform üzerinden kolayca yönetin.",
                10, FontStyle.Regular,
                Color.FromArgb(190, 200, 220));

            tanitimAciklama.Appearance.TextOptions.HAlignment =
                DevExpress.Utils.HorzAlignment.Center;

            solPanel.Controls.Add(tanitimAciklama);

            ozellik1 = OzellikKutusuOlustur(
                "▣", "İlaç Yönetimi",
                "İlaç bilgilerini yönetin.");

            ozellik2 = OzellikKutusuOlustur(
                "▤", "Stok Takibi",
                "Stoklarınızı kontrol edin.");

            ozellik3 = OzellikKutusuOlustur(
                "✚", "İlaç Etkileşimi",
                "Güvenli kullanım bilgileri.");

            solPanel.Controls.Add(ozellik1);
            solPanel.Controls.Add(ozellik2);
            solPanel.Controls.Add(ozellik3);
        }

        private Panel OzellikKutusuOlustur(
            string simge, string baslik, string detay)
        {
            Panel kart = new Panel();
            kart.BackColor = Color.FromArgb(29, 45, 76);

            LabelControl lblIkon = LabelOlustur(
                simge, 19, FontStyle.Bold, lila);

            lblIkon.SetBounds(12, 12, 35, 30);

            LabelControl lblBaslik = LabelOlustur(
                baslik, 9, FontStyle.Bold, Color.White);

            lblBaslik.SetBounds(48, 9, 140, 24);

            LabelControl lblDetay = LabelOlustur(
                detay, 8, FontStyle.Regular,
                Color.FromArgb(190, 200, 220));

            lblDetay.SetBounds(48, 32, 160, 24);

            kart.Controls.Add(lblIkon);
            kart.Controls.Add(lblBaslik);
            kart.Controls.Add(lblDetay);

            return kart;
        }

        private void SagTarafiOlustur()
        {
            kartPanel = new Panel();
            kartPanel.BackColor = Color.White;

            sagPanel.Controls.Add(kartPanel);

            ikon = LabelOlustur(
                "✚", 37, FontStyle.Bold, Color.White);

            ikon.Appearance.BackColor = mor;
            ikon.Appearance.Options.UseBackColor = true;

            ikon.Appearance.TextOptions.HAlignment =
                DevExpress.Utils.HorzAlignment.Center;

            ikon.Appearance.TextOptions.VAlignment =
                DevExpress.Utils.VertAlignment.Center;

            kartPanel.Controls.Add(ikon);

            hosgeldin = LabelOlustur(
                "Hoş Geldiniz", 25,
                FontStyle.Bold, yazi);

            hosgeldin.Appearance.TextOptions.HAlignment =
                DevExpress.Utils.HorzAlignment.Center;

            kartPanel.Controls.Add(hosgeldin);

            aciklama = LabelOlustur(
                "Hesabınıza giriş yaparak devam edin.",
                9, FontStyle.Regular, gri);

            aciklama.Appearance.TextOptions.HAlignment =
                DevExpress.Utils.HorzAlignment.Center;

            kartPanel.Controls.Add(aciklama);

            adSoyadBaslik = LabelOlustur(
                "Ad Soyad", 10, FontStyle.Bold, yazi);

            txtAdSoyad = TextOlustur(
                "Adınızı ve soyadınızı girin");

            kartPanel.Controls.Add(adSoyadBaslik);
            kartPanel.Controls.Add(txtAdSoyad);

            kullaniciBaslik = LabelOlustur(
                "Kullanıcı Adı", 10, FontStyle.Bold, yazi);

            txtKullanici = TextOlustur(
                "Kullanıcı adınızı girin");

            kartPanel.Controls.Add(kullaniciBaslik);
            kartPanel.Controls.Add(txtKullanici);

            sifreBaslik = LabelOlustur(
                "Şifre", 10, FontStyle.Bold, yazi);

            txtSifre = TextOlustur(
                "Şifrenizi girin", true);

            kartPanel.Controls.Add(sifreBaslik);
            kartPanel.Controls.Add(txtSifre);

            sifreTekrarBaslik = LabelOlustur(
                "Şifre Tekrarı", 10, FontStyle.Bold, yazi);

            txtSifreTekrar = TextOlustur(
                "Şifrenizi tekrar girin", true);

            kartPanel.Controls.Add(sifreTekrarBaslik);
            kartPanel.Controls.Add(txtSifreTekrar);

            btnSifreGoster = new SimpleButton();
            btnSifreGoster.Text = "Şifreyi göster";

            btnSifreGoster.Appearance.ForeColor = mor;
            btnSifreGoster.Appearance.Font =
                new Font("Segoe UI", 9);

            btnSifreGoster.Appearance.Options.UseForeColor = true;
            btnSifreGoster.Appearance.Options.UseFont = true;

            btnSifreGoster.ButtonStyle =
                DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

            btnSifreGoster.Cursor = Cursors.Hand;

            btnSifreGoster.Click += BtnSifreGoster_Click;

            kartPanel.Controls.Add(btnSifreGoster);

            chkBeniHatirla = new CheckBox();
            chkBeniHatirla.Text = "Beni hatırla";
            chkBeniHatirla.Font = new Font("Segoe UI", 9);
            chkBeniHatirla.ForeColor = gri;
            chkBeniHatirla.BackColor = Color.White;

            kartPanel.Controls.Add(chkBeniHatirla);

            btnAna = ButonOlustur("GİRİŞ YAP");

            // BUTON TIKLAMA OLAYI
            btnAna.Click += AnaButon_Click;

            kartPanel.Controls.Add(btnAna);

            linkHesap = new LinkLabel();

            linkHesap.Text =
                "Hesabınız yok mu? Yeni hesap oluştur";

            linkHesap.Font = new Font("Segoe UI", 9);
            linkHesap.LinkColor = mor;
            linkHesap.ActiveLinkColor = lila;
            linkHesap.TextAlign = ContentAlignment.MiddleCenter;
            linkHesap.BackColor = Color.White;

            linkHesap.LinkClicked += (s, e) =>
            {
                GirisKayitDegistir();
            };

            kartPanel.Controls.Add(linkHesap);

            lblMesaj = LabelOlustur(
                "", 9, FontStyle.Regular, Color.Firebrick);

            lblMesaj.Appearance.TextOptions.HAlignment =
                DevExpress.Utils.HorzAlignment.Center;

            kartPanel.Controls.Add(lblMesaj);

            AcceptButton = btnAna;
        }

        private void BtnSifreGoster_Click(object sender, EventArgs e)
        {
            sifreGorunur = !sifreGorunur;

            txtSifre.Properties.UseSystemPasswordChar =
                !sifreGorunur;

            txtSifreTekrar.Properties.UseSystemPasswordChar =
                !sifreGorunur;

            btnSifreGoster.Text = sifreGorunur
                ? "Şifreyi gizle"
                : "Şifreyi göster";
        }

        private void EkraniBoyutlandir()
        {
            if (anaPanel == null || kartPanel == null)
                return;

            int w = ClientSize.Width;
            int h = ClientSize.Height;

            anaPanel.SetBounds(22, 22, w - 44, h - 44);

            int solW = (int)(anaPanel.Width * 0.53);

            solPanel.SetBounds(
                0, 0, solW, anaPanel.Height);

            sagPanel.SetBounds(
                solW, 0,
                anaPanel.Width - solW,
                anaPanel.Height);

            int solH = solPanel.Height;

            int resimW = Math.Min(510, solPanel.Width - 90);
            int resimH = Math.Min(320, solH / 2);

            eczaneResmi.SetBounds(
                (solPanel.Width - resimW) / 2,
                Math.Max(35, solH / 2 - 300),
                resimW, resimH);

            int y = eczaneResmi.Bottom + 12;

            logoBaslik.SetBounds(
                20, y, solPanel.Width - 40, 45);

            logoAltBaslik.SetBounds(
                20, y + 45, solPanel.Width - 40, 28);

            tanitimBaslik.SetBounds(
                20, y + 95, solPanel.Width - 40, 35);

            tanitimAciklama.SetBounds(
                20, y + 135, solPanel.Width - 40, 45);

            int kartW = Math.Min(
                210, (solPanel.Width - 80) / 3);

            int toplamW = kartW * 3 + 20;
            int kartX = (solPanel.Width - toplamW) / 2;
            int kartY = y + 200;

            ozellik1.SetBounds(kartX, kartY, kartW, 65);

            ozellik2.SetBounds(
                kartX + kartW + 10, kartY, kartW, 65);

            ozellik3.SetBounds(
                kartX + (kartW + 10) * 2,
                kartY, kartW, 65);

            int kartGenislik = Math.Min(
                450, sagPanel.Width - 60);

            // Kayıt kartı daha uzun olacak.
            int kartYukseklik = kayitModu ? 690 : 560;

            kartYukseklik = Math.Min(
                kartYukseklik, sagPanel.Height - 35);

            kartPanel.SetBounds(
                (sagPanel.Width - kartGenislik) / 2,
                (sagPanel.Height - kartYukseklik) / 2,
                kartGenislik, kartYukseklik);

            int x = 38;
            int alanW = kartGenislik - 76;

            ikon.SetBounds(
                (kartGenislik - 65) / 2, 28, 65, 65);

            hosgeldin.SetBounds(x, 108, alanW, 42);
            aciklama.SetBounds(x, 150, alanW, 28);

            int alanY = 205;

            adSoyadBaslik.Visible = kayitModu;
            txtAdSoyad.Visible = kayitModu;

            if (kayitModu)
            {
                adSoyadBaslik.SetBounds(
                    x, alanY, alanW, 25);

                txtAdSoyad.SetBounds(
                    x, alanY + 28, alanW, 42);

                alanY += 83;
            }

            kullaniciBaslik.SetBounds(
                x, alanY, alanW, 25);

            txtKullanici.SetBounds(
                x, alanY + 28, alanW, 42);

            alanY += 83;

            sifreBaslik.SetBounds(
                x, alanY, alanW, 25);

            txtSifre.SetBounds(
                x, alanY + 28, alanW, 42);

            alanY += 78;

            sifreTekrarBaslik.Visible = kayitModu;
            txtSifreTekrar.Visible = kayitModu;

            if (kayitModu)
            {
                sifreTekrarBaslik.SetBounds(
                    x, alanY, alanW, 25);

                txtSifreTekrar.SetBounds(
                    x, alanY + 28, alanW, 42);

                alanY += 75;
            }

            btnSifreGoster.SetBounds(
                x, alanY, 120, 25);

            chkBeniHatirla.Visible = !kayitModu;

            chkBeniHatirla.SetBounds(
                x, alanY + 28, alanW, 28);

            alanY += kayitModu ? 38 : 63;

            btnAna.SetBounds(
                x, alanY, alanW, 50);

            linkHesap.SetBounds(
                x, alanY + 62, alanW, 32);

            // Hata mesajı kartın içinde görünür.
            lblMesaj.SetBounds(
                x, alanY + 98, alanW, 38);
        }

        private void GirisKayitDegistir()
        {
            kayitModu = !kayitModu;

            lblMesaj.Text = "";

            txtAdSoyad.Text = "";
            txtKullanici.Text = "";
            txtSifre.Text = "";
            txtSifreTekrar.Text = "";

            sifreGorunur = false;

            txtSifre.Properties.UseSystemPasswordChar = true;
            txtSifreTekrar.Properties.UseSystemPasswordChar = true;

            btnSifreGoster.Text = "Şifreyi göster";

            if (kayitModu)
            {
                hosgeldin.Text = "Hesap Oluştur";

                aciklama.Text =
                    "Akıllı Eczane ailesine katılın.";

                btnAna.Text = "HESAP OLUŞTUR";

                linkHesap.Text =
                    "Zaten hesabınız var mı? Giriş yapın";
            }
            else
            {
                hosgeldin.Text = "Hoş Geldiniz";

                aciklama.Text =
                    "Hesabınıza giriş yaparak devam edin.";

                btnAna.Text = "GİRİŞ YAP";

                linkHesap.Text =
                    "Hesabınız yok mu? Yeni hesap oluştur";
            }

            EkraniBoyutlandir();

            AcceptButton = btnAna;

            if (kayitModu)
                txtAdSoyad.Focus();
            else
                txtKullanici.Focus();
        }

        private void AnaButon_Click(object sender, EventArgs e)
        {
            lblMesaj.Text = "";

            if (kayitModu)
                HesapOlustur();
            else
                GirisYap();
        }

        private void MesajGoster(string mesaj, bool basarili)
        {
            lblMesaj.Text = mesaj;

            lblMesaj.Appearance.ForeColor = basarili
                ? Color.ForestGreen
                : Color.Firebrick;

            lblMesaj.Refresh();

            // Mesajın görünürlüğünü garanti altına al.
            if (!string.IsNullOrWhiteSpace(mesaj))
            {
                MessageBox.Show(
                    mesaj,
                    basarili ? "Bilgi" : "Kontrol",
                    MessageBoxButtons.OK,
                    basarili
                        ? MessageBoxIcon.Information
                        : MessageBoxIcon.Warning);
            }
        }

        private void GirisYap()
        {
            string kullanici = txtKullanici.Text.Trim();
            string sifre = txtSifre.Text;

            if (string.IsNullOrWhiteSpace(kullanici) ||
                string.IsNullOrWhiteSpace(sifre))
            {
                MesajGoster(
                    "Lütfen kullanıcı adı ve şifrenizi girin.",
                    false);
                return;
            }

            try
            {
                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string sql = @"
                        SELECT FullName, PasswordHash
                        FROM Users
                        WHERE Username = @username;
                    ";

                    using (SQLiteCommand command =
                        new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@username", kullanici);

                        using (SQLiteDataReader reader =
                            command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string kayitliHash =
                                    reader["PasswordHash"].ToString();

                                string girilenHash =
                                    DatabaseHelper.HashPassword(sifre);

                                if (kayitliHash == girilenHash)
                                {
                                    lblMesaj.Text = "";

                                    this.Hide();

                                    FrmAnaSayfa anaSayfa =
                                        new FrmAnaSayfa();

                                    anaSayfa.FormClosed +=
                                        (s, args) => this.Close();

                                    anaSayfa.Show();
                                    return;
                                }
                            }
                        }
                    }
                }

                MesajGoster(
                    "Kullanıcı adı veya şifre hatalı.",
                    false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Giriş sırasında hata oluştu:\n\n" +
                    ex.Message,
                    "Giriş Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void HesapOlustur()
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string kullanici = txtKullanici.Text.Trim();
            string sifre = txtSifre.Text;
            string sifreTekrar = txtSifreTekrar.Text;

            if (string.IsNullOrWhiteSpace(adSoyad) ||
                string.IsNullOrWhiteSpace(kullanici) ||
                string.IsNullOrWhiteSpace(sifre) ||
                string.IsNullOrWhiteSpace(sifreTekrar))
            {
                MesajGoster(
                    "Lütfen bütün alanları doldurun.",
                    false);
                return;
            }

            if (sifre.Length < 6)
            {
                MesajGoster(
                    "Şifreniz en az 6 karakter olmalıdır.",
                    false);
                return;
            }

            if (sifre != sifreTekrar)
            {
                MesajGoster(
                    "Girdiğiniz şifreler uyuşmuyor.",
                    false);
                return;
            }

            if (kullanici.Length < 3)
            {
                MesajGoster(
                    "Kullanıcı adı en az 3 karakter olmalıdır.",
                    false);
                return;
            }

            try
            {
                using (SQLiteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    // Aynı kullanıcı adı daha önce alınmış mı?
                    string kontrolSql = @"
                        SELECT COUNT(1)
                        FROM Users
                        WHERE Username = @username;
                    ";

                    using (SQLiteCommand kontrol =
                        new SQLiteCommand(kontrolSql, connection))
                    {
                        kontrol.Parameters.AddWithValue(
                            "@username", kullanici);

                        long sayi = Convert.ToInt64(
                            kontrol.ExecuteScalar());

                        if (sayi > 0)
                        {
                            MesajGoster(
                                "Bu kullanıcı adı zaten kullanılıyor. " +
                                "Başka bir kullanıcı adı deneyin.",
                                false);
                            return;
                        }
                    }

                    // Şifreyi mevcut güvenlik metoduyla hashle.
                    string hash =
                        DatabaseHelper.HashPassword(sifre);

                    // Kullanıcıyı veritabanına ekle.
                    string ekleSql = @"
                        INSERT INTO Users
                        (FullName, Username, PasswordHash, Role)
                        VALUES
                        (@fullname, @username, @password, @role);
                    ";

                    using (SQLiteCommand ekle =
                        new SQLiteCommand(ekleSql, connection))
                    {
                        ekle.Parameters.AddWithValue(
                            "@fullname", adSoyad);

                        ekle.Parameters.AddWithValue(
                            "@username", kullanici);

                        ekle.Parameters.AddWithValue(
                            "@password", hash);

                        ekle.Parameters.AddWithValue(
                            "@role", "Personel");

                        int sonuc = ekle.ExecuteNonQuery();

                        if (sonuc != 1)
                        {
                            MesajGoster(
                                "Hesap oluşturulamadı. Tekrar deneyin.",
                                false);
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Hesabınız başarıyla oluşturuldu!\n\n" +
                    "Şimdi kullanıcı adınız ve şifrenizle giriş yapabilirsiniz.",
                    "Kayıt Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Kayıt ekranından giriş ekranına dön.
                kayitModu = true;
                GirisKayitDegistir();

                txtKullanici.Text = kullanici;
                txtSifre.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Hesap oluşturulurken hata oluştu:\n\n" +
                    ex.Message,
                    "Kayıt Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
