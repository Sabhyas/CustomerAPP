using System.Collections.Generic;
using System.Threading.Tasks;
using WiredBrainCoffee.CustomersApp.Model;

namespace WiredBrainCoffee.CustomersApp.Data;

public interface ICustomerDataProvider
{
    Task<IEnumerable<Customer>?> GetAllAsync();
}