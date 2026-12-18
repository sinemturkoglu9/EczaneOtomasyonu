
using System;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace EczaneOtomasyonu.Database
{
    internal class DatabaseHelper
    {
        private static readonly string dbPath =
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "eczane.db"
            );

        private static readonly string connectionString =
            "Data Source=" + dbPath + ";Version=3;";

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        // Şifreyi SHA256 ile özetler.
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder result = new StringBuilder();

                foreach (byte b in hash)
                {
                    result.Append(b.ToString("x2"));
                }

                return result.ToString();
            }
        }

        public static void InitializeDatabase()
        {
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
            }

            using (SQLiteConnection connection = GetConnection())
            {
                connection.Open();

                using (SQLiteCommand pragma = new SQLiteCommand(
                    "PRAGMA foreign_keys = ON;", connection))
                {
                    pragma.ExecuteNonQuery();
                }

                string sql = @"

                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    Username TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL,
                    Role TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Medicines (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Barcode TEXT UNIQUE,
                    ActiveIngredient TEXT,
                    Category TEXT,
                    Price REAL NOT NULL DEFAULT 0,
                    Stock INTEGER NOT NULL DEFAULT 0,
                    MinimumStock INTEGER NOT NULL DEFAULT 5,
                    ExpiryDate TEXT
                );

                CREATE TABLE IF NOT EXISTS Suppliers (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Phone TEXT,
                    Email TEXT,
                    Address TEXT
                );

                CREATE TABLE IF NOT EXISTS Purchases (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    SupplierId INTEGER,
                    PurchaseDate TEXT NOT NULL,
                    TotalAmount REAL NOT NULL DEFAULT 0,
                    FOREIGN KEY (SupplierId)
                        REFERENCES Suppliers(Id)
                );

                CREATE TABLE IF NOT EXISTS PurchaseDetails (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    PurchaseId INTEGER NOT NULL,
                    MedicineId INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL,
                    UnitPrice REAL NOT NULL,
                    FOREIGN KEY (PurchaseId)
                        REFERENCES Purchases(Id),
                    FOREIGN KEY (MedicineId)
                        REFERENCES Medicines(Id)
                );

                CREATE TABLE IF NOT EXISTS Sales (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    SaleDate TEXT NOT NULL,
                    TotalAmount REAL NOT NULL DEFAULT 0
                );

                CREATE TABLE IF NOT EXISTS SaleDetails (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    SaleId INTEGER NOT NULL,
                    MedicineId INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL,
                    UnitPrice REAL NOT NULL,
                    FOREIGN KEY (SaleId)
                        REFERENCES Sales(Id),
                    FOREIGN KEY (MedicineId)
                        REFERENCES Medicines(Id)
                );

                CREATE TABLE IF NOT EXISTS StockMovements (
                     Id INTEGER PRIMARY KEY AUTOINCREMENT,
                     MedicineId INTEGER NOT NULL,
                     MovementType TEXT NOT NULL,
                     Quantity INTEGER NOT NULL,
                     PreviousStock INTEGER NOT NULL,
                     NewStock INTEGER NOT NULL,
                     MovementDate TEXT NOT NULL,
                     Description TEXT,
                     FOREIGN KEY (MedicineId)
                         REFERENCES Medicines(Id)
                );
                

                CREATE INDEX IF NOT EXISTS IX_Medicines_Name
                ON Medicines(Name);

                CREATE INDEX IF NOT EXISTS IX_Sales_SaleDate
                ON Sales(SaleDate);

                ";

                using (SQLiteCommand command =
                    new SQLiteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }

                // İlk yönetici hesabını oluştur.
                string adminSql = @"
                    INSERT OR IGNORE INTO Users
                    (FullName, Username, PasswordHash, Role)
                    VALUES
                    (@name, @username, @password, @role);
                ";

                using (SQLiteCommand command =
                    new SQLiteCommand(adminSql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@name", "Sistem Yöneticisi");

                    command.Parameters.AddWithValue(
                        "@username", "admin");

                    command.Parameters.AddWithValue(
                        "@password", HashPassword("12345"));

                    command.Parameters.AddWithValue(
                        "@role", "Admin");

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}




