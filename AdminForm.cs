using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;

namespace ShoeStoreApp
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
            LoadOrders();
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

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Функция добавления товара будет реализована позже", "В разработке");
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.CurrentRow != null)
            {
                string productId = dataGridViewProducts.CurrentRow.Cells["артикул"].Value.ToString();
                MessageBox.Show($"Редактирование товара: {productId}", "В разработке");
            }
            else
            {
                MessageBox.Show("Выберите товар для редактирования", "Ошибка");
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.CurrentRow != null)
            {
                string productId = dataGridViewProducts.CurrentRow.Cells["артикул"].Value.ToString();
                string productName = dataGridViewProducts.CurrentRow.Cells["наименование_товара"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить товар:\n{productName} ({productId})?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // ⚡ ИЗМЕНЕНО: Server=pract
                        using (MySqlConnection connection = new MySqlConnection("Server=127.0.0.1;Port=3306;Database=shoe_store;Uid=root;Pwd=root;"))
                        {
                            connection.Open();
                            string query = "DELETE FROM товары WHERE артикул = @артикул";

                            using (MySqlCommand command = new MySqlCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@артикул", productId);
                                command.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show("Товар успешно удален", "Успех");
                        LoadProducts(); // Обновляем таблицу
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления товара: " + ex.Message, "Ошибка");
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления", "Ошибка");
            }
        }

        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Функция добавления заказа будет реализована позже", "В разработке");
        }

        private void btnEditOrder_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.CurrentRow != null)
            {
                string orderId = dataGridViewOrders.CurrentRow.Cells["номер_заказа"].Value.ToString();
                MessageBox.Show($"Редактирование заказа: {orderId}", "В разработке");
            }
            else
            {
                MessageBox.Show("Выберите заказ для редактирования", "Ошибка");
            }
        }

        private void btnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.CurrentRow != null)
            {
                string orderId = dataGridViewOrders.CurrentRow.Cells["номер_заказа"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить заказ №{orderId}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // ⚡ ИЗМЕНЕНО: Server=pract
                        using (MySqlConnection connection = new MySqlConnection("Server=127.0.0.1;Port=3306;Database=shoe_store;Uid=root;Pwd=root;"))
                        {
                            connection.Open();
                            string query = "DELETE FROM заказы WHERE номер_заказа = @номер_заказа";

                            using (MySqlCommand command = new MySqlCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@номер_заказа", orderId);
                                command.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show("Заказ успешно удален", "Успех");
                        LoadOrders(); // Обновляем таблицу
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления заказа: " + ex.Message, "Ошибка");
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите заказ для удаления", "Ошибка");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}