using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.DAL.Entities
{
    public class User : IdentityUser<int>
    {
        public string FullName { get; set; }
        public string Role { get; set; }


        //  Profile fields 
        public int Age { get; set; }
        public string? ProfileImageUrl { get; set; }
    }
}
