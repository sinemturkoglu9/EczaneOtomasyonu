using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using EczaneOtomasyonu.Database;

namespace EczaneOtomasyonu
{
    public class FrmStokTakibi : Form
    {
        private readonly Color lacivert = Color.FromArgb(23, 29, 53);
        private readonly Color mor = Color.FromArgb(126, 87, 255);
        private readonly Color arkaPlan = Color.FromArgb(243, 245, 252);
        private readonly Color yazi = Color.FromArgb(43, 52, 73);
        private readonly Color gri = Color.FromArgb(135, 144, 160);
        private readonly Color lila = Color.FromArgb(244, 242, 255);
        private readonly Color yesil = Color.FromArgb(35, 170, 120);
        private readonly Color turuncu = Color.FromArgb(230, 165, 55);
        private readonly Color kirmizi = Color.FromArgb(220, 85, 105);

        private Panel icerik;
        private Panel kartAlani;
        private Panel[] ozetKartlari = new Panel[3];
        private StokKart listePanel;
        private StokKart islemPanel;
        private StokKart hareketPanel;
        private StokRoundedPanel aramaPanel;
        private StokRoundedPanel aciklamaPanel;
        private StokRoundedPanel cmbPanel;
        private StokRoundedPanel miktarPanel;
        private StokButon btnUygula;

        private DataGridView dgvIlaclar;
        private DataGridView dgvHareketler;
        private Panel ilacBosPanel;
        private Panel hareketBosPanel;

        private TextBox txtArama;
        private TextBox txtAciklama;
        private NumericUpDown nudMiktar;
        private ComboBox cmbHareketTuru;

        private Label lblToplam;
        private Label lblKritik;
        private Label lblTarihiYaklasan;
        private Label lblSeciliIlac;
        private Label lblKayitSayisi;

        private int seciliIlacId = 0;
        private int mevcutStok = 0;

        public FrmStokTakibi()
        {
            Text = "Stok Takibi";
            BackColor = arkaPlan;
            StartPosition = FormStartPosition.Manual;
            WindowState = FormWindowState.Normal;
            MinimumSize = Size.Empty;

            EkraniOlustur();
            IlaclariListele();
            OzetleriGuncelle();
            HareketleriListele();
        }

