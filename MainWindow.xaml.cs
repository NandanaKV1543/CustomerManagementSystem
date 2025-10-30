using CustomerManagementSystem.Data;
using CustomerManagementSystem.Service;
using CustomerManagementSystem.ViewModel;
using System.Windows;
using System.Windows.Controls;

namespace CustomerManagementSystem
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Dependency Injection setup
            var dbContext = new AppDbContext();
            var repository = new Repository(dbContext);
            var customerService = new CustomerService(repository);

            DataContext = new CustomerViewModel(customerService);
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
       
        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Customer Management System\nVersion 1.0\n\nA simple application to manage customer records with full CRUD operations.",
                "About",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}