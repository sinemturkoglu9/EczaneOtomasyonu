
using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using EczaneOtomasyonu.Database;

namespace EczaneOtomasyonu
{
    public partial class FrmTedarikciler : Form
    {
        private Color lacivert = Color.FromArgb(23, 29, 53);
        private Color mor = Color.FromArgb(126, 87, 255);
        private Color arkaPlan = Color.FromArgb(243, 245, 252);
        private Color yazi = Color.FromArgb(43, 52, 73);
        private Color gri = Color.FromArgb(135, 144, 160);
        private Color lila = Color.FromArgb(248, 247, 255);
        private Color yesil = Color.FromArgb(40, 170, 125);
        private Color kirmizi = Color.FromArgb(220, 75, 85);

        private RoundedPanel listePanel;
        private RoundedPanel detayPanel;
        private RoundedPanel ozetPanel1;
        private RoundedPanel ozetPanel2;
        private RoundedPanel ozetPanel3;

        private DataGridView dgvTedarikciler;

        private RoundedTextBox txtArama;
        private RoundedTextBox txtAd;
        private RoundedTextBox txtTelefon;
        private RoundedTextBox txtEposta;
        private RoundedTextBox txtAdres;

        private Label lblToplam;
        private Label lblAlimYapan;
        private Label lblIletisim;
        private Label lblSecili;
        private Label lblAramaIpucu;
        private Label lblBosListe;

        private RoundedSimpleButton btnEkle;
        private RoundedSimpleButton btnGuncelle;
        private RoundedSimpleButton btnSil;
        private RoundedSimpleButton btnTemizle;

        private int seciliId = -1;

        public FrmTedarikciler()
        {
            InitializeComponent();

            Text = "Tedarikçi Yönetimi";
            BackColor = arkaPlan;
            FormBorderStyle = FormBorderStyle.None;
            Dock = DockStyle.Fill;

            ArayuzuOlustur();
            TedarikcileriListele();
            OzetBilgileriGetir();
        }

        private Label Etiket(string metin, int boyut, Color renk, bool kalin = false)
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

        private RoundedPanel Kart()
        {
            return new RoundedPanel
            {
                BackColor = Color.White,
                CornerRadius = 18
            };
        }

        private void ArayuzuOlustur()
        {
            Controls.Clear();

            Panel anaPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = arkaPlan,
                AutoScroll = true,
                Padding = new Padding(25)
            };

            Controls.Add(anaPanel);

            // BAŞLIK
            Label baslik = Etiket(
                "Tedarikçi Yönetimi", 25, yazi, true);

            baslik.Location = new Point(25, 20);
            anaPanel.Controls.Add(baslik);

            Label altBaslik = Etiket(
                "Tedarikçilerinizi, iletişim bilgilerini ve satın alma ilişkilerinizi yönetin.",
                10, gri);

            altBaslik.Location = new Point(28, 62);
            anaPanel.Controls.Add(altBaslik);

            // ÖZET KARTLARI
            ozetPanel1 = Kart();
            ozetPanel2 = Kart();
            ozetPanel3 = Kart();

            anaPanel.Controls.Add(ozetPanel1);
            anaPanel.Controls.Add(ozetPanel2);
            anaPanel.Controls.Add(ozetPanel3);

            OzetKartiOlustur(
                ozetPanel1, "TOPLAM TEDARİKÇİ",
                "0", "Kayıtlı tedarikçi sayısı", mor,
                out lblToplam);

            OzetKartiOlustur(
                ozetPanel2, "AKTİF TEDARİKÇİ",
                "0", "Alım yapılan tedarikçi sayısı", yesil,
                out lblAlimYapan);

            OzetKartiOlustur(
                ozetPanel3, "İLETİŞİM KAYDI",
                "0", "Telefon veya e-posta bilgisi bulunan",
                Color.FromArgb(70, 145, 220),
                out lblIletisim);

            // TEDARİKÇİ LİSTESİ
            listePanel = Kart();
            anaPanel.Controls.Add(listePanel);

            Label listeBaslik = Etiket(
                "Tedarikçi Listesi", 16, yazi, true);

            listeBaslik.Location = new Point(24, 22);
            listePanel.Controls.Add(listeBaslik);

            Label listeAciklama = Etiket(
                "Kayıtlı tedarikçilerinizi buradan görüntüleyebilirsiniz.",
                9, gri);

            listeAciklama.Location = new Point(26, 52);
            listePanel.Controls.Add(listeAciklama);

