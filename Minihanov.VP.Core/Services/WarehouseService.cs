using System;
using System.Collections.ObjectModel;
using System.Linq;
using Minihanov.VP.Core.Data;
using Minihanov.VP.Core.Models;

namespace Minihanov.VP.Core.Services
{
    public class WarehouseService
    {
        private ObservableCollection<Warehouse> _warehouses;

        public WarehouseService()
        {
            _warehouses = TestDataSeeder.GetWarehouses();
        }

        public ObservableCollection<Warehouse> GetByOrganization(Guid organizationId)
        {
            return new ObservableCollection<Warehouse>(
                _warehouses.Where(w => w.OrganizationId == organizationId));
        }

        public void Add(Warehouse warehouse)
        {
            _warehouses.Add(warehouse);
        }

        public void Delete(Warehouse warehouse)
        {
            _warehouses.Remove(warehouse);
        }
    }
}