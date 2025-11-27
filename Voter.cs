using System;
using System.ComponentModel.DataAnnotations;

namespace DataAccess.Models
{
    public class Voter
    {
        public int VoterId { get; set; }
        public string VoterName { get; set; }
        public int Age { get; set; }
        public DateTime Dob { get; set; }
        public string Gender { get; set; }
        public string City { get; set; }
        public string EmailId { get; set; }
        public long MobileNumber { get; set; }
    }
}
