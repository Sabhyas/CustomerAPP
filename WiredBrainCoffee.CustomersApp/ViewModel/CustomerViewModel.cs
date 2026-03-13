using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using WiredBrainCoffee.CustomersApp.Data;
using WiredBrainCoffee.CustomersApp.Model;

namespace WiredBrainCoffee.CustomersApp.ViewModel


{
    internal class CustomerViewModel : INotifyPropertyChanged
    {
        private readonly ICustomerDataProvider _customerDataProvider;

        public List<CustomerItemViewModel> Customers { get; } = new List<CustomerItemViewModel>();

        private CustomerItemViewModel _selectedCustomer;
        public CustomerItemViewModel SelectedCustomer
        {
            get => _selectedCustomer;
            set
            {
                if (_selectedCustomer != value)
                {
                    _selectedCustomer = value;
                    RaisePropertyChanged(nameof(SelectedCustomer));
                }
            }
        }


        public CustomerViewModel(ICustomerDataProvider customerDataProvider)
        {
            _customerDataProvider = customerDataProvider;
        }

        public async Task LoadAsync()
        {
            Customers.Clear();

            IEnumerable<Customer> customers = await _customerDataProvider.GetAllAsync();

            foreach (Customer customer in customers)
            {
                Customers.Add(new CustomerItemViewModel(customer));
            }

            if (Customers.Count > 0)
                SelectedCustomer = Customers[0];
        }

        internal enum NavigationSide {        
            Left,
            Right
        }

        public void MoveNavigation()
        {
            //var column = Grid.GetColumn(customerListGrid);
            //var newColumn = column == 0 ? 2 : 0;
            //Grid.SetColumn(customerListGrid, newColumn);
        }

        public void AddNewCustomer()
        {
            var newCustomer = new Customer
            {
                Id = new Random().Next(100, 1000),
                FirstName = "New",
                LastName = "Customer"
            };
            Customers.Add(new CustomerItemViewModel(newCustomer));
            SelectedCustomer = Customers[^1];
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void RaisePropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

    