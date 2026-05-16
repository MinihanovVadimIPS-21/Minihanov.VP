using System;
using System.Collections.ObjectModel;
using Minihanov.VP.Core.Models;

namespace Minihanov.VP.Core.Data
{
    public static class TestDataSeeder
    {
        public static ObservableCollection<Organization> Organizations;
        public static ObservableCollection<Warehouse> Warehouses;
        public static ObservableCollection<Product> Products;

        static TestDataSeeder()
        {
            Seed();
        }

        public static void Seed()
        {
            var org1 = new Organization
            {
                Id = Guid.NewGuid(),
                CompanyName = "ООО Рога и Копыта"
            };

            var org2 = new Organization
            {
                Id = Guid.NewGuid(),
                CompanyName = "ООО ТехСклад"
            };

            Organizations = new ObservableCollection<Organization>
            {
                org1,
                org2
            };

            var warehouse1 = new Warehouse
            {
                Id = Guid.NewGuid(),
                Name = "Склад Рога и Копыта №1",
                OrganizationId = org1.Id
            };

            var warehouse2 = new Warehouse
            {
                Id = Guid.NewGuid(),
                Name = "Склад Рога и Копыта №2",
                OrganizationId = org1.Id
            };

            var warehouse3 = new Warehouse
            {
                Id = Guid.NewGuid(),
                Name = "Главный склад ТехСклад",
                OrganizationId = org2.Id
            };

            Warehouses = new ObservableCollection<Warehouse>
            {
                warehouse1,
                warehouse2,
                warehouse3
            };

            Products = new ObservableCollection<Product>
            {
                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "Ноутбук Lenovo",
                    Category = "Ноутбуки",
                    Manufacturer = "Lenovo",
                    Supplier = "DNS",
                    Price = 55000,
                    Stock = 10,
                    Discount = 5,
                    ImagePath = "Images/laptop.jpg",
                    WarehouseId = warehouse1.Id
                },

                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "Мышь Logitech",
                    Category = "Периферия",
                    Manufacturer = "Logitech",
                    Supplier = "Citilink",
                    Price = 1500,
                    Stock = 35,
                    Discount = 10,
                    ImagePath = "Images/mouse.jpg",
                    WarehouseId = warehouse2.Id
                },

                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "Монитор Samsung",
                    Category = "Мониторы",
                    Manufacturer = "Samsung",
                    Supplier = "MVideo",
                    Price = 22000,
                    Stock = 7,
                    Discount = 3,
                    ImagePath = "Images/monitor.jpg",
                    WarehouseId = warehouse3.Id
                }
            };
        }

        public static ObservableCollection<Organization> GetOrganizations()
        {
            return Organizations;
        }

        public static ObservableCollection<Warehouse> GetWarehouses()
        {
            return Warehouses;
        }

        public static ObservableCollection<Product> GetProducts()
        {
            return Products;
        }
    }
}