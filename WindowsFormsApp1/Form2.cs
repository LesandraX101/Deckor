using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Net.Mime.MediaTypeNames;


namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        private string currentUser;
        private string currentRole;
        private Form1 loginForm;
        private Panel selectedCard; // выделенная карточка
        private string selectedArticle; // артикул выбранного продукта
        private DataTable productTable; // данные о товарах, для сортировки и фильтрации
        public string ConnectionString = "Data Source=ADCLG1;Initial Catalog=СинявскаяАМ_УП;Integrated Security=True";

        public Form2(string username, string role, bool guest, Form1 loginFormRef)
        {
            InitializeComponent();
            currentUser = username;
            currentRole = role;
            loginForm = loginFormRef;
            SetupForm();

            this.Shown += (s, e) => LoadProducts();
        }

        private void SetupForm()
        {
            this.Text = "Каталог продукции — Наш Декор";
            userInfoLabel.Text = $"Пользователь: {currentUser} ({currentRole})";
            manageButton.Visible = (currentRole == "Администратор" || currentRole == "Менеджер");
            button1.Visible = (currentRole == "Администратор");



            // Только админ может управлять товарами
            if (currentRole == "Администратор")
            {
                Button manageButton = new Button();
                manageButton.Text = "Управление товарами";
                manageButton.Size = new Size(200, 40);
                manageButton.Location = new Point(20, 20);
                manageButton.BackColor = Color.FromArgb(200, 240, 200);
                manageButton.FlatStyle = FlatStyle.Popup;
                manageButton.Click += (s, e) =>
                {
                    FormProductEdit editor = new FormProductEdit();
                    editor.ShowDialog();
                    LoadProducts(); // после закрытия обновляем список
                };
                this.Controls.Add(manageButton);
            }

            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.WrapContents = false;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Padding = new Padding(20, 70, 20, 10); // отступ сверху под кнопку
            flowLayoutPanel1.BackColor = Color.WhiteSmoke;

            sortComboBox.SelectedIndexChanged += (s, e) => ApplySorting();
            searchTextBox.TextChanged += (s, e) => ApplySearchAndSort();

        }

        // ===== ЗАГРУЗКА ДАННЫХ И ФОРМИРОВАНИЕ КАРТОЧЕК =====
        private void LoadProducts()
        {
            flowLayoutPanel1.Controls.Clear();
            selectedCard = null;
            selectedArticle = null;

            try
            {
                string query = @"
            SELECT 
                p.Product_type AS [Тип],
                p.Product_name AS [Наименование],
                p.Article AS [Артикул],
                p.Min_price AS [Стоимость],
                p.Roll_width AS [Ширина],
                s.Name AS [Поставщик]
            FROM Products p
            LEFT JOIN Suppliers s ON s.SupplierID = (
                SELECT TOP 1 SupplierID FROM Deliveries d WHERE d.Наименование_материала = p.Product_name
            )";

                productTable = DataAccess.ExecuteQuery(query);
                ApplySorting(); // сразу показать с учётом выбранного варианта сортировки
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }


        // ===== СОЗДАНИЕ КАРТОЧКИ =====
        private Panel CreateProductCard(DataRow row)
        {
            Panel panel = new Panel();
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Width = 900;
            panel.Height = 120;
            panel.BackColor = Color.White;
            panel.Padding = new Padding(10);
            panel.Margin = new Padding(0, 0, 0, 10);
            panel.Tag = row["Артикул"].ToString();

            Label header = new Label();
            header.Text = $"{row["Тип"]} | {row["Наименование"]}";
            header.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            header.ForeColor = Color.FromArgb(0, 90, 0);
            header.AutoSize = false;
            header.TextAlign = ContentAlignment.MiddleLeft;
            header.Location = new Point(10, 5);
            header.Size = new Size(panel.Width - 200, 25);

            Label price = new Label();
            object val = row["Стоимость"];
            string textPrice = (val == DBNull.Value) ? "— ₽" : $"{Convert.ToDecimal(val):N2} ₽";
            price.Text = textPrice;
            price.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            price.ForeColor = Color.FromArgb(0, 120, 0);
            price.TextAlign = ContentAlignment.MiddleRight;
            price.Location = new Point(panel.Width - 160, 5);
            price.Size = new Size(130, 25);

            Label info = new Label();
            info.Text =
                $"Артикул: {row["Артикул"]}\n" +
                $"Минимальная стоимость для партнёра (₽): {row["Стоимость"]}\n" +
                $"Ширина (м): {row["Ширина"]}\n" +
                $"Поставщик: {row["Поставщик"]}";
            info.Font = new Font("Segoe UI", 9);
            info.ForeColor = Color.Black;
            info.Location = new Point(10, 35);
            info.Size = new Size(panel.Width - 40, 70);

            panel.Controls.Add(header);
            panel.Controls.Add(price);
            panel.Controls.Add(info);

            // 👉 Добавляем обработчики кликов на саму панель и все вложенные элементы
            panel.Click += (s, e) => SelectCard(panel);
            foreach (Control ctrl in panel.Controls)
                ctrl.Click += (s, e) => SelectCard(panel);

            return panel;
        }

        // ===== ВЫДЕЛЕНИЕ КАРТОЧКИ =====
        private void SelectCard(Panel card)
        {
            // Сбрасываем выделение с предыдущей карточки
            if (selectedCard != null)
                selectedCard.BackColor = Color.White;

            // Новая выделенная карточка
            selectedCard = card;
            selectedArticle = card.Tag.ToString();

            // Подсветка (светло-зелёный)
            card.BackColor = Color.FromArgb(230, 255, 230);
        }

        // ===== ДОБАВЛЕНИЕ =====
        //private void addButton_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        string name = Microsoft.VisualBasic.Interaction.InputBox("Введите название продукции:");
        //        if (string.IsNullOrWhiteSpace(name)) return;

        //        string type = Microsoft.VisualBasic.Interaction.InputBox("Введите тип продукции:");
        //        string article = Microsoft.VisualBasic.Interaction.InputBox("Введите артикул:");
        //        decimal price = Convert.ToDecimal(Microsoft.VisualBasic.Interaction.InputBox("Введите минимальную цену:"));
        //        decimal width = Convert.ToDecimal(Microsoft.VisualBasic.Interaction.InputBox("Введите ширину рулона:"));

        //        string query = "INSERT INTO Products (Product_name, Product_type, Article, Min_price, Roll_width) VALUES (@n,@t,@a,@p,@w)";
        //        SqlParameter[] parameters =
        //        {
        //            new SqlParameter("@n", name),
        //            new SqlParameter("@t", type),
        //            new SqlParameter("@a", article),
        //            new SqlParameter("@p", price),
        //            new SqlParameter("@w", width)
        //        };
        //        DataAccess.ExecuteNonQuery(query, parameters);
        //        LoadProducts();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Ошибка добавления: " + ex.Message);
        //    }
        //}

        // ===== РЕДАКТИРОВАНИЕ =====
        //private void editButton_Click(object sender, EventArgs e)
        //{
        //    if (selectedArticle == null)
        //    {
        //        MessageBox.Show("Выберите карточку для редактирования!");
        //        return;
        //    }

        //    string newName = Microsoft.VisualBasic.Interaction.InputBox("Введите новое название:");
        //    if (string.IsNullOrWhiteSpace(newName)) return;

        //    try
        //    {
        //        string query = "UPDATE Products SET Product_name=@name WHERE Article=@a";
        //        SqlParameter[] parameters =
        //        {
        //            new SqlParameter("@name", newName),
        //            new SqlParameter("@a", selectedArticle)
        //        };
        //        DataAccess.ExecuteNonQuery(query, parameters);
        //        LoadProducts();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Ошибка редактирования: " + ex.Message);
        //    }
        //}

        //// ===== УДАЛЕНИЕ =====
        //private void deleteButton_Click(object sender, EventArgs e)
        //{
        //    if (selectedArticle == null)
        //    {
        //        MessageBox.Show("Выберите карточку для удаления!");
        //        return;
        //    }

        //    if (MessageBox.Show("Удалить выбранную продукцию?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
        //    {
        //        try
        //        {
        //            string query = "DELETE FROM Products WHERE Article=@a";
        //            SqlParameter[] parameters = { new SqlParameter("@a", selectedArticle) };
        //            DataAccess.ExecuteNonQuery(query, parameters);
        //            LoadProducts();
        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show("Ошибка удаления: " + ex.Message);
        //        }
        //    }
        //}
        // ===== СОРТИРОВКА ====

        private void ApplySorting()
        {
            if (productTable == null || productTable.Rows.Count == 0)
                return;

            string sortOption = sortComboBox.SelectedItem?.ToString();

            IEnumerable<DataRow> rows = productTable.AsEnumerable();

            switch (sortOption)
            {
                case "Название (А-Я)":
                    rows = rows.OrderBy(r => r["Наименование"].ToString());
                    break;
                case "Название (Я-А)":
                    rows = rows.OrderByDescending(r => r["Наименование"].ToString());
                    break;
                case "Цена ↑":
                    rows = rows.OrderBy(r => r["Стоимость"] == DBNull.Value ? 0 : Convert.ToDecimal(r["Стоимость"]));
                    break;
                case "Цена ↓":
                    rows = rows.OrderByDescending(r => r["Стоимость"] == DBNull.Value ? 0 : Convert.ToDecimal(r["Стоимость"]));
                    break;
            }

            flowLayoutPanel1.Controls.Clear();

            foreach (DataRow row in rows)
            {
                Panel rowPanel = CreateProductCard(row);
                flowLayoutPanel1.Controls.Add(rowPanel);
            }
        }

        // ==== ПОИСК =====
        private void ApplySearchAndSort()
        {
            if (productTable == null || productTable.Rows.Count == 0)
                return;

            string searchText = searchTextBox.Text.Trim().ToLower();
            string sortOption = sortComboBox.SelectedItem?.ToString();

            // Фильтрация
            IEnumerable<DataRow> rows = productTable.AsEnumerable()
                .Where(r =>
                    r["Наименование"].ToString().ToLower().Contains(searchText) ||
                    r["Тип"].ToString().ToLower().Contains(searchText) ||
                    r["Артикул"].ToString().ToLower().Contains(searchText) ||
                    r["Поставщик"].ToString().ToLower().Contains(searchText)
                );

            // Сортировка
            switch (sortOption)
            {
                case "Название (А-Я)":
                    rows = rows.OrderBy(r => r["Наименование"].ToString());
                    break;
                case "Название (Я-А)":
                    rows = rows.OrderByDescending(r => r["Наименование"].ToString());
                    break;
                case "Цена ↑":
                    rows = rows.OrderBy(r => r["Стоимость"] == DBNull.Value ? 0 : Convert.ToDecimal(r["Стоимость"]));
                    break;
                case "Цена ↓":
                    rows = rows.OrderByDescending(r => r["Стоимость"] == DBNull.Value ? 0 : Convert.ToDecimal(r["Стоимость"]));
                    break;
            }
            // Отображаем карточки
            flowLayoutPanel1.Controls.Clear();
            foreach (DataRow row in rows)
                flowLayoutPanel1.Controls.Add(CreateProductCard(row));
        }




        // ===== ВЫХОД =====
        private void logoutButton_Click(object sender, EventArgs e)
        {
            this.Close();
            loginForm.Show();
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Close();
            loginForm.Show();
        }

        private void manageButton_Click(object sender, EventArgs e)
        {
            FormProductEdit form = new FormProductEdit();
            form.ShowDialog(); // показываем как модальное окно, чтобы нельзя было кликать по Form2
            LoadProducts();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3();
            f3.Owner = this;   // чтобы можно было вернуться назад
            f3.Show();
            this.Hide();
        }

        private void btnLoginHistory_Click(object sender, EventArgs e)
        {
            new FormLoginHistory().ShowDialog();
        }
    }
}

