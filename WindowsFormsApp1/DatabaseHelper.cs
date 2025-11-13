using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public class DatabaseHelper
    {
        private string connectionString;

        public DatabaseHelper()
        {
            connectionString = ConfigurationManager.ConnectionStrings["NashDekorConnection"].ConnectionString;
        }

        // Хэширование пароля
        private string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Пароль не может быть пустым", nameof(password));

            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password + GetPasswordSalt());
                byte[] hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        public void LogLoginAttempt(string login, bool success, string ipAddress = null)
        {
            try
            {
                string query = @"
                INSERT INTO LoginHistory (UserLogin, Success, IPAddress)
                VALUES (@UserLogin, @Success, @IPAddress)";

                SqlParameter[] parameters = {
                    new SqlParameter("@UserLogin", login),
                    new SqlParameter("@Success", success),
                    new SqlParameter("@IPAddress", ipAddress ?? (object)DBNull.Value)
                };

                ExecuteNonQuery(query, parameters);
            }
            catch (Exception ex)
            {
                // Логируем ошибку, но не прерываем работу
                System.Diagnostics.Debug.WriteLine($"Ошибка записи истории: {ex.Message}");
            }
        }

        // Проверка пользователя
        public (bool Success, string Role, string FullName) AuthenticateUser(string login, string password)
        {
            // Валидация входных параметров
            if (string.IsNullOrWhiteSpace(login))
                throw new ArgumentException("Логин не может быть пустым", nameof(login));

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Пароль не может быть пустым", nameof(password));

            try
            {
                string hashedPassword = HashPassword(password);

                // Используем параметризованный запрос для защиты от SQL-инъекций
                string query = @"
                SELECT u.FullName, r.RoleName
                FROM Users u
                INNER JOIN Roles r ON u.RoleID = r.RoleID
                WHERE u.Login = @Login AND u.PassHash = @PassHash";

                SqlParameter[] parameters = {
                    new SqlParameter("@Login", SqlDbType.NVarChar, 50) { Value = login },
                    new SqlParameter("@PassHash", SqlDbType.NVarChar, 255) { Value = hashedPassword }
                };

                DataTable result = ExecuteQuery(query, parameters);

                // Более безопасная проверка результата
                if (result?.Rows?.Count > 0)
                {
                    DataRow row = result.Rows[0];
                    string fullName = row.Field<string>("FullName") ?? string.Empty;
                    string role = row.Field<string>("RoleName") ?? string.Empty;
                    return (true, role, fullName);
                }

                return (false, string.Empty, string.Empty);
            }
            catch (SqlException ex)
            {
                // Логирование ошибки БД
                Logger.LogError($"Ошибка базы данных при авторизации: {ex.Message}");
                throw new Exception("Ошибка подключения к базе данных");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return (false, "", "");
            }

        }

        public static class Logger
        {
            public static void LogError(string message)
            {
                // Реализация логирования в файл/БД/консоль
                System.Diagnostics.Debug.WriteLine($"[ERROR] {DateTime.Now}: {message}");
            }
        }

        // Метод для получения соли
        private string GetPasswordSalt()
        {
            return ConfigurationManager.AppSettings["PasswordSalt"] ?? "default-salt";
        }

        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                try
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dataTable);
                }
                catch (Exception ex)
                {
                    throw new Exception($"Ошибка выполнения запроса: {ex.Message}");
                }
            }

            return dataTable;
        }

        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                try
                {
                    connection.Open();
                    return command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Ошибка выполнения команды: {ex.Message}");
                }
            }
        }

        // Методы для работы с продуктами
        public DataTable GetProducts()
        {
            string query = @"
            SELECT
                p.Article as 'Артикул',
                p.Product_name as 'Наименование',
                p.Product_type as 'Тип',
                p.Min_price as 'Минимальная цена',
                p.Roll_width as 'Ширина рулона',
                ISNULL((
                    SELECT SUM(pm.Quantity_of_material * m.Price_per_unit)
                    FROM Product_materials pm
                    INNER JOIN Materials m ON pm.Material_name = m.Material_name
                    WHERE pm.Product_name = p.Product_name
                ), 0) as 'Стоимость',
                (SELECT COUNT(*) FROM Product_materials pm WHERE pm.Product_name = p.Product_name) as 'Кол-во материалов'
            FROM Products p
            ORDER BY p.Product_name";

            return ExecuteQuery(query);
        }

        public DataTable GetProductDetails(string productName)
        {
            string query = @"
            SELECT
                pm.Material_name as 'Материал',
                pm.Quantity_of_material as 'Количество',
                m.Unit as 'Единица измерения',
                m.Price_per_unit as 'Цена за единицу',
                (pm.Quantity_of_material * m.Price_per_unit) as 'Стоимость материала'
            FROM Product_materials pm
            INNER JOIN Materials m ON pm.Material_name = m.Material_name
            WHERE pm.Product_name = @ProductName";

            SqlParameter[] parameters = {
                new SqlParameter("@ProductName", productName)
            };

            return ExecuteQuery(query, parameters);
        }

        // Методы для работы с поставщиками
        public DataTable GetSuppliers()
        {
            string query = "SELECT SupplierID, Name, INN, Phone, Email, Address, Rating FROM Suppliers ORDER BY Name";
            return ExecuteQuery(query);
        }

        // Метод для поиска продуктов
        public DataTable SearchProducts(string searchText)
        {
            string query = @"
            SELECT
                Article as 'Артикул',
                Product_name as 'Наименование',
                Product_type as 'Тип',
                Min_price as 'Минимальная цена',
                Roll_width as 'Ширина рулона'
            FROM Products
            WHERE Product_name LIKE @SearchText
               OR Product_type LIKE @SearchText
               OR Article LIKE @SearchText
            ORDER BY Product_name";

            SqlParameter[] parameters = {
                new SqlParameter("@SearchText", $"%{searchText}%")
            };

            return ExecuteQuery(query, parameters);
        }

        public object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                try
                {
                    connection.Open();
                    return command.ExecuteScalar();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Ошибка выполнения скалярного запроса: {ex.Message}");
                }
            }
        }
    }
}