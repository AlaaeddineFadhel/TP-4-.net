using TP1.Models;
using TP1.VM;

namespace TP1.Service;

public interface ICustomerService
{
    public Task<double> GetAverageRentalsPerCustomerAsync();
    public Task AddCustomerAsync(Customer customer);
    public Task<List<MembershipType>> loadAllMemberships();
    public Task<List<Customer>> GetAllCustomersAsync();
    public Task<Customer> GetOrCreateForUserAsync(AppUser user);
    public Task<List<Rental>> GetAllRentalsAsync(int custId);
}