        private Label Etiket(string metin, int boyut, Color renk, bool kalin = false)
        {
            return new Label
            {
                Text = metin,
                Font = new Font("Segoe UI", boyut, kalin ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = renk,
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        private void EkraniOlustur()
        {
            icerik = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = arkaPlan,
                Padding = new Padding(30, 22, 30, 30)
            };
            Controls.Add(icerik);

            Label baslik = Etiket("Stok Takibi", 27, yazi, true);
            baslik.Location = new Point(30, 22);
            icerik.Controls.Add(baslik);

            Label altBaslik = Etiket("İlaç envanterinizi, kritik stok seviyelerini ve stok hareketlerini yönetin.", 10, gri);
            altBaslik.Location = new Point(33, 66);
            icerik.Controls.Add(altBaslik);

            kartAlani = new Panel { Location = new Point(30, 112), Height = 126, BackColor = arkaPlan };
            icerik.Controls.Add(kartAlani);

            ozetKartlari[0] = OzetKarti("TOPLAM İLAÇ", "Kayıtlı ilaç çeşidi", mor, out lblToplam);
            ozetKartlari[1] = OzetKarti("KRİTİK STOK", "Kontrol edilmesi gerekenler", turuncu, out lblKritik);
            ozetKartlari[2] = OzetKarti("TARİHİ YAKLAŞAN", "30 gün içinde süresi dolacak", kirmizi, out lblTarihiYaklasan);
            kartAlani.Controls.AddRange(ozetKartlari);

            // İlaç listesi kartı
            listePanel = PanelOlustur();
            listePanel.Location = new Point(30, 260);
            listePanel.Height = 360;
            icerik.Controls.Add(listePanel);

            Label listeBaslik = Etiket("İlaç Stok Listesi", 17, yazi, true);
            listeBaslik.Location = new Point(24, 20);
            listePanel.Controls.Add(listeBaslik);

            lblKayitSayisi = Etiket("0 kayıt", 9, gri);
            listePanel.Controls.Add(lblKayitSayisi);

            aramaPanel = new StokRoundedPanel { BackColor = lila, CornerRadius = 12, Location = new Point(22, 62), Height = 42 };
            listePanel.Controls.Add(aramaPanel);

            Label aramaSimge = Etiket("⌕", 20, mor, true);
            aramaSimge.Location = new Point(13, 7);
            aramaPanel.Controls.Add(aramaSimge);

            txtArama = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = lila,
                ForeColor = yazi,
                Font = new Font("Segoe UI", 10),
                Location = new Point(43, 12),
                Width = 500
            };
            txtArama.TextChanged += (s, e) => IlaclariListele();
            aramaPanel.Controls.Add(txtArama);

            Label kayitBaslik = Etiket("KAYITLI İLAÇLAR", 9, gri, true);
            kayitBaslik.Location = new Point(24, 119);
            listePanel.Controls.Add(kayitBaslik);

            dgvIlaclar = TabloOlustur();
            dgvIlaclar.Location = new Point(22, 148);
            dgvIlaclar.Height = 190;
            dgvIlaclar.CellClick += DgvIlaclar_CellClick;
            listePanel.Controls.Add(dgvIlaclar);

            ilacBosPanel = BosDurumPaneli("Henüz ilaç kaydı bulunmuyor", "İlaç Yönetimi bölümünden yeni ilaç ekleyebilirsiniz.");
            ilacBosPanel.Location = new Point(23, 194);
            ilacBosPanel.Height = 142;
            listePanel.Controls.Add(ilacBosPanel);
            ilacBosPanel.BringToFront();

            // Stok işlemi kartı
            islemPanel = PanelOlustur();
            islemPanel.Location = new Point(30, 640);
            islemPanel.Height = 220;
            icerik.Controls.Add(islemPanel);

            Label islemBaslik = Etiket("Stok İşlemi", 17, yazi, true);
            islemBaslik.Location = new Point(24, 18);
            islemPanel.Controls.Add(islemBaslik);

            Label islemAlt = Etiket("Seçili ilacın stok miktarını güvenli şekilde güncelleyin.", 9, gri);
            islemAlt.Location = new Point(26, 49);
            islemPanel.Controls.Add(islemAlt);

            lblSeciliIlac = Etiket("Henüz ilaç seçilmedi", 10, mor, true);
            lblSeciliIlac.Location = new Point(26, 82);
            islemPanel.Controls.Add(lblSeciliIlac);

            Label turBaslik = Etiket("İŞLEM TÜRÜ", 9, gri, true);
            turBaslik.Location = new Point(26, 119);
            islemPanel.Controls.Add(turBaslik);

            cmbPanel = new StokRoundedPanel { BackColor = lila, CornerRadius = 10, Location = new Point(25, 143), Size = new Size(190, 40) };
            islemPanel.Controls.Add(cmbPanel);
            cmbHareketTuru = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                BackColor = lila,
                ForeColor = yazi,
                Location = new Point(9, 8),
                Size = new Size(172, 25)
            };
            cmbHareketTuru.Items.Add("Stok Girişi");
            cmbHareketTuru.Items.Add("Stok Çıkışı");
            cmbHareketTuru.SelectedIndex = 0;
            cmbPanel.Controls.Add(cmbHareketTuru);

            Label miktarBaslik = Etiket("MİKTAR", 9, gri, true);
            miktarBaslik.Location = new Point(235, 119);
            islemPanel.Controls.Add(miktarBaslik);

            miktarPanel = new StokRoundedPanel { BackColor = lila, CornerRadius = 10, Location = new Point(235, 143), Size = new Size(130, 40) };
            islemPanel.Controls.Add(miktarPanel);
            nudMiktar = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 1000000,
                Value = 1,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                BackColor = lila,
                ForeColor = yazi,
                Location = new Point(9, 8),
                Size = new Size(112, 25)
            };
            miktarPanel.Controls.Add(nudMiktar);

            Label aciklamaBaslik = Etiket("AÇIKLAMA", 9, gri, true);
            aciklamaBaslik.Location = new Point(385, 119);
            islemPanel.Controls.Add(aciklamaBaslik);

            aciklamaPanel = new StokRoundedPanel { BackColor = lila, CornerRadius = 10, Location = new Point(385, 143), Size = new Size(220, 40) };
            islemPanel.Controls.Add(aciklamaPanel);
            txtAciklama = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = lila,
                ForeColor = yazi,
                Font = new Font("Segoe UI", 10),
                Location = new Point(10, 10),
                Width = 200
            };
            aciklamaPanel.Controls.Add(txtAciklama);

