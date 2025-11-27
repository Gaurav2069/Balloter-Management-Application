using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccess.Repository
{
    public class VISRepo : IVISRepo
    {
        private readonly VISDbContext _dbContext;

        // Constructor injection of DbContext
        public VISRepo(VISDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        
        // AdminUser methods
        public AdminUser ValidateUser(string emailId, string password)
        {
            return _dbContext.AdminUsers
                             .FirstOrDefault(u => u.EmailId == emailId && u.Password == password);
        }

        
        // City methods
        public bool AddCity(City city)
        {
            if (city == null) return false;

            _dbContext.Cities.Add(city);
            _dbContext.SaveChanges();
            return true;
        }

        public List<City> GetCities()
        {
            return _dbContext.Cities.ToList();
        }

        
        // Voter methods
        public bool AddVoter(Voter voter)
        {
            if (voter == null) return false;

            _dbContext.Voters.Add(voter);
            _dbContext.SaveChanges();
            return true;
        }

        public bool UpdateVoter(Voter voter)
        {
            if (voter == null) return false;

            var existing = _dbContext.Voters.Find(voter.VoterId);
            if (existing == null) return false;

            existing.VoterName = voter.VoterName;
            existing.Age = voter.Age;
            existing.Dob = voter.Dob;
            existing.Gender = voter.Gender;
            existing.City = voter.City;
            existing.EmailId = voter.EmailId;
            existing.MobileNumber = voter.MobileNumber;

            _dbContext.SaveChanges();
            return true;
        }

        public bool DeleteVoter(int id)
        {
            var voter = _dbContext.Voters.Find(id);
            if (voter == null) return false;

            _dbContext.Voters.Remove(voter);
            _dbContext.SaveChanges();
            return true;
        }

        public List<Voter> GetVoterList()
        {
            return _dbContext.Voters.ToList();
        }

        public Voter FindByPK(int id)
        {
            return _dbContext.Voters.Find(id);
        }

        public List<Voter> FindVotersByName(string name)
        {
            return _dbContext.Voters
                             .Where(v => v.VoterName.Contains(name))
                             .ToList();
        }
    }
}
