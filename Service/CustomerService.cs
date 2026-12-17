using Microsoft.EntityFrameworkCore;
using TP1.Models;
using TP1.Repositories;
using TP1.VM;

namespace TP1.Service;

public class CustomerService : ICustomerService
{
    private readonly IGenericRepository<Customer,RentalDBContext> _repo;

    public CustomerService(
        IGenericRepository<Customer, RentalDBContext> repo)
    {
        _repo = repo;
    }

    public async Task<double> GetAverageRentalsPerCustomerAsync()
        => await _repo.Query().Include(c => c.Rentals)
            .Select(c => (double?)c.Rentals.Count)
            .AverageAsync() ?? 0;
}