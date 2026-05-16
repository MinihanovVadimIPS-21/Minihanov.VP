using System;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.VisualBasic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Minihanov.VP.Core.Models;
using Minihanov.VP.Core.Services;
using Minihanov.VP.Commands;
using Minihanov.VP;

namespace Minihanov.VP.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly OrganizationService _organizationService;
        private readonly WarehouseService _warehouseService;
        private readonly ProductService _productService;

        public ObservableCollection<Organization> Organizations { get; set; }
        public ObservableCollection<Warehouse> Warehouses { get; set; }
        public ObservableCollection<Product> Products { get; set; }

        public ICommand AddOrganizationCommand { get; set; }
        public ICommand EditOrganizationCommand { get; set; }
        public ICommand DeleteOrganizationCommand { get; set; }

        public ICommand AddWarehouseCommand { get; set; }
        public ICommand EditWarehouseCommand { get; set; }
        public ICommand DeleteWarehouseCommand { get; set; }

        public ICommand AddProductCommand { get; set; }
        public ICommand EditProductCommand { get; set; }
        public ICommand DeleteProductCommand { get; set; }

        public ICommand ImportCsvCommand { get; set; }

        private Organization _selectedOrganization;
        public Organization SelectedOrganization
        {
            get => _selectedOrganization;
            set
            {
                _selectedOrganization = value;
                OnPropertyChanged();
                LoadWarehouses();
            }
        }

        private Warehouse _selectedWarehouse;
        public Warehouse SelectedWarehouse
        {
            get => _selectedWarehouse;
            set
            {
                _selectedWarehouse = value;
                OnPropertyChanged();
                LoadProducts();
            }
        }

        private Product _selectedProduct;
        public Product SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();
            }
        }

        public MainViewModel()
        {
            _organizationService = new OrganizationService();
            _warehouseService = new WarehouseService();
            _productService = new ProductService();

            Organizations = _organizationService.GetAll();

            Warehouses = new ObservableCollection<Warehouse>();
            Products = new ObservableCollection<Product>();

            AddOrganizationCommand = new RelayCommand(AddOrganization);
            EditOrganizationCommand = new RelayCommand(EditOrganization);
            DeleteOrganizationCommand = new RelayCommand(DeleteOrganization);

            AddWarehouseCommand = new RelayCommand(AddWarehouse);
            EditWarehouseCommand = new RelayCommand(EditWarehouse);
            DeleteWarehouseCommand = new RelayCommand(DeleteWarehouse);

            AddProductCommand = new RelayCommand(AddProduct);
            EditProductCommand = new RelayCommand(EditProduct);
            DeleteProductCommand = new RelayCommand(DeleteProduct);

            ImportCsvCommand = new RelayCommand(ImportCsv);
        }

        private void LoadWarehouses()
        {
            Warehouses.Clear();

            if (SelectedOrganization == null)
                return;

            var result = _warehouseService.GetByOrganization(
                SelectedOrganization.Id);

            foreach (var warehouse in result)
            {
                Warehouses.Add(warehouse);
            }
        }

        private void LoadProducts()
        {
            Products.Clear();

            if (SelectedWarehouse == null)
                return;

            var result = _productService.GetByWarehouse(
                SelectedWarehouse.Id);

            foreach (var product in result)
            {
                Products.Add(product);
            }
        }

        private void AddOrganization(object obj)
        {
            string name = Interaction.InputBox(
                "Введите название организации",
                "Добавление организации");

            if (string.IsNullOrWhiteSpace(name))
                return;

            var organization = new Organization
            {
                Id = Guid.NewGuid(),
                CompanyName = name
            };

            _organizationService.Add(organization);
        }

        private void EditOrganization(object obj)
        {
            if (SelectedOrganization == null)
                return;

            string newName = Interaction.InputBox(
                "Введите новое название",
                "Редактирование",
                SelectedOrganization.CompanyName);

            if (string.IsNullOrWhiteSpace(newName))
                return;

            SelectedOrganization.CompanyName = newName;

            OnPropertyChanged(nameof(Organizations));
        }

        private void DeleteOrganization(object obj)
        {
            if (SelectedOrganization == null)
                return;

            var result = MessageBox.Show(
                $"Удалить организацию {SelectedOrganization.CompanyName} ?",
                "Удаление",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _organizationService.Delete(SelectedOrganization);
            }
        }

        private void AddWarehouse(object obj)
        {
            if (SelectedOrganization == null)
                return;

            string name = Interaction.InputBox(
                "Введите название склада",
                "Добавление склада");

            if (string.IsNullOrWhiteSpace(name))
                return;

            var warehouse = new Warehouse
            {
                Id = Guid.NewGuid(),
                Name = name,
                OrganizationId = SelectedOrganization.Id
            };

            _warehouseService.Add(warehouse);

            LoadWarehouses();
        }

        private void EditWarehouse(object obj)
        {
            if (SelectedWarehouse == null)
                return;

            string newName = Interaction.InputBox(
                "Введите новое название склада",
                "Редактирование",
                SelectedWarehouse.Name);

            if (string.IsNullOrWhiteSpace(newName))
                return;

            SelectedWarehouse.Name = newName;

            LoadWarehouses();
        }

        private void DeleteWarehouse(object obj)
        {
            if (SelectedWarehouse == null)
                return;

            var result = MessageBox.Show(
                $"Удалить склад {SelectedWarehouse.Name} ?",
                "Удаление",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _warehouseService.Delete(SelectedWarehouse);

                LoadWarehouses();
            }
        }

        private void AddProduct(object obj)
        {
            if (SelectedWarehouse == null)
                return;

            var window = new AddProductWindow();

            if (window.ShowDialog() == true)
            {
                window.Product.Id = Guid.NewGuid();
                window.Product.WarehouseId = SelectedWarehouse.Id;

                _productService.Add(window.Product);

                LoadProducts();
            }
        }

        private void EditProduct(object obj)
        {
            if (SelectedProduct == null)
                return;

            var window = new AddProductWindow();

            window.NameBox.Text = SelectedProduct.Name;
            window.CategoryBox.Text = SelectedProduct.Category;
            window.ManufacturerBox.Text = SelectedProduct.Manufacturer;
            window.SupplierBox.Text = SelectedProduct.Supplier;
            window.PriceBox.Text = SelectedProduct.Price.ToString();
            window.StockBox.Text = SelectedProduct.Stock.ToString();
            window.DiscountBox.Text = SelectedProduct.Discount.ToString();
            window.ImageBox.Text = SelectedProduct.ImagePath;

            if (window.ShowDialog() == true)
            {
                window.Product.Id = SelectedProduct.Id;
                window.Product.WarehouseId = SelectedWarehouse.Id;

                _productService.Update(window.Product);

                LoadProducts();
            }
        }

        private void DeleteProduct(object obj)
        {
            if (SelectedProduct == null)
                return;

            var result = MessageBox.Show(
                $"Удалить товар {SelectedProduct.Name} ?",
                "Удаление",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _productService.Delete(SelectedProduct);

                LoadProducts();
            }
        }

        private void ImportCsv(object obj)
        {
            if (SelectedWarehouse == null)
                return;

            var dialog = new Microsoft.Win32.OpenFileDialog();

            dialog.Filter = "CSV files (*.csv)|*.csv";

            if (dialog.ShowDialog() != true)
                return;

            var lines = File.ReadAllLines(dialog.FileName);

            foreach (var line in lines.Skip(1))
            {
                var parts = line.Split(',');

                if (parts.Length < 8)
                    continue;

                var product = new Product
                {
                    Id = Guid.NewGuid(),
                    Name = parts[0],
                    Category = parts[1],
                    Manufacturer = parts[2],
                    Supplier = parts[3],
                    Price = decimal.Parse(parts[4]),
                    Stock = int.Parse(parts[5]),
                    Discount = double.Parse(parts[6]),
                    ImagePath = parts[7],
                    WarehouseId = SelectedWarehouse.Id
                };

                _productService.Add(product);
            }

            LoadProducts();
        }
    }
}