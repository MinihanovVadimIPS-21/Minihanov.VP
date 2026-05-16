using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Minihanov.VP.Core.Models;

namespace Minihanov.VP
{
    public partial class AddProductWindow : Window
    {
        public Product Product { get; private set; }

        public AddProductWindow()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            Product = new Product
            {
                Id = Guid.NewGuid(),
                Name = NameBox.Text,
                Category = CategoryBox.Text,
                Manufacturer = ManufacturerBox.Text,
                Supplier = SupplierBox.Text,
                Price = decimal.Parse(PriceBox.Text),
                Stock = int.Parse(StockBox.Text),
                Discount = double.Parse(DiscountBox.Text),
                ImagePath = ImageBox.Text
            };

            DialogResult = true;
        }
    }
}