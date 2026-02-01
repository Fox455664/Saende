using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.DAL.Entities
{
    public class Volunteer
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }

        public string? Specialty { get; set; }
    }
}
