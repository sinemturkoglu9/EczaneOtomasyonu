
using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using EczaneOtomasyonu.Database;

namespace EczaneOtomasyonu
{
    public partial class FrmSatis : Form
    {
        private readonly Color lacivert = Color.FromArgb(23, 29, 53);
        private readonly Color mor = Color.FromArgb(126, 87, 255);
        private readonly Color arkaPlan = Color.FromArgb(243, 245, 252);
        private readonly Color yazi = Color.FromArgb(43, 52, 73);
        private readonly Color gri = Color.FromArgb(135, 144, 160);
        private readonly Color lila = Color.FromArgb(244, 242, 255);
        private readonly Color yesil = Color.FromArgb(35, 170, 120);
        private readonly Color turuncu = Color.FromArgb(230, 165, 55);

        private Panel anaPanel;
        private Panel ozetAlan;

        private RoundedSalePanel[] ozetKartlari =
            new RoundedSalePanel[3];

        private RoundedSalePanel listePanel;
        private RoundedSalePanel sepetPanel;
        private RoundedSalePanel aramaPanel;

        private TextBox txtArama;
        private DataGridView dgvIlaclar;
        private DataGridView dgvSepet;

        private Label lblToplam;
        private Label lblIlacSayisi;
        private Label lblSepetAdedi;
        private Label lblKayit;
        private Label lblOzetToplam;
        private Label lblGenelToplamBaslik;
        private Label lblListeBilgi;

        private SaleButton btnSatis;
        private SaleButton btnSepettenCikar;

        private DataTable sepet;

        public FrmSatis()
        {
            Text = "Satış İşlemleri";
            BackColor = arkaPlan;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            MinimumSize = new Size(700, 600);

            sepet = new DataTable();
            sepet.Columns.Add("Id", typeof(int));
            sepet.Columns.Add("İlaç Adı", typeof(string));
            sepet.Columns.Add("Miktar", typeof(int));
            sepet.Columns.Add("Birim Fiyat", typeof(decimal));
            sepet.Columns.Add("Tutar", typeof(decimal));

            EkraniOlustur();
            IlaclariListele();
            SepetiGuncelle();
        }

        private Label Etiket(
            string metin, int boyut, Color renk, bool kalin = false)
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

        private RoundedSalePanel Kart()
        {
            return new RoundedSalePanel
            {
                BackColor = Color.White,
                CornerRadius = 20
            };
        }

        private void EkraniOlustur()
        {
            anaPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = false,
                BackColor = arkaPlan,
                Padding = new Padding(0)
            };

            Controls.Add(anaPanel);

            Label baslik = Etiket(
                "Satış İşlemleri", 27, yazi, true);
            baslik.Location = new Point(30, 22);
            anaPanel.Controls.Add(baslik);

            Label altBaslik = Etiket(
                "İlaç satışlarınızı kolayca oluşturun ve yönetin.",
                10, gri);
            altBaslik.Location = new Point(33, 66);
            anaPanel.Controls.Add(altBaslik);

            ozetAlan = new Panel
            {
                Location = new Point(30, 105),
                Height = 105,
                BackColor = arkaPlan
            };

            anaPanel.Controls.Add(ozetAlan);

            ozetKartlari[0] = OzetKarti(
                "KAYITLI İLAÇ", "0", "İlaç çeşidi", mor);

            ozetKartlari[1] = OzetKarti(
                "SEPETTEKİ ÜRÜN", "0", "Ürün çeşidi", yesil);

            ozetKartlari[2] = OzetKarti(
                "SATIŞ TUTARI", "0,00 ₺", "Genel toplam", turuncu);

            ozetAlan.Controls.AddRange(ozetKartlari);

            // İLAÇ SEÇİMİ
            listePanel = Kart();
            listePanel.Location = new Point(30, 230);
            anaPanel.Controls.Add(listePanel);

            Label listeBaslik = Etiket(
                "İlaç Seçimi", 17, yazi, true);
            listeBaslik.Location = new Point(22, 20);
            listePanel.Controls.Add(listeBaslik);

            Label listeAlt = Etiket(
                "Satışa eklemek istediğiniz ilacı seçin.",
                9, gri);
            listeAlt.Location = new Point(24, 49);
            listePanel.Controls.Add(listeAlt);

