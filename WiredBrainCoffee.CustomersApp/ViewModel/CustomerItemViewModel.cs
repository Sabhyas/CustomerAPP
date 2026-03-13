using WiredBrainCoffee.CustomersApp.Model;

namespace WiredBrainCoffee.CustomersApp.ViewModel
{
    internal class CustomerItemViewModel
    {
        private Customer _customer;

        public CustomerItemViewModel(Customer customer)
        {
            _customer = customer;
        }

        public string FirstName => _customer.FirstName;
        public string LastName => _customer.LastName;
    }
}