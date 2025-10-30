using CustomerManagementSystem.Model;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace CustomerManagementSystem.Data
{
    public interface IRepository
    {
        List<Customer> GetCustomers();
        void AddCustomer(Customer customer);
        void UpdateCustomer(Customer customer);
        void DeleteCustomer(int id);
        List<Customer> SearchCustomers(string search);
    }

    public class Repository : IRepository
    {
        private readonly AppDbContext _context;

        public Repository(AppDbContext context)
        {
            _context = context;
        }

        public List<Customer> GetCustomers()
        {
            return _context.Customers.FromSqlRaw("EXEC GetCustomers").ToList();
        }

        public void AddCustomer(Customer customer)
        {
            _context.Database.ExecuteSqlRaw(
                "EXEC addcustomers @Name, @Email, @Phnno, @Address",
                new SqlParameter("@Name", customer.Name ?? (object)DBNull.Value),
                new SqlParameter("@Email", customer.Email ?? (object)DBNull.Value),
                new SqlParameter("@Phnno", customer.Phone ?? (object)DBNull.Value),
                new SqlParameter("@Address", customer.Address ?? (object)DBNull.Value)
            );
        }

        public void UpdateCustomer(Customer customer)
        {
            _context.Database.ExecuteSqlRaw(
                "EXEC updatecustomers @Id, @Name, @Email, @Phnno, @Address",
                new SqlParameter("@Id", customer.Id),
                new SqlParameter("@Name", customer.Name ?? (object)DBNull.Value),
                new SqlParameter("@Email", customer.Email ?? (object)DBNull.Value),
                new SqlParameter("@Phnno", customer.Phone ?? (object)DBNull.Value),
                new SqlParameter("@Address", customer.Address ?? (object)DBNull.Value)
            );
        }

        public void DeleteCustomer(int id)
        {
            _context.Database.ExecuteSqlRaw("EXEC deletecustomer @Id", new SqlParameter("@Id", id));
        }

        public List<Customer> SearchCustomers(string search)
        {
            return _context.Customers.FromSqlRaw("EXEC searchcustomer @Search",
                new SqlParameter("@Search", search ?? string.Empty)).ToList();
        }
    }
}