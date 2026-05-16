using System.Collections.ObjectModel;
using Minihanov.VP.Core.Data;
using Minihanov.VP.Core.Models;

namespace Minihanov.VP.Core.Services
{
    public class OrganizationService
    {
        private ObservableCollection<Organization> _organizations;

        public OrganizationService()
        {
            _organizations = TestDataSeeder.GetOrganizations();
        }

        public ObservableCollection<Organization> GetAll()
        {
            return _organizations;
        }

        public void Add(Organization organization)
        {
            _organizations.Add(organization);
        }

        public void Delete(Organization organization)
        {
            _organizations.Remove(organization);
        }
    }
}