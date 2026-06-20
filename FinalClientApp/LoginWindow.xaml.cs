using FinalDataLayerLibrary.Models;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System;
using System.Collections.Generic;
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

namespace FinalClientApp
{
    public partial class LoginWindow : Window
    {
        private readonly AppDbContext _context;

       
        public LoginWindow(AppDbContext context)
        {
            InitializeComponent();
            _context = context;
        }
        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string password = Password.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните все поля!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new AppDbContext())
            {
                FinalUser user = _context.User.FirstOrDefault(u => u.Login == login && u.Password == password);

                if (user is not null)
                {
                    Properties.Settings.Default.FullName = user.FullName;
                    Properties.Settings.Default.Role = user.Role;
                    Properties.Settings.Default.IsLogged = true;
                    Properties.Settings.Default.Save(); 

                   DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
