using System.Windows;

namespace CustomerManagementSystem
{
    public partial class HomeWindow : Window
    {
        public HomeWindow()
        {
            InitializeComponent();
        }

        private void Customers_Click(object sender, RoutedEventArgs e)
        {
            // Open your main customer window
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();

            // Close this window
            this.Close();
        }
    }
}
