using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace CrudOperation.Helpers
{
    public static class PasswordHelper
    {
        public static string Hash(string input)
        {
            try
            {
                using (var sha = SHA256.Create())
                {
                    var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                    return System.Convert.ToBase64String(bytes);
                }
            }
            catch (Exception)
            {
                throw;
            }
           
        }

        public static string GenerateToken()
        {
            try
            {
                return System.Guid.NewGuid().ToString("N");
            }
            catch (Exception)
            {

                throw;
            }
            
        }
    }
}