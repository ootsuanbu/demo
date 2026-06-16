using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DemoExam.Models;

namespace DemoExam
{
    /// <summary>
    /// Логика взаимодействия для EditWindow.xaml
    /// </summary>
    public partial class EditWindow : Window
    {
        public User? currentUser { get; set; }
        public EditWindow(User user)
        {
            currentUser = user;
            InitializeComponent();
            DataContext = this;
        }

        private void confirmButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(currentUser.Name))
                {
                    throw new Exception("Не установлено имя пользователя!");
                }
                else if (string.IsNullOrEmpty(currentUser.Login))
                {
                    throw new Exception("Не установлен логин пользователя!");
                }
                else if (string.IsNullOrEmpty(currentUser.Login))
                {
                    throw new Exception("Не установлен логин пользователя!");
                }

                if (currentUser.ID == 0)
                {
                    Globals.dataProvider.addUser(currentUser);
                    DialogResult = true;
                    this.Close();
                } else
                {
                    Globals.dataProvider.updateUser(currentUser);
                    DialogResult = true;
                    this.Close();
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
