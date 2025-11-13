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

namespace WindowsFormsApp1
{
    public partial class FormProductEdit : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=СинявскаяАМ_УП;Integrated Security=True";

        public FormProductEdit()
        {
            InitializeComponent();
            LoadProductTypes();
            LoadProducts();
        }

        private void FormProductEdit_Load(object sender, EventArgs e)
        {
            this.Text = "Управление товарами";
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void LoadProductTypes()
        {
            try
            {
                comboType.Items.Clear();
                string query = "SELECT Product_type FROM Product_type";
                DataTable table = DataAccess.ExecuteQuery(query);

                foreach (DataRow row in table.Rows)
                    comboType.Items.Add(row["Product_type"].ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки типов продукции: " + ex.Message);
            }
        }

        private void LoadProducts()
        {
            try
            {
                string query = @"
                    SELECT Product_type AS [Тип],
                           Product_name AS [Наименование],
                           Article AS [Артикул],
                           Min_price AS [Минимальная цена],
                           Roll_width AS [Ширина]
                    FROM Products";

                DataTable table = DataAccess.ExecuteQuery(query);
                dataGridProducts.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void ClearInputs()
        {
            comboType.SelectedIndex = -1;
            txtName.Clear();
            txtArticle.Clear();
            numPrice.Value = 0;
            numWidth.Value = 0;
        }

        // ===== ДОБАВЛЕНИЕ =====
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboType.SelectedIndex == -1 || txtName.Text.Trim() == "" || txtArticle.Text.Trim() == "")
                {
                    MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = @"INSERT INTO Products 
                    (Product_type, Product_name, Article, Min_price, Roll_width)
                    VALUES (@t, @n, @a, @p, @w)";
                SqlParameter[] parameters =
                {
                    new SqlParameter("@t", comboType.Text),
                    new SqlParameter("@n", txtName.Text.Trim()),
                    new SqlParameter("@a", Convert.ToInt32(txtArticle.Text)),
                    new SqlParameter("@p", Convert.ToDouble(numPrice.Value)),
                    new SqlParameter("@w", Convert.ToDouble(numWidth.Value))
                };
                DataAccess.ExecuteNonQuery(query, parameters);

                MessageBox.Show("Товар успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
                ClearInputs();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // нарушение уникального ключа
                    MessageBox.Show("Такой товар уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
        }

        // ===== РЕДАКТИРОВАНИЕ =====
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridProducts.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку для редактирования!");
                return;
            }

            try
            {
                string oldName = dataGridProducts.CurrentRow.Cells["Наименование"].Value.ToString();

                string query = @"UPDATE Products 
                 SET Product_type=@t, Product_name=@newName, Article=@a, Min_price=@p, Roll_width=@w
                 WHERE Product_name=@oldName";


                SqlParameter[] parameters =
                {
                    new SqlParameter("@t", comboType.Text),
                    new SqlParameter("@newName", txtName.Text.Trim()),
                    new SqlParameter("@a", Convert.ToInt32(txtArticle.Text)),
                    new SqlParameter("@p", Convert.ToDouble(numPrice.Value)),
                    new SqlParameter("@w", Convert.ToDouble(numWidth.Value)),
                    new SqlParameter("@oldName", oldName)
                };

                DataAccess.ExecuteNonQuery(query, parameters);

                MessageBox.Show("Данные успешно обновлены!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка редактирования: " + ex.Message);
            }
        }


        // ===== УДАЛЕНИЕ =====
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridProducts.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар для удаления!");
                return;
            }

            string name = dataGridProducts.CurrentRow.Cells["Наименование"].Value.ToString();

            if (MessageBox.Show($"Удалить товар \"{name}\"?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM Products WHERE Product_name=@name";
                    SqlParameter[] parameters = { new SqlParameter("@name", name) };
                    DataAccess.ExecuteNonQuery(query, parameters);
                    LoadProducts();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message);
                }
            }
        }

        private void dataGridProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridProducts.Rows.Count > 0)
            {
                DataGridViewRow row = dataGridProducts.Rows[e.RowIndex];
                comboType.Text = row.Cells["Тип"].Value.ToString();
                txtName.Text = row.Cells["Наименование"].Value.ToString();
                txtArticle.Text = row.Cells["Артикул"].Value.ToString();
                numPrice.Value = Convert.ToDecimal(row.Cells["Минимальная цена"].Value);
                numWidth.Value = Convert.ToDecimal(row.Cells["Ширина"].Value);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
