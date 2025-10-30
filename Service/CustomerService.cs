using CustomerManagementSystem.Data;
using CustomerManagementSystem.Model;
using System;
using System.Collections.Generic;

namespace CustomerManagementSystem.Service
{
    public interface ICustomerService
    {
        List<Customer> GetAllCustomers();
        void AddCustomer(Customer customer);
        void UpdateCustomer(Customer customer);
        void DeleteCustomer(int id);
        List<Customer> SearchCustomers(string term);
    }

    public class CustomerService : ICustomerService
    {
        private readonly IRepository _repository;

        public CustomerService(IRepository repository)
        {
            _repository = repository;
        }

        public List<Customer> GetAllCustomers() => _repository.GetCustomers();

        public void AddCustomer(Customer customer)
        {
            Validator.ValidateCustomer(customer);
            _repository.AddCustomer(customer);
        }

        public void UpdateCustomer(Customer customer)
        {
            if (customer.Id <= 0)
                throw new ArgumentException("Customer must have a valid Id to update.");

            Validator.ValidateCustomer(customer);
            _repository.UpdateCustomer(customer);
        }

        public void DeleteCustomer(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid customer id.");

            _repository.DeleteCustomer(id);
        }

        public List<Customer> SearchCustomers(string term) =>
            _repository.SearchCustomers(term ?? string.Empty);
    }
}