            txtArama = new RoundedTextBox
            {
                Font = new Font("Segoe UI", 10),
                ForeColor = yazi,
                BackColor = lila,
                Location = new Point(24, 88),
                Size = new Size(400, 38),
                CornerRadius = 10,
                IcBosluk = 11
            };

            txtArama.TextChanged += (s, e) =>
            {
                lblAramaIpucu.Visible =
                    string.IsNullOrEmpty(txtArama.Text);

                TedarikcileriListele();
            };

            listePanel.Controls.Add(txtArama);

            // ARAMA AÇIKLAMA YAZISI
            lblAramaIpucu = Etiket(
                "Tedarikçi adı, telefon veya e-posta ara...",
                9, gri);

            lblAramaIpucu.Location = new Point(39, 99);
            lblAramaIpucu.Cursor = Cursors.IBeam;
            lblAramaIpucu.Click += (s, e) => txtArama.Focus();

            listePanel.Controls.Add(lblAramaIpucu);
            lblAramaIpucu.BringToFront();

            // TABLO
            dgvTedarikciler = new DataGridView
            {
                Location = new Point(24, 145),
                Size = new Size(600, 340),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(238, 239, 246),
                RowTemplate = { Height = 42 },
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            };

            dgvTedarikciler.ColumnHeadersDefaultCellStyle.BackColor = lacivert;
            dgvTedarikciler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTedarikciler.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            dgvTedarikciler.ColumnHeadersHeight = 42;

            dgvTedarikciler.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);
            dgvTedarikciler.DefaultCellStyle.ForeColor = yazi;
            dgvTedarikciler.DefaultCellStyle.BackColor = Color.White;
            dgvTedarikciler.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(239, 235, 255);
            dgvTedarikciler.DefaultCellStyle.SelectionForeColor = yazi;
            dgvTedarikciler.DefaultCellStyle.Padding =
                new Padding(7, 0, 5, 0);

            dgvTedarikciler.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(250, 250, 253);

            dgvTedarikciler.CellClick += DgvTedarikciler_CellClick;

            listePanel.Controls.Add(dgvTedarikciler);

            // BOŞ LİSTE MESAJI
            lblBosListe = Etiket(
                "Henüz tedarikçi kaydı bulunmuyor.",
                11, gri, true);

            lblBosListe.TextAlign = ContentAlignment.MiddleCenter;
            lblBosListe.Location = new Point(100, 285);
            lblBosListe.Size = new Size(350, 30);
            lblBosListe.Visible = true;

            listePanel.Controls.Add(lblBosListe);
            lblBosListe.BringToFront();

            // TEDARİKÇİ BİLGİLERİ
            detayPanel = Kart();
            anaPanel.Controls.Add(detayPanel);

            Label detayBaslik = Etiket(
                "Tedarikçi Bilgileri", 16, yazi, true);

            detayBaslik.Location = new Point(24, 22);
            detayPanel.Controls.Add(detayBaslik);

            lblSecili = Etiket(
                "Yeni tedarikçi eklemek için bilgileri doldurun.",
                9, gri);

            lblSecili.Location = new Point(26, 53);
            detayPanel.Controls.Add(lblSecili);

            AlanOlustur(detayPanel, "Tedarikçi Adı", 100, out txtAd);
            AlanOlustur(detayPanel, "Telefon", 170, out txtTelefon);
            AlanOlustur(detayPanel, "E-posta", 240, out txtEposta);
            AlanOlustur(detayPanel, "Adres", 310, out txtAdres);

            btnEkle = ButonOlustur(
                "TEDARİKÇİ EKLE", mor, Color.White);

            btnEkle.Click += BtnEkle_Click;
            detayPanel.Controls.Add(btnEkle);

            btnGuncelle = ButonOlustur(
                "GÜNCELLE", lacivert, Color.White);

            btnGuncelle.Click += BtnGuncelle_Click;
            detayPanel.Controls.Add(btnGuncelle);

            btnSil = ButonOlustur(
                "TEDARİKÇİYİ SİL", kirmizi, Color.White);

            btnSil.Click += BtnSil_Click;
            detayPanel.Controls.Add(btnSil);

            btnTemizle = ButonOlustur(
                "FORMU TEMİZLE", lila, mor);

            btnTemizle.Click += (s, e) => FormuTemizle();
            detayPanel.Controls.Add(btnTemizle);

            anaPanel.Resize += (s, e) =>
                YerlesimiAyarla(anaPanel);

