using System.Windows;
using WiredBrainCoffee.CustomersApp.ViewModel;
using System.Windows.Controls;
using WiredBrainCoffee.CustomersApp.Data;

namespace WiredBrainCoffee.CustomersApp.View;


public partial class CustomersView : UserControl
{
    private readonly CustomerViewModel _viewModel;
    public CustomersView()
    {
        InitializeComponent();

        ICustomerDataProvider provider = new CustomerDataProvider();
        _viewModel = new CustomerViewModel(provider);
        DataContext = _viewModel;
        Loaded += OnCustomersViewLoaded;
    }
    private async void OnCustomersViewLoaded(object sender, RoutedEventArgs e)
    {
        await _viewModel.LoadAsync();
    }

    private void ButtonMoveNavigation_Click(object sender, RoutedEventArgs e)
    {
        //var column = (int)customerListGrid.GetValue(Grid.ColumnProperty);

        //var newColumn = column == 0 ? 2 : 0;
        //customerListGrid.SetValue(Grid.ColumnProperty, newColumn);

        var column = Grid.GetColumn(customerListGrid);

        var newColumn = column == 0 ? 2 : 0;
        Grid.SetColumn(customerListGrid, newColumn);
    }
    
    private void OnAddButtonClick(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Add customer clicked");
    }
    public void MoveNavigation()
    {
        var column = Grid.GetColumn(customerListGrid);
        var newColumn = column == 0 ? 2 : 0;
        Grid.SetColumn(customerListGrid, newColumn);
    }

    public int NavigationColumn
    {
        get => Grid.GetColumn(customerListGrid);
        set => Grid.SetColumn(customerListGrid, value);
    }
}