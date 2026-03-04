using demexam0403.Classes;
using demexam0403.Models;
using demexam0403.Pages;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace demexam0403
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            var users = DB.db.Пользователь.ToList(); // Пример обращения к данным
            string login = txt_login.Text.Trim();
            string pass = txt_password.Text.Trim();
            bool foundUser = false;

            if (login == "" && pass == "")
            {
                MessageBox.Show("Введите логин и пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            }


            foreach (var user in users)
            {
                if (user.Логин == login && user.Пароль == pass)
                {
                    MessageBox.Show("Bcё OK!", "Идем далее", MessageBoxButton.OK, MessageBoxImage.Information);
                    foundUser = true;

                    Window2 win = new Window2(user);
                    win.Show();
                    Close();
                    break; // Выход из цикла, если нашли подходящего пользователя
                }
            }
            if (!foundUser)
            {
                MessageBox.Show("Неправильный логин или пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void txt_login_GotFocus(object sender, RoutedEventArgs e)
        {
            txt_login.Clear();
        }

        private void txt_password_GotFocus(object sender, RoutedEventArgs e)
        {
            txt_password.Clear();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Window2 win = new Window2();
            win.Show();
            Close();
        }
    }
}
