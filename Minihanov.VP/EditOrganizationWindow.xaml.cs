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
namespace Minihanov.VP
{
    public partial class EditOrganizationWindow : Window
    {
        public string OrganizationName { get; private set; }
        public EditOrganizationWindow(string currentName)
        {
            InitializeComponent();
            NameBox.Text = currentName;
        }
        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            OrganizationName = NameBox.Text;
            DialogResult = true;
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}