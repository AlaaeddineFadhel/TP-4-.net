using Microsoft.EntityFrameworkCore;
using TP1.Models;
using TP1.Repositories;
using TP1.VM;

namespace TP1.Service;

public class CustomerService : ICustomerService
{
    private readonly IGenericRepository<Customer,RentalDBContext> _repo;
    private readonly IGenericRepository<MembershipType,RentalDBContext> _membTypeRepo;

    public CustomerService(
        IGenericRepository<Customer, RentalDBContext> repo,IGenericRepository<MembershipType,RentalDBContext> membTypeRepo)
    {
        _repo = repo;
        _membTypeRepo = membTypeRepo;
    }

    public async Task<double> GetAverageRentalsPerCustomerAsync()
        => await _repo.Query().Include(c => c.Rentals)
            .Select(c => (double?)c.Rentals.Count)
            .AverageAsync() ?? 0;
    
    public async Task AddCustomerAsync(Customer customer)
    {
        await _repo.AddAsync(customer);
        await _repo.SaveAsync();
    }

    public async Task<List<MembershipType>> loadAllMemberships()
        => await _membTypeRepo.GetAllAsync();

    public async Task<List<Customer>> GetAllCustomersAsync() =>
        await _repo.Query().Include(c => c.MembershipType).ToListAsync();

    public async Task<Customer> GetOrCreateForUserAsync(AppUser user)
    {
        var customer = await _repo.Query().FirstOrDefaultAsync(c => c.UserId == user.Id);
        if (customer != null) return customer;

        customer = new Customer
        {
            UserId = user.Id,
            Name = user.UserName ?? user.Email!,
            Email = user.Email,
            MembershipTypeId = 1
        };
        
        try
        {
            await _repo.AddAsync(customer);
            await _repo.SaveAsync();
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
            return await _repo.Query().FirstAsync(c => c.UserId == user.Id);
        }
        return customer;
    }

    public async Task<List<Rental>> GetAllRentalsAsync(int CustId)
    {
        Customer? customer =await  _repo.Query().Include(c => c.Rentals).FirstOrDefaultAsync(c => c.Id == CustId);
        if (customer != null)
        {
            return customer.Rentals.ToList();
            
            
        }
        return null;
        
    }
}