using System;
using System.Collections.ObjectModel;
using System.Linq;
using Minihanov.VP.Core.Data;
using Minihanov.VP.Core.Models;

namespace Minihanov.VP.Core.Services
{
    public class ProductService
    {
        private ObservableCollection<Product> _products;

        public ProductService()
        {
            _products = TestDataSeeder.GetProducts();
        }

        public ObservableCollection<Product> GetByWarehouse(Guid warehouseId)
        {
            return new ObservableCollection<Product>(
                _products.Where(p => p.WarehouseId == warehouseId));
        }

        public void Add(Product product)
        {
            _products.Add(product);
        }

        public void Delete(Product product)
        {
            _products.Remove(product);
        }

        public void Update(Product product)
        {
            var existing = _products.FirstOrDefault(
                p => p.Id == product.Id);

            if (existing == null)
                return;

            existing.Name = product.Name;
            existing.Category = product.Category;
            existing.Manufacturer = product.Manufacturer;
            existing.Supplier = product.Supplier;
            existing.Price = product.Price;
            existing.Stock = product.Stock;
            existing.Discount = product.Discount;
            existing.ImagePath = product.ImagePath;
        }
    }
}