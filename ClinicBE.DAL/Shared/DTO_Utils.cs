using System.Security.Cryptography;
using System.Text;

namespace ClinicBE.DAL.Shared
{
    public static class DTO_Utils
    {
        public static string HashPassword(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }
    }
}
