using Npgsql;
using System;

namespace MusicApp.Database
{
    public class DatabaseHelper
    {
        private static string _connectionString = "Host=localhost;Port=5432;Database=music_app_db;Username=postgres;Password=123";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                return true;
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    $"Ошибка подключения к базе данных:\n{ex.Message}\n\nПроверьте, что PostgreSQL запущен и база данных создана.",
                    "Ошибка подключения",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
                return false;
            }
        }

        public static void InitializeDatabase()
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();

                string checkTableQuery = "SELECT EXISTS (SELECT FROM information_schema.tables WHERE table_name = 'tracks')";
                using var checkCmd = new NpgsqlCommand(checkTableQuery, connection);
                bool tablesExist = (bool)checkCmd.ExecuteScalar()!;

                if (!tablesExist)
                {
                    System.Windows.MessageBox.Show(
                        "Таблицы не найдены. Выполните SQL-скрипт database_setup.sql из корня проекта в pgAdmin 4.",
                        "Необходима инициализация БД",
                        System.Windows.MessageBoxButton.OK,
                        System.Windows.MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    $"Ошибка инициализации базы данных: {ex.Message}",
                    "Ошибка",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
            }
        }
    }
}