            btnUygula = ButonOlustur("STOK İŞLEMİNİ UYGULA");
            btnUygula.Location = new Point(625, 142);
            btnUygula.Size = new Size(230, 42);
            btnUygula.Click += BtnUygula_Click;
            islemPanel.Controls.Add(btnUygula);

            // Son hareketler kartı
            hareketPanel = PanelOlustur();
            hareketPanel.Location = new Point(30, 880);
            hareketPanel.Height = 300;
            icerik.Controls.Add(hareketPanel);

            Label hareketBaslik = Etiket("Son Stok Hareketleri", 17, yazi, true);
            hareketBaslik.Location = new Point(24, 18);
            hareketPanel.Controls.Add(hareketBaslik);

            Label hareketAlt = Etiket("Gerçekleştirilen son 100 stok işlemi", 9, gri);
            hareketAlt.Location = new Point(26, 49);
            hareketPanel.Controls.Add(hareketAlt);

            dgvHareketler = TabloOlustur();
            dgvHareketler.Location = new Point(22, 82);
            dgvHareketler.Height = 195;
            hareketPanel.Controls.Add(dgvHareketler);

            hareketBosPanel = BosDurumPaneli("Henüz stok hareketi bulunmuyor", "Stok girişi veya çıkışı yaptığınızda hareketler burada listelenecek.");
            hareketBosPanel.Location = new Point(23, 126);
            hareketBosPanel.Height = 150;
            hareketPanel.Controls.Add(hareketBosPanel);
            hareketBosPanel.BringToFront();

