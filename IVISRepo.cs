using DataAccess.Models;
using System.Collections.Generic;

namespace DataAccess.Repository
{
    public interface IVISRepo
    {
        // AdminUser
        public AdminUser ValidateUser(string emailId, string password);

        // City
        public bool AddCity(City city);
        public List<City> GetCities();

        // Voter
        public bool AddVoter(Voter voter);
        public bool UpdateVoter(Voter voter);
        public bool DeleteVoter(int id);
        public List<Voter> GetVoterList();
        public Voter FindByPK(int id);
        public List<Voter> FindVotersByName(string name);
    }
}
