using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CrudOperation.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string ResetToken { get; set; }

        public string Role { get; set; }  // "Admin" or "User"
        public System.DateTime? ResetTokenExpiry { get; set; }

       
    }
}