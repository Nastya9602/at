using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;

namespace ShoeStoreApp
{
    public partial class ManagerForm : Form
    {
        public ManagerForm()
        {
            InitializeComponent();
        }

        private void ManagerForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
            LoadOrders();
            LoadSupplierFilter();
        }

        private void LoadProducts()
        {
            try
            {
                // ⚡ ИЗМЕНЕНО: Server=pract
                using (MySqlConnection connection = new MySqlConnection("Server=127.0.0.1;Port=3306;Database=shoe_store;Uid=root;Pwd=root;"))
                {
                    connection.Open();
                    string query = @"SELECT 
                                    артикул, 
                                    наименование_товара, 
                                    категория_товара,
                                    описание_товара,
                                    производитель,
                                    поставщик,
                                    цена,
                                    единица_измерения,
                                    колво_на_складе,
                                    действующая_скидка,
                                    фото
                                    FROM товары";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridViewProducts.DataSource = dataTable;
                    dataGridViewProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message);
            }
        }

        private void LoadOrders()
        {
            try
            {
                // ⚡ ИЗМЕНЕНО: Server=pract
                using (MySqlConnection connection = new MySqlConnection("Server=127.0.0.1;Port=3306;Database=shoe_store;Uid=root;Pwd=root;"))
                {
                    connection.Open();
                    string query = @"SELECT 
                                    номер_заказа,
                                    артикул_заказа,
                                    дата_заказа,
                                    дата_доставки,
                                    адрес_пункта_выдачи,
                                    фио_авторизированного_клиента,
                                    код_для_получения,
                                    статус_заказа
                                    FROM заказы";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridViewOrders.DataSource = dataTable;
                    dataGridViewOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов: " + ex.Message);
            }
        }

        private void LoadSupplierFilter()
        {
            try
            {
                // ⚡ ИЗМЕНЕНО: Server=pract
                using (MySqlConnection connection = new MySqlConnection("Server=127.0.0.1;Port=3306;Database=shoe_store;Uid=root;Pwd=root;"))
                {
                    connection.Open();
                    string query = "SELECT DISTINCT поставщик FROM товары";

                    MySqlCommand command = new MySqlCommand(query, connection);
                    MySqlDataReader reader = command.ExecuteReader();

                    cmbSupplierFilter.Items.Clear();
                    cmbSupplierFilter.Items.Add("Все поставщики");

                    while (reader.Read())
                    {
                        cmbSupplierFilter.Items.Add(reader["поставщик"].ToString());
                    }

                    cmbSupplierFilter.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки фильтра: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchProducts();
        }

        private void SearchProducts()
        {
            try
            {
                string searchText = txtSearch.Text.Trim();
                string supplierFilter = cmbSupplierFilter.SelectedItem?.ToString();

                // ⚡ ИЗМЕНЕНО: Server=pract
                using (MySqlConnection connection = new MySqlConnection("Server=127.0.0.1;Port=3306;Database=shoe_store;Uid=root;Pwd=root;"))
                {
                    connection.Open();

                    string query = @"SELECT 
                                    артикул, 
                                    наименование_товара, 
                                    категория_товара,
                                    описание_товара,
                                    производитель,
                                    поставщик,
                                    цена,
                                    единица_измерения,
                                    количество_на_складе,
                                    действующая_скидка,
                                    фото
                                    FROM товары 
                                    WHERE 1=1";

                    if (!string.IsNullOrEmpty(searchText))
                    {
                        query += @" AND (наименование_товара LIKE @search 
                                  OR категория_товара LIKE @search 
                                  OR описание_товара LIKE @search 
                                  OR производитель LIKE @search)";
                    }

                    if (supplierFilter != "Все поставщики" && !string.IsNullOrEmpty(supplierFilter))
                    {
                        query += " AND поставщик = @supplier";
                    }

                    MySqlCommand command = new MySqlCommand(query, connection);

                    if (!string.IsNullOrEmpty(searchText))
                    {
                        command.Parameters.AddWithValue("@search", "%" + searchText + "%");
                    }

                    if (supplierFilter != "Все поставщики" && !string.IsNullOrEmpty(supplierFilter))
                    {
                        command.Parameters.AddWithValue("@supplier", supplierFilter);
                    }

                    MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridViewProducts.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}