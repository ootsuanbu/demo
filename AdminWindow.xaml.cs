using DemoExam.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DemoExam
{
    /// <summary>
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName = "usersList")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public IEnumerable<User> usersList { get; set; }
        public AdminWindow()
        {
            InitializeComponent();
            usersList = Globals.dataProvider.getAllUsers();
            DataContext = this;
        }

        private void editUserButton_Click(object sender, RoutedEventArgs e)
        {
            int userID = Convert.ToInt16((sender as Button).Tag);
            User? user = usersList.ToList().Find(u => u.ID == userID);
            if (user != null)
            {
                var editWindow = new EditWindow(user);
                bool? resultEdit = editWindow.ShowDialog();
                if (resultEdit == true)
                {
                    usersList = Globals.dataProvider.getAllUsers();
                    OnPropertyChanged();
                }
            }
        }

        private void addUserButton_Click(object sender, RoutedEventArgs e)
        {
            var user = new User();
            var editWindow = new EditWindow(user);
            bool? resultEdit = editWindow.ShowDialog();
            if (resultEdit == true)
            {
                usersList = Globals.dataProvider.getAllUsers();
                OnPropertyChanged();
            }
        }
    }
}