            YerlesimiAyarla(anaPanel);
        }

        private void OzetKartiOlustur(
            RoundedPanel panel,
            string baslik,
            string deger,
            string aciklama,
            Color vurgu,
            out Label degerLabel)
        {
            Label baslikLabel = Etiket(baslik, 9, gri, true);
            baslikLabel.Location = new Point(22, 17);
            panel.Controls.Add(baslikLabel);

            degerLabel = Etiket(deger, 25, vurgu, true);
            degerLabel.Location = new Point(22, 40);
            panel.Controls.Add(degerLabel);

            Label aciklamaLabel = Etiket(aciklama, 8, gri);
            aciklamaLabel.Location = new Point(82, 53);
            panel.Controls.Add(aciklamaLabel);
        }

        private void AlanOlustur(
            Control parent,
            string baslik,
            int y,
            out RoundedTextBox kutu)
        {
            Label label = Etiket(baslik, 9, yazi, true);
            label.Location = new Point(24, y);
            parent.Controls.Add(label);

            kutu = new RoundedTextBox
            {
                Font = new Font("Segoe UI", 10),
                BackColor = lila,
                ForeColor = yazi,
                Location = new Point(22, y + 24),
                Size = new Size(300, 38),
                CornerRadius = 10,
                IcBosluk = 11
            };

            parent.Controls.Add(kutu);
        }

        private RoundedSimpleButton ButonOlustur(
            string metin,
            Color arkaRenk,
            Color yaziRenk)
        {
            return new RoundedSimpleButton
            {
                Text = metin,
                CornerRadius = 12,
                Appearance =
                {
                    BackColor = arkaRenk,
                    ForeColor = yaziRenk,
                    Font = new Font("Segoe UI", 8, FontStyle.Bold),
                    Options = { UseBackColor = true }
                },
                LookAndFeel =
                {
                    UseDefaultLookAndFeel = false,
                    Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
                },
                ButtonStyle =
                    DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                Cursor = Cursors.Hand
            };
        }

        private void YerlesimiAyarla(Panel anaPanel)
        {
            int genislik = anaPanel.ClientSize.Width - 50;

            if (genislik < 700)
                return;

            int bosluk = 18;
            int kartGenislik = (genislik - bosluk * 2) / 3;

            ozetPanel1.Location = new Point(25, 105);
            ozetPanel1.Size = new Size(kartGenislik, 95);

            ozetPanel2.Location =
                new Point(25 + kartGenislik + bosluk, 105);
            ozetPanel2.Size = new Size(kartGenislik, 95);

            ozetPanel3.Location =
                new Point(25 + (kartGenislik + bosluk) * 2, 105);
            ozetPanel3.Size = new Size(kartGenislik, 95);

            int listeGenislik = (genislik - 20) * 64 / 100;
            int detayGenislik = genislik - listeGenislik - 20;

            int kartY = 225;
            int kartYukseklik = 515;

            listePanel.Location = new Point(25, kartY);
            listePanel.Size = new Size(listeGenislik, kartYukseklik);

            detayPanel.Location =
                new Point(25 + listeGenislik + 20, kartY);
            detayPanel.Size = new Size(detayGenislik, kartYukseklik);

            txtArama.Width = listeGenislik - 48;
            dgvTedarikciler.Width = listeGenislik - 48;
            dgvTedarikciler.Height = kartYukseklik - 170;

            lblAramaIpucu.Location = new Point(39, 99);

            lblBosListe.Location = new Point(
                24 + (listeGenislik - 48 - 350) / 2,
                145 + (dgvTedarikciler.Height / 2) - 15);

            int alanGenislik = detayGenislik - 48;

            txtAd.Width = alanGenislik;
            txtTelefon.Width = alanGenislik;
            txtEposta.Width = alanGenislik;
            txtAdres.Width = alanGenislik;

            int butonBosluk = 10;
            int butonGenislik = (alanGenislik - butonBosluk) / 2;

            btnEkle.Location = new Point(22, 395);
            btnEkle.Size = new Size(butonGenislik, 38);

            btnGuncelle.Location =
                new Point(22 + butonGenislik + butonBosluk, 395);
            btnGuncelle.Size = new Size(butonGenislik, 38);

            btnSil.Location = new Point(22, 445);
            btnSil.Size = new Size(butonGenislik, 36);

            btnTemizle.Location =
                new Point(22 + butonGenislik + butonBosluk, 445);
            btnTemizle.Size = new Size(butonGenislik, 36);
        }

        // TEDARİKÇİLERİ LİSTELE
        private void TedarikcileriListele()
        {
            try
            {
                using (SQLiteConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();

                    string sql = @"
                        SELECT Id,
                               Name AS 'Tedarikçi Adı',
                               Phone AS 'Telefon',
                               Email AS 'E-posta',
                               Address AS 'Adres'
                        FROM Suppliers
                        WHERE Name LIKE @arama
                           OR Phone LIKE @arama
                           OR Email LIKE @arama
                        ORDER BY Name;";

                    using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@arama", "%" + txtArama.Text.Trim() + "%");

                        using (SQLiteDataAdapter adapter =
                            new SQLiteDataAdapter(cmd))
                        {
                            DataTable tablo = new DataTable();
                            adapter.Fill(tablo);

                            dgvTedarikciler.DataSource = tablo;

                            if (dgvTedarikciler.Columns["Id"] != null)
                                dgvTedarikciler.Columns["Id"].Visible = false;

                            lblBosListe.Visible = tablo.Rows.Count == 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Tedarikçiler yüklenirken hata oluştu:\n" + ex.Message);
            }
        }

        // ÖZET BİLGİLERİ
        private void OzetBilgileriGetir()
        {
            try
            {
                using (SQLiteConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();

                    using (SQLiteCommand cmd = new SQLiteCommand(
                        "SELECT COUNT(*) FROM Suppliers;", con))
                    {
                        lblToplam.Text =
                            Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                    }

                    using (SQLiteCommand cmd = new SQLiteCommand(
                        @"SELECT COUNT(DISTINCT SupplierId)
                          FROM Purchases
                          WHERE SupplierId IS NOT NULL;", con))
                    {
                        lblAlimYapan.Text =
                            Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                    }

                    using (SQLiteCommand cmd = new SQLiteCommand(
                        @"SELECT COUNT(*)
                          FROM Suppliers
                          WHERE (Phone IS NOT NULL AND Phone <> '')
                             OR (Email IS NOT NULL AND Email <> '');", con))
                    {
                        lblIletisim.Text =
                            Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Özet bilgiler yüklenirken hata oluştu:\n" + ex.Message);
            }
        }

        // TEDARİKÇİ SEÇ
        private void DgvTedarikciler_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir =
                dgvTedarikciler.Rows[e.RowIndex];

            seciliId = Convert.ToInt32(satir.Cells["Id"].Value);

            txtAd.Text =
                Convert.ToString(satir.Cells["Tedarikçi Adı"].Value);

            txtTelefon.Text =
                Convert.ToString(satir.Cells["Telefon"].Value);

            txtEposta.Text =
                Convert.ToString(satir.Cells["E-posta"].Value);

            txtAdres.Text =
                Convert.ToString(satir.Cells["Adres"].Value);

            lblSecili.Text = "Seçili tedarikçi: " + txtAd.Text;
        }

        // TEDARİKÇİ EKLE
        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show(
                    "Lütfen tedarikçi adını girin.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SQLiteConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();

                    string sql = @"
                        INSERT INTO Suppliers
                        (Name, Phone, Email, Address)
                        VALUES
                        (@name, @phone, @email, @address);";

                    using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@name", txtAd.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", txtTelefon.Text.Trim());
                        cmd.Parameters.AddWithValue("@email", txtEposta.Text.Trim());
                        cmd.Parameters.AddWithValue("@address", txtAdres.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Tedarikçi başarıyla eklendi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                FormuTemizle();
                TedarikcileriListele();
                OzetBilgileriGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Tedarikçi eklenemedi:\n" + ex.Message);
            }
        }

        // TEDARİKÇİ GÜNCELLE
        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == -1)
            {
                MessageBox.Show("Lütfen güncellenecek tedarikçiyi seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show("Tedarikçi adı boş bırakılamaz.");
                return;
            }

            try
            {
                using (SQLiteConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();

                    string sql = @"
                        UPDATE Suppliers
                        SET Name = @name,
                            Phone = @phone,
                            Email = @email,
                            Address = @address
                        WHERE Id = @id;";

                    using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@name", txtAd.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", txtTelefon.Text.Trim());
                        cmd.Parameters.AddWithValue("@email", txtEposta.Text.Trim());
                        cmd.Parameters.AddWithValue("@address", txtAdres.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", seciliId);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Tedarikçi bilgileri güncellendi.");

                FormuTemizle();
                TedarikcileriListele();
                OzetBilgileriGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Güncelleme işlemi başarısız:\n" + ex.Message);
            }
        }

        // TEDARİKÇİ SİL
        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == -1)
            {
                MessageBox.Show("Lütfen silinecek tedarikçiyi seçin.");
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili tedarikçiyi silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                using (SQLiteConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();

                    string sql = "DELETE FROM Suppliers WHERE Id = @id;";

                    using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", seciliId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Tedarikçi silindi.");

                FormuTemizle();
                TedarikcileriListele();
                OzetBilgileriGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Tedarikçi silinemedi. Bu tedarikçiye bağlı satın alma kayıtları olabilir.\n\n" +
                    ex.Message,
                    "Silme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // FORMU TEMİZLE
        private void FormuTemizle()
        {
            seciliId = -1;

            txtAd.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            txtAdres.Clear();

            lblSecili.Text =
                "Yeni tedarikçi eklemek için bilgileri doldurun.";

            dgvTedarikciler.ClearSelection();
        }
    }

    // YUVARLAK METİN KUTUSU
    public class RoundedTextBox : UserControl
    {
        private TextBox textBox;
        private int cornerRadius = 10;
        private int icBosluk = 10;

        public int CornerRadius
        {
            get { return cornerRadius; }
            set
            {
                cornerRadius = value;
                Yuvarlat();
            }
        }

        public int IcBosluk
        {
            get { return icBosluk; }
            set
            {
                icBosluk = value;
                TextBoxYerlesiminiAyarla();
            }
        }

        public override string Text
        {
            get { return textBox == null ? base.Text : textBox.Text; }
            set
            {
                if (textBox != null)
                    textBox.Text = value;
                else
                    base.Text = value;
            }
        }

        public override Color ForeColor
        {
            get { return textBox == null ? base.ForeColor : textBox.ForeColor; }
            set
            {
                base.ForeColor = value;
                if (textBox != null)
                    textBox.ForeColor = value;
            }
        }

        public override Font Font
        {
            get { return textBox == null ? base.Font : textBox.Font; }
            set
            {
                base.Font = value;
                if (textBox != null)
                    textBox.Font = value;
                TextBoxYerlesiminiAyarla();
            }
        }

        public RoundedTextBox()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            base.BackColor = Color.White;

            textBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(43, 52, 73),
                Location = new Point(10, 9),
                Width = Width - 20
            };

            textBox.TextChanged += (s, e) =>
                OnTextChanged(EventArgs.Empty);

            Controls.Add(textBox);

            Height = 38;

            Resize += (s, e) =>
            {
                TextBoxYerlesiminiAyarla();
                Yuvarlat();
            };

            TextBoxYerlesiminiAyarla();
            Yuvarlat();
        }

        public new void Clear()
        {
            textBox.Clear();
        }

        private void TextBoxYerlesiminiAyarla()
        {
            if (textBox == null)
                return;

            textBox.Location = new Point(
                icBosluk,
                Math.Max(2, (Height - textBox.PreferredHeight) / 2));

            textBox.Width = Math.Max(10, Width - icBosluk * 2);
        }

        private void Yuvarlat()
        {
            if (Width <= 0 || Height <= 0)
                return;

            int r = Math.Min(cornerRadius * 2,
                Math.Min(Width, Height));

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, r, r, 180, 90);
                path.AddArc(Width - r - 1, 0, r, r, 270, 90);
                path.AddArc(Width - r - 1, Height - r - 1, r, r, 0, 90);
                path.AddArc(0, Height - r - 1, r, r, 90, 90);
                path.CloseFigure();

                Region = new Region(path);
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int r = Math.Min(cornerRadius * 2,
                Math.Min(Width, Height));

            using (GraphicsPath path = new GraphicsPath())
            using (Pen pen = new Pen(Color.FromArgb(225, 222, 240), 1.2f))
            {
                path.AddArc(0, 0, r, r, 180, 90);
                path.AddArc(Width - r - 1, 0, r, r, 270, 90);
                path.AddArc(Width - r - 1, Height - r - 1, r, r, 0, 90);
                path.AddArc(0, Height - r - 1, r, r, 90, 90);
                path.CloseFigure();

                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    // YUVARLAK DEVEXPRESS BUTON
    public class RoundedSimpleButton : SimpleButton
    {
        private int cornerRadius = 12;

        public int CornerRadius
        {
            get { return cornerRadius; }
            set
            {
                cornerRadius = value;
                Yuvarlat();
            }
        }

        public RoundedSimpleButton()
        {
            Resize += (s, e) => Yuvarlat();
            Yuvarlat();
        }

        private void Yuvarlat()
        {
            if (Width <= 0 || Height <= 0)
                return;

            int r = Math.Min(cornerRadius * 2,
                Math.Min(Width, Height));

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, r, r, 180, 90);
                path.AddArc(Width - r - 1, 0, r, r, 270, 90);
                path.AddArc(Width - r - 1, Height - r - 1, r, r, 0, 90);
                path.AddArc(0, Height - r - 1, r, r, 90, 90);
                path.CloseFigure();

                Region = new Region(path);
            }
        }
    }
}