            aramaPanel = new RoundedSalePanel
            {
                BackColor = lila,
                CornerRadius = 12,
                Location = new Point(22, 85),
                Height = 43
            };

            listePanel.Controls.Add(aramaPanel);

            Label simge = Etiket("⌕", 21, mor, true);
            simge.Location = new Point(13, 6);
            aramaPanel.Controls.Add(simge);

            txtArama = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = lila,
                ForeColor = gri,
                Font = new Font("Segoe UI", 10),
                Location = new Point(43, 13),
                Width = 300,
                Text = "İlaç adı veya barkod ile ara..."
            };

            txtArama.GotFocus += (s, e) =>
            {
                if (txtArama.Text ==
                    "İlaç adı veya barkod ile ara...")
                {
                    txtArama.Clear();
                    txtArama.ForeColor = yazi;
                }
            };

            txtArama.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtArama.Text))
                {
                    txtArama.Text =
                        "İlaç adı veya barkod ile ara...";
                    txtArama.ForeColor = gri;
                }
            };

            txtArama.TextChanged += (s, e) =>
            {
                if (txtArama.Focused)
                    IlaclariListele();
            };

            aramaPanel.Controls.Add(txtArama);

            lblKayit = Etiket("0 kayıt", 9, gri);
            lblKayit.Location = new Point(24, 145);
            listePanel.Controls.Add(lblKayit);

            Label tabloBaslik = Etiket(
                "KAYITLI İLAÇLAR", 9, gri, true);
            tabloBaslik.Location = new Point(24, 175);
            listePanel.Controls.Add(tabloBaslik);

            dgvIlaclar = TabloOlustur();
            dgvIlaclar.Location = new Point(22, 205);
            dgvIlaclar.CellDoubleClick +=
                DgvIlaclar_CellDoubleClick;

            listePanel.Controls.Add(dgvIlaclar);

            lblListeBilgi = Etiket(
                "İlacı sepete eklemek için satıra çift tıklayın.",
                9, gri);
            listePanel.Controls.Add(lblListeBilgi);

            // SATIŞ SEPETİ
            sepetPanel = Kart();
            sepetPanel.Location = new Point(30, 230);
            anaPanel.Controls.Add(sepetPanel);

            Label sepetBaslik = Etiket(
                "Satış Sepeti", 17, yazi, true);
            sepetBaslik.Location = new Point(22, 20);
            sepetPanel.Controls.Add(sepetBaslik);

            Label sepetAlt = Etiket(
                "Satışa eklediğiniz ürünleri buradan kontrol edin.",
                9, gri);
            sepetAlt.Location = new Point(24, 49);
            sepetPanel.Controls.Add(sepetAlt);

            dgvSepet = TabloOlustur();
            dgvSepet.Location = new Point(22, 85);
            sepetPanel.Controls.Add(dgvSepet);

            btnSepettenCikar = new SaleButton
            {
                Text = "SEÇİLİ ÜRÜNÜ ÇIKAR",
                BackColor = lila,
                ForeColor = mor,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                CornerRadius = 12,
                Size = new Size(190, 38)
            };

            btnSepettenCikar.Click +=
                BtnSepettenCikar_Click;

            sepetPanel.Controls.Add(btnSepettenCikar);

            lblGenelToplamBaslik = Etiket(
                "GENEL TOPLAM", 9, gri, true);
            sepetPanel.Controls.Add(lblGenelToplamBaslik);

            lblToplam = Etiket(
                "0,00 ₺", 23, mor, true);
            sepetPanel.Controls.Add(lblToplam);

            btnSatis = new SaleButton
            {
                Text = "SATIŞI TAMAMLA",
                BackColor = mor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                CornerRadius = 14,
                Size = new Size(220, 43)
            };

            btnSatis.Click += BtnSatis_Click;
            sepetPanel.Controls.Add(btnSatis);

            anaPanel.Resize += (s, e) =>
            {
                YerlesimiAyarla();
            };

            Shown += (s, e) => YerlesimiAyarla();

            YerlesimiAyarla();
        }

        private RoundedSalePanel OzetKarti(
            string baslik,
            string deger,
            string aciklama,
            Color renk)
        {
            RoundedSalePanel kart = new RoundedSalePanel
            {
                BackColor = Color.White,
                CornerRadius = 16,
                Height = 105
            };

            Panel cizgi = new Panel
            {
                BackColor = renk,
                Location = new Point(16, 18),
                Size = new Size(4, 68)
            };

            kart.Controls.Add(cizgi);

            Label baslikLabel = Etiket(
                baslik, 8, gri, true);
            baslikLabel.Location = new Point(30, 14);
            kart.Controls.Add(baslikLabel);

            Label degerLabel = Etiket(
                deger, 21, renk, true);
            degerLabel.Location = new Point(30, 35);
            kart.Controls.Add(degerLabel);

            Label aciklamaLabel = Etiket(
                aciklama, 8, gri);
            aciklamaLabel.Location = new Point(30, 77);
            kart.Controls.Add(aciklamaLabel);

            if (baslik == "KAYITLI İLAÇ")
                lblIlacSayisi = degerLabel;

            if (baslik == "SEPETTEKİ ÜRÜN")
                lblSepetAdedi = degerLabel;

            if (baslik == "SATIŞ TUTARI")
                lblOzetToplam = degerLabel;

            return kart;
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
                GridColor = Color.FromArgb(237, 239, 247),
                CellBorderStyle =
                    DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.None,
                ScrollBars = ScrollBars.Vertical
            };

            tablo.ColumnHeadersDefaultCellStyle.BackColor = lacivert;
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tablo.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                lacivert;

            tablo.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            tablo.DefaultCellStyle.ForeColor = yazi;
            tablo.DefaultCellStyle.BackColor = Color.White;

            tablo.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(229, 222, 255);

            tablo.DefaultCellStyle.SelectionForeColor = yazi;

            tablo.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(249, 249, 253);

            tablo.RowTemplate.Height = 45;
            tablo.ColumnHeadersHeight = 43;

            tablo.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            return tablo;
        }

        private void YerlesimiAyarla()
        {
            if (anaPanel == null ||
                listePanel == null ||
                sepetPanel == null ||
                anaPanel.ClientSize.Width <= 0 ||
                anaPanel.ClientSize.Height <= 0)
                return;

            int panelGenislik = anaPanel.ClientSize.Width;
            int panelYukseklik = anaPanel.ClientSize.Height;

            int kenarBosluk = 24;

            int kullanilabilirGenislik =
                panelGenislik - (kenarBosluk * 2);

            if (kullanilabilirGenislik < 600)
                kullanilabilirGenislik = 600;

            ozetAlan.Location = new Point(kenarBosluk, 105);
            ozetAlan.Width = kullanilabilirGenislik;

            int kartGenislik =
                (kullanilabilirGenislik - 24) / 3;

            for (int i = 0; i < 3; i++)
            {
                ozetKartlari[i].Width = kartGenislik;
                ozetKartlari[i].Height = 105;

                ozetKartlari[i].Location =
                    new Point(i * (kartGenislik + 12), 0);
            }

            int kartYukseklik = panelYukseklik - 255;

            if (kartYukseklik < 400)
                kartYukseklik = 400;

            int kartUst = 230;
            int aralik = 18;

            int solGenislik =
                (kullanilabilirGenislik - aralik) * 58 / 100;

            int sagGenislik =
                kullanilabilirGenislik - solGenislik - aralik;

            listePanel.Location =
                new Point(kenarBosluk, kartUst);

            listePanel.Size =
                new Size(solGenislik, kartYukseklik);

            sepetPanel.Location =
                new Point(
                    kenarBosluk + solGenislik + aralik,
                    kartUst);

            sepetPanel.Size =
                new Size(sagGenislik, kartYukseklik);

            aramaPanel.Width = solGenislik - 44;
            txtArama.Width = aramaPanel.Width - 65;

            dgvIlaclar.Width = solGenislik - 44;

            int ilacTabloYukseklik =
                kartYukseklik - 290;

            if (ilacTabloYukseklik < 140)
                ilacTabloYukseklik = 140;

            dgvIlaclar.Height = ilacTabloYukseklik;

            lblListeBilgi.Location =
                new Point(24, kartYukseklik - 30);

            dgvSepet.Width = sagGenislik - 44;

            int sepetTabloYukseklik =
                kartYukseklik - 260;

            if (sepetTabloYukseklik < 130)
                sepetTabloYukseklik = 130;

            dgvSepet.Height = sepetTabloYukseklik;

            int altBolumY = kartYukseklik - 135;

            btnSepettenCikar.Location =
                new Point(22, altBolumY);

            lblGenelToplamBaslik.Location =
                new Point(24, kartYukseklik - 88);

            lblToplam.Location =
                new Point(24, kartYukseklik - 65);

            btnSatis.Location =
                new Point(
                    sagGenislik - btnSatis.Width - 22,
                    kartYukseklik - 82);
        }

        // İLAÇLARI LİSTELE
        private void IlaclariListele()
        {
            try
            {
                string arama = txtArama.Text.Trim();

                if (arama == "İlaç adı veya barkod ile ara...")
                    arama = "";

                using (SQLiteConnection con =
                    DatabaseHelper.GetConnection())
                {
                    con.Open();

                    string sql = @"
                        SELECT Id,
                               Name AS 'İlaç Adı',
                               Stock AS 'Stok',
                               Price AS 'Birim Fiyat'
                        FROM Medicines
                        WHERE Name LIKE @arama
                           OR Barcode LIKE @arama
                        ORDER BY Name;";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@arama", "%" + arama + "%");

                        using (SQLiteDataAdapter adapter =
                            new SQLiteDataAdapter(cmd))
                        {
                            DataTable tablo = new DataTable();
                            adapter.Fill(tablo);

                            dgvIlaclar.DataSource = tablo;

                            lblKayit.Text =
                                tablo.Rows.Count + " kayıt";

                            if (dgvIlaclar.Columns["Id"] != null)
                                dgvIlaclar.Columns["Id"].Visible = false;

                            if (dgvIlaclar.Columns["Birim Fiyat"] != null)
                            {
                                dgvIlaclar.Columns["Birim Fiyat"]
                                    .DefaultCellStyle.Format = "N2";
                            }

                            lblIlacSayisi.Text =
                                tablo.Rows.Count.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "İlaçlar yüklenemedi: " + ex.Message);
            }
        }

        // İLACI SEPETE EKLE
        private void DgvIlaclar_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir =
                dgvIlaclar.Rows[e.RowIndex];

            int id = Convert.ToInt32(
                satir.Cells["Id"].Value);

            string ad = Convert.ToString(
                satir.Cells["İlaç Adı"].Value);

            int stok = Convert.ToInt32(
                satir.Cells["Stok"].Value);

            decimal fiyat = Convert.ToDecimal(
                satir.Cells["Birim Fiyat"].Value);

            if (stok <= 0)
            {
                MessageBox.Show(
                    "Bu ilacın stok miktarı bulunmuyor.");
                return;
            }

            DataRow mevcut = null;

            foreach (DataRow satirSepet in sepet.Rows)
            {
                if (Convert.ToInt32(satirSepet["Id"]) == id)
                {
                    mevcut = satirSepet;
                    break;
                }
            }

            if (mevcut != null)
            {
                int yeniMiktar =
                    Convert.ToInt32(mevcut["Miktar"]) + 1;

                if (yeniMiktar > stok)
                {
                    MessageBox.Show(
                        "Stok miktarından fazla ürün eklenemez.");
                    return;
                }

                mevcut["Miktar"] = yeniMiktar;
                mevcut["Tutar"] = yeniMiktar * fiyat;
            }
            else
            {
                DataRow yeni = sepet.NewRow();

                yeni["Id"] = id;
                yeni["İlaç Adı"] = ad;
                yeni["Miktar"] = 1;
                yeni["Birim Fiyat"] = fiyat;
                yeni["Tutar"] = fiyat;

                sepet.Rows.Add(yeni);
            }

            SepetiGuncelle();
        }

        // SEPETİ GÜNCELLE
        private void SepetiGuncelle()
        {
            dgvSepet.DataSource = sepet;

            if (dgvSepet.Columns["Id"] != null)
                dgvSepet.Columns["Id"].Visible = false;

            if (dgvSepet.Columns["Birim Fiyat"] != null)
            {
                dgvSepet.Columns["Birim Fiyat"]
                    .DefaultCellStyle.Format = "N2";
            }

            if (dgvSepet.Columns["Tutar"] != null)
            {
                dgvSepet.Columns["Tutar"]
                    .DefaultCellStyle.Format = "N2";
            }

            decimal toplam = 0;

            foreach (DataRow satir in sepet.Rows)
                toplam += Convert.ToDecimal(satir["Tutar"]);

            lblToplam.Text = toplam.ToString("N2") + " ₺";
            lblOzetToplam.Text = toplam.ToString("N2") + " ₺";

            lblSepetAdedi.Text =
                sepet.Rows.Count.ToString();
        }

        // SEPETTEN ÜRÜN ÇIKAR
        private void BtnSepettenCikar_Click(
            object sender,
            EventArgs e)
        {
            if (dgvSepet.CurrentRow == null ||
                dgvSepet.CurrentRow.Index < 0)
            {
                MessageBox.Show(
                    "Önce sepetten bir ürün seçin.");
                return;
            }

            int id = Convert.ToInt32(
                dgvSepet.CurrentRow.Cells["Id"].Value);

            foreach (DataRow satir in sepet.Rows)
            {
                if (Convert.ToInt32(satir["Id"]) == id)
                {
                    sepet.Rows.Remove(satir);
                    break;
                }
            }

            SepetiGuncelle();
        }

        // SATIŞI TAMAMLA VE VERİTABANINA KAYDET
        private void BtnSatis_Click(
            object sender,
            EventArgs e)
        {
            if (sepet.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Satış yapabilmek için önce sepete ilaç ekleyin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            decimal genelToplam = 0;

            foreach (DataRow satir in sepet.Rows)
            {
                genelToplam += Convert.ToDecimal(satir["Tutar"]);
            }

            DialogResult onay = MessageBox.Show(
                "Toplam satış tutarı: " +
                genelToplam.ToString("N2") +
                " ₺\n\nSatışı tamamlamak istiyor musunuz?",
                "Satış Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                using (SQLiteConnection con =
                    DatabaseHelper.GetConnection())
                {
                    con.Open();

                    using (SQLiteTransaction transaction =
                        con.BeginTransaction())
                    {
                        try
                        {
                            // 1. TÜM ÜRÜNLERİN STOKLARINI KONTROL ET
                            foreach (DataRow satir in sepet.Rows)
                            {
                                int ilacId =
                                    Convert.ToInt32(satir["Id"]);

                                int miktar =
                                    Convert.ToInt32(satir["Miktar"]);

                                string stokSql = @"
                                    SELECT Stock
                                    FROM Medicines
                                    WHERE Id = @id;";

                                using (SQLiteCommand cmd =
                                    new SQLiteCommand(
                                        stokSql, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue(
                                        "@id", ilacId);

                                    object sonuc = cmd.ExecuteScalar();

                                    if (sonuc == null)
                                    {
                                        throw new Exception(
                                            "Sepetteki ilaç veritabanında bulunamadı.");
                                    }

                                    int mevcutStok =
                                        Convert.ToInt32(sonuc);

                                    if (mevcutStok < miktar)
                                    {
                                        throw new Exception(
                                            satir["İlaç Adı"] +
                                            " için yeterli stok yok. Mevcut stok: " +
                                            mevcutStok);
                                    }
                                }
                            }

                            // 2. SATIŞ KAYDI OLUŞTUR
                            string satisSql = @"
                                INSERT INTO Sales
                                (SaleDate, TotalAmount)
                                VALUES (@date, @total);

                                SELECT last_insert_rowid();";

                            long satisId;

                            using (SQLiteCommand cmd =
                                new SQLiteCommand(
                                    satisSql, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@date",
                                    DateTime.Now.ToString(
                                        "yyyy-MM-dd HH:mm:ss"));

                                cmd.Parameters.AddWithValue(
                                    "@total", genelToplam);

                                satisId = Convert.ToInt64(
                                    cmd.ExecuteScalar());
                            }

                            // 3. SATIŞ DETAYLARINI KAYDET
                            // 4. STOKLARI DÜŞ
                            foreach (DataRow satir in sepet.Rows)
                            {
                                int ilacId =
                                    Convert.ToInt32(satir["Id"]);

                                int miktar =
                                    Convert.ToInt32(satir["Miktar"]);

                                decimal birimFiyat =
                                    Convert.ToDecimal(
                                        satir["Birim Fiyat"]);

                                string detaySql = @"
                                    INSERT INTO SaleDetails
                                    (SaleId, MedicineId, Quantity, UnitPrice)
                                    VALUES
                                    (@saleId, @medicineId, @quantity, @price);";

                                using (SQLiteCommand cmd =
                                    new SQLiteCommand(
                                        detaySql, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue(
                                        "@saleId", satisId);

                                    cmd.Parameters.AddWithValue(
                                        "@medicineId", ilacId);

                                    cmd.Parameters.AddWithValue(
                                        "@quantity", miktar);

                                    cmd.Parameters.AddWithValue(
                                        "@price", birimFiyat);

                                    cmd.ExecuteNonQuery();
                                }

                                string stokSql = @"
                                    UPDATE Medicines
                                    SET Stock = Stock - @quantity
                                    WHERE Id = @id
                                    AND Stock >= @quantity;";

                                using (SQLiteCommand cmd =
                                    new SQLiteCommand(
                                        stokSql, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue(
                                        "@quantity", miktar);

                                    cmd.Parameters.AddWithValue(
                                        "@id", ilacId);

                                    int etkilenenSatir =
                                        cmd.ExecuteNonQuery();

                                    if (etkilenenSatir != 1)
                                    {
                                        throw new Exception(
                                            "Stok güncellenemedi. Satış iptal edildi.");
                                    }
                                }
                            }

                            // TÜM İŞLEMLER BAŞARILI
                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                // 5. SEPETİ TEMİZLE
                sepet.Rows.Clear();

                SepetiGuncelle();
                IlaclariListele();

                MessageBox.Show(
                    "Satış başarıyla tamamlandı!\n\n" +
                    "Satış tutarı: " +
                    genelToplam.ToString("N2") + " ₺",
                    "Satış Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Satış gerçekleştirilemedi:\n" + ex.Message,
                    "Satış Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }

    // YUVARLATILMIŞ PANEL
    public class RoundedSalePanel : Panel
    {
        public int CornerRadius { get; set; } = 18;

        public RoundedSalePanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (Width < 2 || Height < 2)
                return;

            using (GraphicsPath path = YuvarlakYol())
            {
                Region eski = Region;
                Region = new Region(path);

                if (eski != null)
                    eski.Dispose();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (Width < 2 || Height < 2)
                return;

            e.Graphics.SmoothingMode =
                SmoothingMode.AntiAlias;

            using (GraphicsPath path = YuvarlakYol())
            using (SolidBrush brush =
                new SolidBrush(BackColor))
            using (Pen pen = new Pen(
                Color.FromArgb(237, 239, 247), 1))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
        }

        private GraphicsPath YuvarlakYol()
        {
            GraphicsPath path = new GraphicsPath();

            int cap = Math.Min(
                CornerRadius * 2,
                Math.Min(Width - 1, Height - 1));

            path.AddArc(0, 0, cap, cap, 180, 90);
            path.AddArc(
                Width - cap - 1, 0, cap, cap, 270, 90);
            path.AddArc(
                Width - cap - 1,
                Height - cap - 1,
                cap, cap, 0, 90);
            path.AddArc(
                0, Height - cap - 1,
                cap, cap, 90, 90);

            path.CloseFigure();

            return path;
        }
    }

    // YUVARLATILMIŞ BUTON
    public class SaleButton : Button
    {
        public int CornerRadius { get; set; } = 14;

        public SaleButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
            DoubleBuffered = true;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (Width < 2 || Height < 2)
                return;

            using (GraphicsPath path = YuvarlakYol())
            {
                Region eski = Region;
                Region = new Region(path);

                if (eski != null)
                    eski.Dispose();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode =
                SmoothingMode.AntiAlias;

            using (GraphicsPath path = YuvarlakYol())
            using (SolidBrush brush =
                new SolidBrush(BackColor))
            {
                e.Graphics.FillPath(brush, path);

                TextRenderer.DrawText(
                    e.Graphics,
                    Text,
                    Font,
                    ClientRectangle,
                    ForeColor,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine);
            }
        }

        private GraphicsPath YuvarlakYol()
        {
            GraphicsPath path = new GraphicsPath();

            int cap = Math.Min(
                CornerRadius * 2,
                Math.Min(Width - 1, Height - 1));

            path.AddArc(0, 0, cap, cap, 180, 90);
            path.AddArc(
                Width - cap - 1, 0, cap, cap, 270, 90);
            path.AddArc(
                Width - cap - 1,
                Height - cap - 1,
                cap, cap, 0, 90);
            path.AddArc(
                0, Height - cap - 1,
                cap, cap, 90, 90);

            path.CloseFigure();

            return path;
        }
    }
}
