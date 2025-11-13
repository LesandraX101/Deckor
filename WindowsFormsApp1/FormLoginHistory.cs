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
    public partial class FormLoginHistory : Form
    {
        DataTable historySource;
        public string ConnectionString = "Data Source=ADCLG1;Initial Catalog=СинявскаяАМ_УП;Integrated Security=True";

        public FormLoginHistory()
        {
            InitializeComponent();
        }

        private void FormLoginHistory_Load(object sender, EventArgs e)
        {
            LoadHistory();
            comboSort.SelectedIndex = 0;
        }

        private void LoadHistory()
        {
            string query = "SELECT UserLogin AS [Логин], Success AS [Успех], IPAddress AS [IP], AttemptTime AS [Время] FROM LoginHistory ORDER BY AttemptTime DESC";

            historySource = DataAccess.ExecuteQuery(query);
            dataGridHistory.DataSource = historySource;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void comboSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (historySource == null) return;

            string filter = "";
            string sort = "AttemptTime DESC";

            // --- Поиск по логину ---
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                filter += $"[Логин] LIKE '%{txtSearch.Text}%'";
            }

            // --- Сортировка ---
            switch (comboSort.SelectedIndex)
            {
                case 0:
                    sort = "Время ASC";
                    break;
                case 1:
                    sort = "Время DESC";
                    break;
                case 2:
                    filter = AddFilter(filter, "[Успех] = 1");
                    break;
                case 3:
                    filter = AddFilter(filter, "[Успех] = 0");
                    break;
            }

            DataView dv = historySource.DefaultView;
            dv.RowFilter = filter;
            dv.Sort = sort;

            dataGridHistory.DataSource = dv;
        }

        // Добавление условий с AND
        private string AddFilter(string existing, string add)
        {
            if (string.IsNullOrEmpty(existing))
                return add;
            else
                return existing + " AND " + add;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
