using TP1.VM;

namespace TP1.Service;

public interface ICustomerService
{
    public Task<double> GetAverageRentalsPerCustomerAsync();
}