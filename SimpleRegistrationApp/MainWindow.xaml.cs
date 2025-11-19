using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace SimpleRegistrationApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }


        private void NumberOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextNumeric(e.Text);
        }

        private bool IsTextNumeric(string text)
        {

            return Regex.IsMatch(text, "^[0-9]+$");
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string ageText = AgeTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Пожалуйста, введите имя.", "Ошибка");
                return;
            }

            if (!int.TryParse(ageText, out int age))
            {
                MessageBox.Show("Возраст должен быть числом.", "Ошибка");
                return;
            }
            if (age < 1 || age > 120)
            {
                MessageBox.Show("Возраст должен быть от 1 до 120.", "Ошибка");
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Пароль должен быть не короче 6 символов.", "Ошибка");
                return;
            }

            MessageBox.Show("Регистрация успешна!", "Успех");
        }
    }
}