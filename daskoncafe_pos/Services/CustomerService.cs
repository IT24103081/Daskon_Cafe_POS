namespace daskoncafe_pos.Services;

using daskoncafe_pos.Models;
using System.Collections.Generic;
using System.Linq;

public class CustomerService
{
    private readonly List<Customer> _customers = new();
    private int _nextCustomerId = 1;

    public Customer CreateCustomer(string name, string phoneNumber = "", string email = "")
    {
        var customer = new Customer
        {
            Id = _nextCustomerId++,
            Name = name,
            PhoneNumber = phoneNumber,
            Email = email,
            RegisteredAt = DateTime.UtcNow
        };

        _customers.Add(customer);
        return customer;
    }

    public Customer? GetCustomerById(int id) => _customers.FirstOrDefault(c => c.Id == id);

    public Customer? GetCustomerByPhone(string phoneNumber) =>
        _customers.FirstOrDefault(c => c.PhoneNumber == phoneNumber);

    public List<Customer> GetAllCustomers() => _customers;

    public bool UpdateCustomer(int id, Customer updatedCustomer)
    {
        var customer = GetCustomerById(id);
        if (customer == null) return false;

        customer.Name = updatedCustomer.Name;
        customer.PhoneNumber = updatedCustomer.PhoneNumber;
        customer.Email = updatedCustomer.Email;
        customer.Address = updatedCustomer.Address;

        return true;
    }

    public void AddLoyaltyPoints(int customerId, decimal points)
    {
        var customer = GetCustomerById(customerId);
        if (customer != null)
        {
            customer.LoyaltyPoints += points;
        }
    }

    public bool RedeemLoyaltyPoints(int customerId, decimal points)
    {
        var customer = GetCustomerById(customerId);
        if (customer == null || customer.LoyaltyPoints < points) return false;

        customer.LoyaltyPoints -= points;
        return true;
    }
}
