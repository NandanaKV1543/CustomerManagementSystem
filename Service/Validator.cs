using System;
using System.Linq;
using CustomerManagementSystem.Model;

namespace CustomerManagementSystem.Service
{
    public static class Validator
    {
        public static void ValidateCustomer(Customer customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }

           
            if (string.IsNullOrWhiteSpace(customer.Name))
            {
                throw new ArgumentException("Name is required");
            }
            if (customer.Name.Length > 100)
            {
                throw new ArgumentException("Name cannot exceed 100 characters.");
            }

            if (string.IsNullOrWhiteSpace(customer.Email))
            {
                throw new ArgumentException("Email is required.");
            }
            if (customer.Email.Length > 100)
            {
                throw new ArgumentException("Email cannot exceed 100 characters."); 
            }
            if (!customer.Email.Contains("@") || !customer.Email.Contains("."))
            {
                throw new ArgumentException("Email must contain @ and a domain.");
            }

         
            if (string.IsNullOrWhiteSpace(customer.Phone))
            {   
                throw new ArgumentException("Phone number is required.");
            }

            int digitCount = customer.Phone.Count(char.IsDigit);
            if (digitCount < 10)
            {
                throw new ArgumentException("Phone number must contain at least 10 digits.");
            }
            if (customer.Phone.Length > 10) 
            {
                throw new ArgumentException("Phone number cannot exceed 10 characters."); 
            }

       
            if (string.IsNullOrWhiteSpace(customer.Address))
            {
                throw new ArgumentException("Address is required.");
            }
            if (customer.Address.Length > 200) 
            {
                throw new ArgumentException("Address cannot exceed 200 characters.");
            }
        }
    }
}