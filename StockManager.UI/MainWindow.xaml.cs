using StockManager.Core.InventoryService;
using StockManager.Core.Models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace StockManager.UI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly InventoryService _inventoryService;
        public MainWindow()
        {
            InitializeComponent();
            _inventoryService = new InventoryService();
            RefreshStockGrid();
        }

        private void AddStock_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = NameTextBox.Text;
                decimal.TryParse(PriceTextBox.Text, out decimal priceDec);
                int.TryParse(QuantityTextBox.Text, out int quantityInt);

                _inventoryService.AddStock(name, priceDec, quantityInt);
                RefreshStockGrid();
            }
            catch (ArgumentException ex)
            {
               MessageBox.Show(
               ex.Message,
               "Invalid input",
               MessageBoxButton.OK,
               MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "An unexpected error occurred: " + ex.Message,
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            }
        }

        private void RefreshStockGrid()
        {
            try
            {
                StockDataGrid.ItemsSource = _inventoryService.ViewStock();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                ex.Message,
                "Invalid input",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "An unexpected error occurred: " + ex.Message,
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            }
        }

        private void NameTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            NameTextBox.Clear();
        }

        private void QuantityTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            QuantityTextBox.Clear();
        }

        private void PriceTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            PriceTextBox.Clear();
        }

        private void NameDeleteTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            NameDeleteTextBox.Clear();
        }

        private void NameUpdateTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            NameUpdateTextBox.Clear();
        }
        private void QuantityUpdateTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            QuantityUpdateTextBox.Clear();
        }
        private void NameSearchTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            NameSearchTextBox.Clear();
        }

        private void DeleteStock_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = NameDeleteTextBox.Text;
                _inventoryService.DeleteStock(name);
                RefreshStockGrid();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                ex.Message,
                "Invalid input",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "An unexpected error occurred: " + ex.Message,
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            }
        }

        private void UpdateStock_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = NameUpdateTextBox.Text;
                int.TryParse(QuantityUpdateTextBox.Text, out int quantityInt);

                _inventoryService.UpdateStock(name, quantityInt);
                RefreshStockGrid();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                ex.Message,
                "Invalid input",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "An unexpected error occurred: " + ex.Message,
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            }
        }

        private void SearchStock_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = NameSearchTextBox.Text;
                StockItem? result = _inventoryService.SearchStock(name);
                if (result != null)
                {
                    SearchStockDataGrid.ItemsSource = new List<StockItem> { result };
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                ex.Message,
                "Invalid input",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "An unexpected error occurred: " + ex.Message,
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            }
        }
    }
}