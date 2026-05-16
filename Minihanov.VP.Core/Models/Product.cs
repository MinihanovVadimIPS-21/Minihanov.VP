using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Minihanov.VP.Core.Models
{

        public class Product
        {
            public Guid Id { get; set; }

            public string Name { get; set; }

            public string Category { get; set; }

            public string Manufacturer { get; set; }

            public string Supplier { get; set; }

            public decimal Price { get; set; }

            public int Stock { get; set; }

            public double Discount { get; set; }

            public string ImagePath { get; set; }

            public Guid WarehouseId { get; set; }
        }
    }