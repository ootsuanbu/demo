using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DemoExam.Models;

namespace DemoExam
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Image draggingImage;
        private Vector relativeMousePos;
        private Image[] captchaImages = new Image[4];
        private int imageWidth = 150;
        public MainWindow()
        {
            InitializeComponent();
            Globals.dataProvider = new Helpers.DataProvider();
            var random = new Random();
            for (int i = 0; i < 4; i++)
            {
                var img = new Image();
                img.Source = new BitmapImage(new Uri($"/images/{i + 1}.png", UriKind.Relative));
                img.Width = imageWidth;
                img.MouseLeftButtonDown += Image_MouseLeftButtonDown;
                Canvas.SetTop(img, random.Next(0, imageWidth));
                Canvas.SetLeft(img, random.Next(0, imageWidth));
                DragArena.Children.Add(img);
                captchaImages[i] = img;
            }
        }

        private void loginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                failLabel.Visibility = Visibility.Collapsed;
                if (string.IsNullOrEmpty(loginInput.Text))
                {
                    throw new Exception("Вы не указали логин!");
                }
                User? user = Globals.dataProvider.getUserByLogin(loginInput.Text);
                if (user == null)
                {
                    throw new Exception("Юзер с таким логином не найден!");
                }
                if (user.Blocked == 1)
                {
                    throw new Exception("Пользователь заблокирован!");
                }
                
                if (user.Password != passwordInput.Password)
                {
                    Globals.dataProvider.udateUserFailLoginsCounter(user.ID, user.FailedLoginsCounter + 1);
                    throw new Exception("Неверный пароль!");
                }

                if (user.IsAdmin != 1)
                {
                    throw new Exception("Функционал только для администраторов!");
                }

                var adminWindow = new AdminWindow();
                adminWindow.Show();
                this.Close();
            }
            catch(System.Exception ex)
            {
                failLabel.Content = ex.Message;
                failLabel.Visibility = Visibility.Visible;
            }

        }

        private void Image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.Source is Image img)
            {
                draggingImage = img;
                relativeMousePos = (Vector)e.GetPosition(img);

                draggingImage.MouseMove += OnMouseMove;
                draggingImage.MouseUp += OnMouseUp;
                draggingImage.LostMouseCapture += OnLostMouseCapture;
            }
        }

        private void UpdatePosition(MouseEventArgs e)
        {
            var point = e.GetPosition(DragArena);
            var newPos = point - relativeMousePos;
            Canvas.SetTop(draggingImage, newPos.Y);
            Canvas.SetLeft(draggingImage, newPos.X);
        }

        private void FinishDrag(object sender, MouseEventArgs e)
        {
            draggingImage.MouseMove -= OnMouseMove;
            draggingImage.MouseUp -= OnMouseUp;
            draggingImage.LostMouseCapture -= OnLostMouseCapture;
            UpdatePosition(e);
        }

        private void OnMouseMove(object sender, MouseEventArgs e) => UpdatePosition(e);
        private void OnLostMouseCapture(object sender, MouseEventArgs e) => FinishDrag(sender, e);
        private void OnMouseUp(object sender, MouseEventArgs e)
        {
            FinishDrag(sender, e);
            Mouse.Capture(null);
        }
    }
}