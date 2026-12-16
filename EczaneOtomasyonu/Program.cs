
using System;
using System.Windows.Forms;

namespace EczaneOtomasyonu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Veritabanını oluştur ve tabloları hazırla.
            EczaneOtomasyonu.Database.DatabaseHelper.InitializeDatabase();

            // Ana ekranı başlat.
            Application.Run(new FrmGiris());
        }
    }
}
