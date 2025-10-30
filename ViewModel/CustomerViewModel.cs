using CustomerManagementSystem.Data;
using CustomerManagementSystem.Model;
using CustomerManagementSystem.Service;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace CustomerManagementSystem.ViewModel
{
    public class CustomerViewModel : INotifyPropertyChanged
    {
        private readonly ICustomerService _customerService;
        private Customer _selectedCustomer;
        private string _searchText;

        public ObservableCollection<Customer> Customers { get; } = new ObservableCollection<Customer>();
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand RefreshCommand { get; }

        public Customer SelectedCustomer
        {
            get => _selectedCustomer;
            set { _selectedCustomer = value; OnPropertyChanged(); }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();

                if (string.IsNullOrWhiteSpace(_searchText))
                    LoadCustomers(); // auto reload when search cleared
            }
        }


        // Parameterless constructor for XAML
        public CustomerViewModel() : this(new CustomerService(new Repository(new AppDbContext())))
        {
        }

        
        public CustomerViewModel(ICustomerService customerService)
        {
            _customerService = customerService;

            AddCommand = new RelayCommand(_ => NavigateToAddCustomer());
            EditCommand = new RelayCommand(_ => NavigateToEditCustomer(), _ => SelectedCustomer != null);
            DeleteCommand = new RelayCommand(_ => DeleteCustomer(), _ => SelectedCustomer != null);
            SearchCommand = new RelayCommand(_ => SearchCustomers());
            RefreshCommand = new RelayCommand(_ => LoadCustomers());

            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                Customers.Clear();
                var customers = _customerService.GetAllCustomers();
                foreach (var customer in customers)
                {
                    Customers.Add(customer);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading customers: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NavigateToAddCustomer()
        {
            var addWindow = new AddEditCustomerWindow();
            addWindow.ShowDialog();
            LoadCustomers();
           
        }

        private void NavigateToEditCustomer()
        {
            if (SelectedCustomer == null) return;

            var editWindow = new AddEditCustomerWindow(SelectedCustomer);
            if (editWindow.ShowDialog() == true)
            {
                LoadCustomers();
            }
        }

        private void DeleteCustomer()
        {
            if (SelectedCustomer == null) return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete customer '{SelectedCustomer.Name}'?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _customerService.DeleteCustomer(SelectedCustomer.Id);
                    LoadCustomers();
                  
                    MessageBox.Show("Customer deleted successfully!", "Success",
                          MessageBoxButton.OK, MessageBoxImage.Information);

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting customer: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SearchCustomers()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                {
                    LoadCustomers();
                    return;
                }

                Customers.Clear();
                var results = _customerService.SearchCustomers(SearchText);

                if (results.Count == 0)
                {
                    MessageBox.Show("No customers found.", "Search",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    SearchText = string.Empty; 
                    LoadCustomers();
                    return;
                }

                foreach (var customer in results)
                {
                    Customers.Add(customer);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching customers: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

           

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}