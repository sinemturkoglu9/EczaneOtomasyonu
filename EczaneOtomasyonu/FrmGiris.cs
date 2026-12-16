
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
        private TextEdit txtKullaniciAdi;
        private TextEdit txtSifre;
        private SimpleButton btnGirisYeni;

        private Panel solPanel;
        private Panel sagPanel;
        private RoundPanel ikonPanel;
        private Panel cizgiSol;
        private Panel cizgiSag;

        private PictureBox picEczane;

        private Label lblLogo;
        private Label lblAlt;
        private Label lblHosgeldin;
        private Label lblAciklama;
        private Label lblKullanici;
        private Label lblSifre;
        private Label lblIkon;
        private Label lblKullaniciIkon;
        private Label lblSifreIkon;
        private Label lblMesaj;

        private Color lacivert = Color.FromArgb(23, 29, 53);
        private Color koyuPanel = Color.FromArgb(40, 50, 71);
        private Color mor = Color.FromArgb(126, 87, 255);

        public FrmGiris()
        {
            InitializeComponent();
            Controls.Clear();

            GirisEkraniniOlustur();

            Resize += (s, e) => TasarimiYenile();
            TasarimiYenile();
        }

        private Label EtiketOlustur(
            string metin, int boyut, FontStyle stil, Color renk)
        {
            return new Label
            {
                Text = metin,
                Font = new Font("Segoe UI", boyut, stil),
                ForeColor = renk,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private void GirisEkraniniOlustur()
        {
            Text = "Akıllı Eczane Otomasyonu";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1450, 850);
            MinimumSize = new Size(1100, 700);
            BackColor = lacivert;
            Font = new Font("Segoe UI", 10);

            solPanel = new Panel { BackColor = lacivert };
            sagPanel = new Panel { BackColor = koyuPanel };

            Controls.Add(solPanel);
            Controls.Add(sagPanel);

            // SOL TARAF - ECZANE GÖRSELİ
            picEczane = new PictureBox
            {
                BackColor = lacivert,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            string resimYolu = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Images",
                "eczane_illustrasyon.png"
            );

            if (File.Exists(resimYolu))
            {
                using (Image img = Image.FromFile(resimYolu))
                {
                    picEczane.Image = new Bitmap(img);
                }
            }

            solPanel.Controls.Add(picEczane);

            // SOL LOGO
            lblLogo = EtiketOlustur(
                "AKILLI ECZANE", 30, FontStyle.Bold, Color.White);

            solPanel.Controls.Add(lblLogo);

            lblAlt = EtiketOlustur(
                "ECZANE YÖNETİM SİSTEMİ",
                12, FontStyle.Regular, Color.White);

            solPanel.Controls.Add(lblAlt);

            cizgiSol = new Panel { BackColor = mor };
            cizgiSag = new Panel { BackColor = mor };

            solPanel.Controls.Add(cizgiSol);
            solPanel.Controls.Add(cizgiSag);

            // SAĞ TARAF - AMBLEM
            ikonPanel = new RoundPanel
            {
                BackColor = mor,
                CornerRadius = 22
            };

            sagPanel.Controls.Add(ikonPanel);

            lblIkon = EtiketOlustur(
                "✚", 48, FontStyle.Bold, Color.White);

            ikonPanel.Controls.Add(lblIkon);

            // HOŞ GELDİNİZ
            lblHosgeldin = EtiketOlustur(
                "Hoş Geldiniz", 30, FontStyle.Bold, Color.White);

            sagPanel.Controls.Add(lblHosgeldin);

            lblAciklama = EtiketOlustur(
                "Eczane otomasyon sistemine giriş yapın.",
                12, FontStyle.Regular, Color.LightGray);

            sagPanel.Controls.Add(lblAciklama);

            // KULLANICI ADI
            lblKullaniciIkon = EtiketOlustur(
                "👤", 18, FontStyle.Bold, Color.White);

            sagPanel.Controls.Add(lblKullaniciIkon);

            lblKullanici = new Label
            {
                Text = "Kullanıcı Adı",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft
            };

            sagPanel.Controls.Add(lblKullanici);

            txtKullaniciAdi = new TextEdit();
            txtKullaniciAdi.Properties.NullValuePrompt =
                "Kullanıcı adınızı girin";
            txtKullaniciAdi.Properties.NullValuePromptShowForEmptyValue = true;
            txtKullaniciAdi.Properties.Appearance.Font =
                new Font("Segoe UI", 12);
            txtKullaniciAdi.Properties.Appearance.BackColor = koyuPanel;
            txtKullaniciAdi.Properties.Appearance.ForeColor = Color.White;
            txtKullaniciAdi.Properties.Appearance.Options.UseBackColor = true;
            txtKullaniciAdi.Properties.Appearance.Options.UseForeColor = true;
            txtKullaniciAdi.Properties.BorderStyle =
                DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            txtKullaniciAdi.Properties.AutoHeight = false;

            sagPanel.Controls.Add(txtKullaniciAdi);

            // ŞİFRE
            lblSifreIkon = EtiketOlustur(
                "🔒", 15, FontStyle.Bold, Color.White);

            sagPanel.Controls.Add(lblSifreIkon);

            lblSifre = new Label
            {
                Text = "Şifre",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft
            };

            sagPanel.Controls.Add(lblSifre);

            txtSifre = new TextEdit();
            txtSifre.Properties.UseSystemPasswordChar = true;
            txtSifre.Properties.NullValuePrompt = "Şifrenizi girin";
            txtSifre.Properties.NullValuePromptShowForEmptyValue = true;
            txtSifre.Properties.Appearance.Font =
                new Font("Segoe UI", 12);
            txtSifre.Properties.Appearance.BackColor = koyuPanel;
            txtSifre.Properties.Appearance.ForeColor = Color.White;
            txtSifre.Properties.Appearance.Options.UseBackColor = true;
            txtSifre.Properties.Appearance.Options.UseForeColor = true;
            txtSifre.Properties.BorderStyle =
                DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            txtSifre.Properties.AutoHeight = false;

            sagPanel.Controls.Add(txtSifre);

            // GİRİŞ BUTONU
            btnGirisYeni = new SimpleButton();
            btnGirisYeni.Text = "➜)   GİRİŞ YAP";
            btnGirisYeni.Appearance.BackColor = mor;
            btnGirisYeni.Appearance.ForeColor = Color.White;
            btnGirisYeni.Appearance.Font =
                new Font("Segoe UI", 13, FontStyle.Bold);

            btnGirisYeni.Appearance.Options.UseBackColor = true;
            btnGirisYeni.Appearance.Options.UseForeColor = true;
            btnGirisYeni.Appearance.Options.UseFont = true;

            btnGirisYeni.Click += btnGiris_Click;

            sagPanel.Controls.Add(btnGirisYeni);

            lblMesaj = new Label
            {
                ForeColor = Color.LightCoral,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleCenter
            };

            sagPanel.Controls.Add(lblMesaj);

            AcceptButton = btnGirisYeni;
        }

        private void TasarimiYenile()
        {
            int genislik = ClientSize.Width;
            int yukseklik = ClientSize.Height;

            int solGenislik = genislik / 2;
            int sagGenislik = genislik - solGenislik;

            solPanel.SetBounds(0, 0, solGenislik, yukseklik);
            sagPanel.SetBounds(solGenislik, 0, sagGenislik, yukseklik);

            // SOL TARAF
            int ortaSol = solGenislik / 2;

            picEczane.SetBounds(
                35, yukseklik / 2 - 320,
                solGenislik - 70, 480);

            lblLogo.SetBounds(
                0, yukseklik / 2 + 165,
                solGenislik, 65);

            lblAlt.SetBounds(
                ortaSol - 190, yukseklik / 2 + 235,
                380, 35);

            cizgiSol.SetBounds(
                ortaSol - 290, yukseklik / 2 + 251,
                55, 3);

            cizgiSag.SetBounds(
                ortaSol + 235, yukseklik / 2 + 251,
                55, 3);

            // SAĞ TARAF
            int ortaSag = sagGenislik / 2;

            // Giriş alanları artık daha geniş
            int alanGenislik = Math.Min(560, sagGenislik - 80);
            int baslangic = ortaSag - alanGenislik / 2;

            ikonPanel.SetBounds(ortaSag - 55, 65, 110, 110);
            lblIkon.SetBounds(0, 0, 110, 110);

            lblHosgeldin.SetBounds(
                baslangic, 195, alanGenislik, 65);

            lblAciklama.SetBounds(
                baslangic, 265, alanGenislik, 35);

            lblKullaniciIkon.SetBounds(
                baslangic, 340, 30, 30);

            lblKullanici.SetBounds(
                baslangic + 35, 340, alanGenislik - 35, 30);

            txtKullaniciAdi.SetBounds(
                baslangic, 380, alanGenislik, 55);

            lblSifreIkon.SetBounds(
                baslangic, 465, 30, 30);

            lblSifre.SetBounds(
                baslangic + 35, 465, alanGenislik - 35, 30);

            txtSifre.SetBounds(
                baslangic, 505, alanGenislik, 55);

            // Buton daha küçük ve ortalanmış
            btnGirisYeni.SetBounds(
                baslangic, 590, alanGenislik, 50);

            lblMesaj.SetBounds(
                baslangic, 680, alanGenislik, 30);
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (string.IsNullOrWhiteSpace(kullaniciAdi) ||
                string.IsNullOrWhiteSpace(sifre))
            {
                lblMesaj.Text = "Lütfen tüm alanları doldurun.";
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
                            "@username", kullaniciAdi);

                        using (SQLiteDataReader reader =
                            command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string kayitliSifre =
                                    reader["PasswordHash"].ToString();

                                string girilenHash =
                                    DatabaseHelper.HashPassword(sifre);

                                if (kayitliSifre == girilenHash)
                                {
                                    string ad =
                                        reader["FullName"].ToString();

                                    MessageBox.Show(
                                        "Hoş geldiniz, " + ad + "!",
                                        "Giriş Başarılı",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information
                                    );
                                }
                                else
                                {
                                    lblMesaj.Text =
                                        "Kullanıcı adı veya şifre hatalı.";
                                }
                            }
                            else
                            {
                                lblMesaj.Text =
                                    "Kullanıcı adı veya şifre hatalı.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Giriş hatası: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }

    // Yuvarlatılmış amblem paneli
    public class RoundPanel : Panel
    {
        public int CornerRadius { get; set; } = 20;

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            using (GraphicsPath path = new GraphicsPath())
            {
                int r = CornerRadius;
                int w = Width;
                int h = Height;

                if (w <= 0 || h <= 0)
                    return;

                path.AddArc(0, 0, r, r, 180, 90);
                path.AddArc(w - r, 0, r, r, 270, 90);
                path.AddArc(w - r, h - r, r, r, 0, 90);
                path.AddArc(0, h - r, r, r, 90, 90);
                path.CloseFigure();

                Region = new Region(path);
            }
        }
    }
}

