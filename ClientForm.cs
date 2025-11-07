using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;

namespace ShoeStoreApp
{
    public partial class ClientForm : Form
    {
        public ClientForm()
        {
            InitializeComponent();
        }

        private void ClientForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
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

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}