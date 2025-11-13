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
using System.Globalization;

namespace WindowsFormsApp1
{
    public partial class Form3 : Form
    {
        private string connectionString ="Data Source=ADCLG1;Initial Catalog=СинявскаяАМ_УП;Integrated Security=True";

        public Form3()
        {
            InitializeComponent();
            LoadProductsList();
            LoadProductTypes();
            LoadMaterialTypes();
        }

        // ========= ВКЛАДКА "СПИСОК МАТЕРИАЛОВ"  =========

        private void LoadProductsList()
        {
            try
            {
                comboProducts.Items.Clear();
                string query = "SELECT Product_name FROM Products";

                DataTable table = DataAccess.ExecuteQuery(query);

                foreach (DataRow row in table.Rows)
                    comboProducts.Items.Add(row["Product_name"].ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки продукции: " + ex.Message);
            }
        }

        // Загрузка материалов для выбранной продукции
        private void btnLoadMaterials_Click(object sender, EventArgs e)
        {
            if (comboProducts.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите продукцию!");
                return;
            }

            string product = comboProducts.Text;

            try
            {
                string query = @"
                    SELECT 
                        pm.Material_name AS [Материал],
                        pm.Quantity_of_material AS [Количество]
                    FROM Product_materials pm
                    WHERE pm.Products = @prod";

                SqlParameter[] p =
                {
                    new SqlParameter("@prod", product)
                };

                dgvMaterials.DataSource = DataAccess.ExecuteQuery(query, p);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки материалов: " + ex.Message);
            }
        }


        // =======  ВКЛАДКА "РАСЧЁТ МАТЕРИАЛОВ"  =====

        private void LoadProductTypes()
        {
            try
            {
                comboProductType.Items.Clear();
                string query = "SELECT Product_type FROM Product_type";

                DataTable table = DataAccess.ExecuteQuery(query);

                foreach (DataRow row in table.Rows)
                    comboProductType.Items.Add(row["Product_type"].ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки типов продукции: " + ex.Message);
            }
        }

        private void LoadMaterialTypes()
        {
            try
            {
                comboMaterialType.Items.Clear();
                string query = "SELECT Material_type FROM Material_type";

                DataTable table = DataAccess.ExecuteQuery(query);

                foreach (DataRow row in table.Rows)
                    comboMaterialType.Items.Add(row["Material_type"].ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки типов материала: " + ex.Message);
            }
        }

        // Главный расчёт
        private void btnCalc_Click(object sender, EventArgs e)
        {
            if (comboProductType.SelectedIndex == -1 ||
                comboMaterialType.SelectedIndex == -1)
            {
                lblResult.Text = "Выберите тип продукции и материала!";
                return;
            }

            // Загружаем коэффициенты
            double ratio = GetRatio(comboProductType.Text);
            double scrap = GetScrap(comboMaterialType.Text);

            if (ratio <= 0 || scrap < 0)
            {
                lblResult.Text = "Ошибка данных из базы!";
                return;
            }

            // Ввод данных
            int count = (int)numCount.Value;

            if (!double.TryParse(txtParam1.Text, out double p1) ||
                !double.TryParse(txtParam2.Text, out double p2) ||
                !double.TryParse(txtStock.Text, out double stock))
            {
                lblResult.Text = "Некорректный ввод параметров!";
                return;
            }

            // ---- ВЫЗОВ РАСЧЁТНОГО КЛАССА ----
            int result = MaterialCalculator.Calculate(
                ratio,      // коэффициент типа продукции
                scrap,      // процент брака
                count,      // количество продукции
                p1,         // параметр 1
                p2,         // параметр 2
                stock       // остаток на складе
            );

            if (result == -1)
            {
                lblResult.Text = "Ошибка входных данных!";
                return;
            }

            lblResult.Text = $"Необходимо закупить: {result}";
        }

        // Получение коэффициента типа продукции
        private double GetRatio(string productType)
        {
            try
            {
                string query = "SELECT Ratio FROM Product_type WHERE Product_type = @t";

                SqlParameter[] p =
                {
            new SqlParameter("@t", productType)
        };

                DataTable table = DataAccess.ExecuteQuery(query, p);

                if (table.Rows.Count == 0)
                    return -1;

                return Convert.ToDouble(table.Rows[0]["Ratio"]);
            }
            catch
            {
                return -1;
            }
        }


        // Получение процента брака материала
        private double GetScrap(string materialType)
        {
            try
            {
                string query = "SELECT Perc_scrap_of_material FROM Material_type WHERE Material_type = @m";

                SqlParameter[] p =
                {
            new SqlParameter("@m", materialType)
        };

                DataTable table = DataAccess.ExecuteQuery(query, p);

                if (table.Rows.Count == 0)
                    return -1;

                string value = table.Rows[0]["Perc_scrap_of_material"].ToString();

                // Может быть "0.20%" → убираем знак %
                value = value.Replace("%", "").Trim();

                return Convert.ToDouble(value) / 100.0;
            }
            catch
            {
                return -1;
            }
        }



        //// ======  МЕТОД РАСЧЁТА MATERIAL =======
        //private int CalculateMaterial(string productType,string materialType,int count,double param1,double param2,double stock)
        //{
        //    int result = MaterialCalculator.Calculate(ratio, scrap, count, p1, p2, stock);
        //}

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (this.Owner != null)
                this.Owner.Show();   // возвращаем Form2

            this.Close();
        }
    }
}
