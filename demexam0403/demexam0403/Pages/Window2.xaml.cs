using demexam0403.Models;
using System;
using System.Collections.Generic;
using System.Data;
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

namespace demexam0403.Pages
{
    /// <summary>
    /// Логика взаимодействия для Window2.xaml
    /// </summary>
    public partial class Window2 : Window
    {
        List<Пользователь> users;
        List<Роль> roles;
        List<string> fields;
        Пользователь user;

        public Window2()
        {
            InitializeComponent();

            block_txt.Text = "Вы зашли как гость";

        }

        public Window2(Пользователь user)
        {
            InitializeComponent();

            block_txt.Text = user.Логин;
        }
    }
}
