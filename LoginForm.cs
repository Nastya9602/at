using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ShoeStoreApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Проверка подключения к БД при загрузке формы
            if (!TestDatabaseConnection())
            {
                lblError.Text = "Ошибка подключения к базе данных!";
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Заполните все поля!";
                return;
            }

            string userRole = CheckCredentials(login, password);

            if (userRole != null)
            {
                MessageBox.Show($"Успешный вход! Роль: {userRole}", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                OpenUserForm(userRole);
            }
            else
            {
                lblError.Text = "Неверный логин или пароль!";
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            // Открываем форму для гостя
            OpenUserForm("Гость");
        }

        private string CheckCredentials(string login, string password)
        {
            try
            {
                // ⚡ ИЗМЕНЕНО: Server=pract
                using (MySqlConnection connection = new MySqlConnection("Server=127.0.0.1;Port=3306;Database=shoe_store;Uid=root;Pwd=root;"))
                {
                    connection.Open();
                    string query = "SELECT роль_сотрудника FROM пользователи WHERE логин = @login AND пароль = @password";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", login);
                        command.Parameters.AddWithValue("@password", password);

                        object result = command.ExecuteScalar();
                        return result?.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Ошибка базы данных: " + ex.Message;
                return null;
            }
        }

        private void OpenUserForm(string role)
        {
            Form userForm = null;

            switch (role)
            {
                case "Гость":
                    userForm = new GuestForm();
                    break;
                case "Авторизированный клиент":
                    userForm = new ClientForm();
                    break;
                case "Менеджер":
                    userForm = new ManagerForm();
                    break;
                case "Администратор":
                    userForm = new AdminForm();
                    break;
                default:
                    MessageBox.Show("Неизвестная роль пользователя");
                    return;
            }

            if (userForm != null)
            {
                userForm.Show();
                this.Hide();

                // Обработка закрытия формы пользователя
                userForm.FormClosed += (s, args) => {
                    this.Show();
                    this.txtLogin.Text = "";
                    this.txtPassword.Text = "";
                    this.lblError.Text = "";
                };
            }
        }

        private bool TestDatabaseConnection()
        {
            try
            {
                // ⚡ ИЗМЕНЕНО: Server=pract
                using (MySqlConnection connection = new MySqlConnection("Server=127.0.0.1;Port=3306;Database=shoe_store;Uid=root;Pwd=root;"))
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}