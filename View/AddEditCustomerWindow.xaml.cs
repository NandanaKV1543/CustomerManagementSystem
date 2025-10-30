using CustomerManagementSystem.Data;
using CustomerManagementSystem.Model;
using CustomerManagementSystem.Service;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace CustomerManagementSystem
{
    public partial class AddEditCustomerWindow : Window, INotifyPropertyChanged
    {
        private readonly ICustomerService _customerService;

        private Customer _currentCustomer;
        public Customer CurrentCustomer
        {
            get => _currentCustomer;
            set
            {
                _currentCustomer = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(WindowTitle)); // Notify when title changes
            }
        }

        public string WindowTitle => CurrentCustomer?.Id > 0 ? "Edit Customer" : "Add New Customer";

        public AddEditCustomerWindow(Customer customer = null)
        {
            InitializeComponent();

            // Initialize services
            var dbContext = new AppDbContext();
            var repository = new Repository(dbContext);
            _customerService = new CustomerService(repository);

            // Set current customer (new or existing)
            CurrentCustomer = customer ?? new Customer();
            DataContext = this;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CurrentCustomer.Id > 0)
                {
                    _customerService.UpdateCustomer(CurrentCustomer);
                    MessageBox.Show("Customer updated successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _customerService.AddCustomer(CurrentCustomer);
                    MessageBox.Show("Customer added successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                DialogResult = true;
                Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message, "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}