            icerik.Resize += (s, e) => YerlesimiAyarla();
            YerlesimiAyarla();
        }

        private Panel OzetKarti(string baslik, string aciklama, Color renk, out Label degerLabel)
        {
            StokKart kart = new StokKart { BackColor = Color.White, CornerRadius = 18, Height = 126 };
            Panel renkCizgisi = new Panel { BackColor = renk, Size = new Size(4, 76), Location = new Point(18, 25) };
            kart.Controls.Add(renkCizgisi);

            Label baslikLabel = Etiket(baslik, 9, gri, true);
            baslikLabel.Location = new Point(34, 18);
            kart.Controls.Add(baslikLabel);

            degerLabel = Etiket("0", 27, renk, true);
            degerLabel.Location = new Point(34, 43);
            kart.Controls.Add(degerLabel);

            Label aciklamaLabel = Etiket(aciklama, 8, gri);
            aciklamaLabel.Location = new Point(34, 94);
            kart.Controls.Add(aciklamaLabel);
            return kart;
        }

        private StokKart PanelOlustur()
        {
            return new StokKart { BackColor = Color.White, CornerRadius = 20 };
        }

        private Panel BosDurumPaneli(string baslik, string aciklama)
        {
            StokRoundedPanel panel = new StokRoundedPanel
            {
                BackColor = lila,
                CornerRadius = 14,
                Padding = new Padding(12)
            };

            Label ana = Etiket(baslik, 10, yazi, true);
            ana.AutoSize = false;
            ana.TextAlign = ContentAlignment.MiddleCenter;
            ana.Dock = DockStyle.Top;
            ana.Height = 32;
            panel.Controls.Add(ana);

            Label alt = Etiket(aciklama, 8, gri);
            alt.AutoSize = false;
            alt.TextAlign = ContentAlignment.MiddleCenter;
            alt.Dock = DockStyle.Fill;
            panel.Controls.Add(alt);
            return panel;
        }

        private void YerlesimiAyarla()
        {
            if (icerik == null || kartAlani == null || listePanel == null)
                return;

            int genislik = Math.Max(650, icerik.ClientSize.Width - 60);
            kartAlani.Width = genislik;
            int kartGenislik = (genislik - 24) / 3;

            for (int i = 0; i < 3; i++)
            {
                ozetKartlari[i].Width = kartGenislik;
                ozetKartlari[i].Location = new Point(i * (kartGenislik + 12), 0);
            }

            listePanel.Width = genislik;
            islemPanel.Width = genislik;
            hareketPanel.Width = genislik;

            dgvIlaclar.Width = genislik - 44;
            dgvHareketler.Width = genislik - 44;
            aramaPanel.Width = genislik - 44;
            txtArama.Width = Math.Max(150, aramaPanel.Width - 60);

            lblKayitSayisi.Location = new Point(genislik - 105, 24);
            ilacBosPanel.Width = genislik - 46;
            hareketBosPanel.Width = genislik - 46;

            int butonX = genislik - 255;
            int aciklamaX = 385;
            int aciklamaGenislik = Math.Max(150, butonX - aciklamaX - 20);
            aciklamaPanel.Width = aciklamaGenislik;
            txtAciklama.Width = aciklamaGenislik - 20;
            btnUygula.Location = new Point(butonX, 142);

            icerik.AutoScrollMinSize = new Size(0, 1220);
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
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(237, 239, 247),
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            };

            tablo.ColumnHeadersDefaultCellStyle.BackColor = lacivert;
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tablo.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor = lacivert;
            tablo.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            tablo.DefaultCellStyle.ForeColor = yazi;
            tablo.DefaultCellStyle.BackColor = Color.White;
            tablo.DefaultCellStyle.SelectionBackColor = Color.FromArgb(229, 222, 255);
            tablo.DefaultCellStyle.SelectionForeColor = yazi;
            tablo.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 249, 253);
            tablo.RowTemplate.Height = 38;
            tablo.ColumnHeadersHeight = 44;
            tablo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tablo.ScrollBars = ScrollBars.Both;
            return tablo;
        }

        private StokButon ButonOlustur(string metin)
        {
            return new StokButon
            {
                Text = metin,
                BackColor = mor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                CornerRadius = 14,
                Cursor = Cursors.Hand,
                Size = new Size(230, 42)
            };
        }

        private void IlaclariListele()
        {
            try
            {
                using (SQLiteConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"
                        SELECT Id,
                               Name AS 'İlaç Adı',
                               Barcode AS 'Barkod',
                               Stock AS 'Mevcut Stok',
                               MinimumStock AS 'Minimum Stok',
                               ExpiryDate AS 'Son Kullanma Tarihi',
                               CASE
                                   WHEN ExpiryDate IS NOT NULL
                                        AND date(ExpiryDate) <= date('now','localtime')
                                       THEN 'Süresi Dolmuş'
                                   WHEN ExpiryDate IS NOT NULL
                                        AND date(ExpiryDate) > date('now','localtime')
                                        AND date(ExpiryDate) <= date('now','localtime','+30 day')
                                       THEN 'Tarihi Yaklaşıyor'
                                   WHEN Stock <= MinimumStock
                                       THEN 'Kritik'
                                   ELSE 'Normal'
                               END AS 'Stok Durumu'
                        FROM Medicines
                        WHERE Name LIKE @arama OR Barcode LIKE @arama
                        ORDER BY Name;";

                    using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@arama", "%" + txtArama.Text.Trim() + "%");
                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                        {
                            DataTable tablo = new DataTable();
                            adapter.Fill(tablo);
                            dgvIlaclar.DataSource = tablo;
                            lblKayitSayisi.Text = tablo.Rows.Count + " kayıt";
                            ilacBosPanel.Visible = tablo.Rows.Count == 0;
                            if (dgvIlaclar.Columns["Id"] != null)
                                dgvIlaclar.Columns["Id"].Visible = false;

                            foreach (DataGridViewRow satir in dgvIlaclar.Rows)
                            {
                                string durum = Convert.ToString(satir.Cells["Stok Durumu"].Value);
                                if (durum == "Süresi Dolmuş")
                                {
                                    satir.Cells["Stok Durumu"].Style.ForeColor = kirmizi;
                                    satir.Cells["Stok Durumu"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                                }
                                else if (durum == "Tarihi Yaklaşıyor")
                                {
                                    satir.Cells["Stok Durumu"].Style.ForeColor = turuncu;
                                    satir.Cells["Stok Durumu"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                                }
                                else if (durum == "Kritik")
                                {
                                    satir.Cells["Stok Durumu"].Style.ForeColor = kirmizi;
                                    satir.Cells["Stok Durumu"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                                }
                                else
                                {
                                    satir.Cells["Stok Durumu"].Style.ForeColor = yesil;
                                }
                            }
                        }
                    }
                }
                if (ilacBosPanel.Visible) ilacBosPanel.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlaç listesi yüklenemedi: " + ex.Message);
            }
        }

        private void OzetleriGuncelle()
        {
            try
            {
                using (SQLiteConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"
                        SELECT COUNT(*) AS Toplam,
                               SUM(CASE WHEN Stock <= MinimumStock THEN 1 ELSE 0 END) AS Kritik,
                               SUM(CASE WHEN ExpiryDate IS NOT NULL AND date(ExpiryDate) > date('now','localtime') AND date(ExpiryDate) <= date('now','localtime','+30 day') THEN 1 ELSE 0 END) AS TarihiYaklasan
                        FROM Medicines;";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblToplam.Text = reader["Toplam"].ToString();
                            lblKritik.Text = reader["Kritik"] == DBNull.Value ? "0" : reader["Kritik"].ToString();
                            lblTarihiYaklasan.Text = reader["TarihiYaklasan"] == DBNull.Value ? "0" : reader["TarihiYaklasan"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Özet bilgileri alınamadı: " + ex.Message);
            }
        }

        private void DgvIlaclar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow satir = dgvIlaclar.Rows[e.RowIndex];
            seciliIlacId = Convert.ToInt32(satir.Cells["Id"].Value);
            mevcutStok = Convert.ToInt32(satir.Cells["Mevcut Stok"].Value);
            string ad = Convert.ToString(satir.Cells["İlaç Adı"].Value);
            lblSeciliIlac.Text = ad + "  •  Mevcut stok: " + mevcutStok;
        }

        private void BtnUygula_Click(object sender, EventArgs e)
        {
            if (seciliIlacId == 0)
            {
                MessageBox.Show("Önce listeden bir ilaç seçmelisin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int miktar = Convert.ToInt32(nudMiktar.Value);
            string hareketTuru = cmbHareketTuru.SelectedItem.ToString();
            int yeniStok;

            if (hareketTuru == "Stok Girişi")
                yeniStok = mevcutStok + miktar;
            else
            {
                if (miktar > mevcutStok)
                {
                    MessageBox.Show("Stok çıkışı mevcut stoktan fazla olamaz.");
                    return;
                }
                yeniStok = mevcutStok - miktar;
            }

            try
            {
                using (SQLiteConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    using (SQLiteCommand pragma = new SQLiteCommand("PRAGMA foreign_keys = ON;", con))
                        pragma.ExecuteNonQuery();

                    using (SQLiteTransaction transaction = con.BeginTransaction())
                    {
                        string guncelleSql = "UPDATE Medicines SET Stock = @yeniStok WHERE Id = @id;";
                        using (SQLiteCommand cmd = new SQLiteCommand(guncelleSql, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@yeniStok", yeniStok);
                            cmd.Parameters.AddWithValue("@id", seciliIlacId);
                            cmd.ExecuteNonQuery();
                        }

                        string hareketSql = @"
                            INSERT INTO StockMovements
                            (MedicineId, MovementType, Quantity, PreviousStock, NewStock, MovementDate, Description)
                            VALUES
                            (@medicineId, @type, @quantity, @previous, @new, @date, @description);";
                        using (SQLiteCommand cmd = new SQLiteCommand(hareketSql, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@medicineId", seciliIlacId);
                            cmd.Parameters.AddWithValue("@type", hareketTuru);
                            cmd.Parameters.AddWithValue("@quantity", miktar);
                            cmd.Parameters.AddWithValue("@previous", mevcutStok);
                            cmd.Parameters.AddWithValue("@new", yeniStok);
                            cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                            cmd.Parameters.AddWithValue("@description", txtAciklama.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                }

                MessageBox.Show("Stok işlemi başarıyla kaydedildi.", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mevcutStok = yeniStok;
                lblSeciliIlac.Text = "";
                foreach (DataGridViewRow seciliSatir in dgvIlaclar.Rows)
                {
                    if (Convert.ToInt32(seciliSatir.Cells["Id"].Value) == seciliIlacId)
                    {
                        lblSeciliIlac.Text = Convert.ToString(seciliSatir.Cells["İlaç Adı"].Value)
                            + "  •  Mevcut stok: " + mevcutStok;
                        break;
                    }
                }
                if (string.IsNullOrWhiteSpace(lblSeciliIlac.Text))
                    lblSeciliIlac.Text = "Seçili ilaç • Mevcut stok: " + mevcutStok;
                nudMiktar.Value = 1;
                txtAciklama.Clear();
                IlaclariListele();
                OzetleriGuncelle();
                HareketleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stok işlemi sırasında hata oluştu: " + ex.Message);
            }
        }

        private void HareketleriListele()
        {
            try
            {
                using (SQLiteConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"
                        SELECT StockMovements.Id,
                               Medicines.Name AS 'İlaç Adı',
                               StockMovements.MovementType AS 'İşlem Türü',
                               StockMovements.Quantity AS 'Miktar',
                               StockMovements.PreviousStock AS 'Önceki Stok',
                               StockMovements.NewStock AS 'Yeni Stok',
                               StockMovements.MovementDate AS 'İşlem Tarihi',
                               StockMovements.Description AS 'Açıklama'
                        FROM StockMovements
                        INNER JOIN Medicines ON Medicines.Id = StockMovements.MedicineId
                        ORDER BY StockMovements.Id DESC
                        LIMIT 100;";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);
                        dgvHareketler.DataSource = tablo;
                        bool kayitVar = tablo.Rows.Count > 0;
                        hareketBosPanel.Visible = !kayitVar;
                        if (dgvHareketler.Columns["Id"] != null)
                            dgvHareketler.Columns["Id"].Visible = false;
                    }
                }
                if (hareketBosPanel.Visible) hareketBosPanel.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stok hareketleri yüklenemedi: " + ex.Message);
            }
        }
    }

    public class StokKart : Panel
    {
        public int CornerRadius { get; set; } = 20;

        public StokKart()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (Width < 2 || Height < 2) return;
            using (GraphicsPath path = YuvarlakYol(new Rectangle(0, 0, Width, Height), CornerRadius))
            {
                Region eski = Region;
                Region = new Region(path);
                eski?.Dispose();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = YuvarlakYol(new Rectangle(0, 0, Width - 1, Height - 1), CornerRadius))
            using (SolidBrush brush = new SolidBrush(BackColor))
            using (Pen pen = new Pen(Color.FromArgb(237, 239, 247), 1))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
            base.OnPaint(e);
        }

        private GraphicsPath YuvarlakYol(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int cap = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            path.AddArc(r.X, r.Y, cap, cap, 180, 90);
            path.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
            path.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
            path.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public class StokRoundedPanel : Panel
    {
        public int CornerRadius { get; set; } = 12;

        public StokRoundedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (Width < 2 || Height < 2) return;
            using (GraphicsPath path = YuvarlakYol())
            {
                Region eski = Region;
                Region = new Region(path);
                eski?.Dispose();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = YuvarlakYol())
            using (SolidBrush brush = new SolidBrush(BackColor))
                e.Graphics.FillPath(brush, path);
        }

        private GraphicsPath YuvarlakYol()
        {
            GraphicsPath path = new GraphicsPath();
            int cap = Math.Min(CornerRadius * 2, Math.Min(Width - 1, Height - 1));
            path.AddArc(0, 0, cap, cap, 180, 90);
            path.AddArc(Width - cap - 1, 0, cap, cap, 270, 90);
            path.AddArc(Width - cap - 1, Height - cap - 1, cap, cap, 0, 90);
            path.AddArc(0, Height - cap - 1, cap, cap, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public class StokButon : Button
    {
        public int CornerRadius { get; set; } = 14;

        public StokButon()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
            DoubleBuffered = true;
            TabStop = false;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (Width < 2 || Height < 2) return;
            using (GraphicsPath path = YuvarlakYol())
            {
                Region eski = Region;
                Region = new Region(path);
                eski?.Dispose();
            }
        }

        private GraphicsPath YuvarlakYol()
        {
            GraphicsPath path = new GraphicsPath();
            int cap = Math.Min(CornerRadius * 2, Math.Min(Width - 1, Height - 1));
            path.AddArc(0, 0, cap, cap, 180, 90);
            path.AddArc(Width - cap - 1, 0, cap, cap, 270, 90);
            path.AddArc(Width - cap - 1, Height - cap - 1, cap, cap, 0, 90);
            path.AddArc(0, Height - cap - 1, cap, cap, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = YuvarlakYol())
            using (SolidBrush brush = new SolidBrush(BackColor))
                e.Graphics.FillPath(brush, path);

            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }
}
