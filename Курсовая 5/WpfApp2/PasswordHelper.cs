using System;
using System.Security.Cryptography;
using System.Text;

namespace WpfApp2
{
    public static class PasswordHelper
    {
        
        public static string GenerateSalt()
        {
            byte[] saltBytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())//создаем случ числа 
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);//перев байты в текс 
        }

        
        public static string HashPassword(string password, string salt)
        {
            using (var sha256 = SHA256.Create())//хеш функц возвр байты 
            {
               
                byte[] inputBytes = Encoding.UTF8.GetBytes(password + salt);//склеив пароль и сол и превращ в байты 
                byte[] hashBytes = sha256.ComputeHash(inputBytes);//вычисл хэша 
                return Convert.ToBase64String(hashBytes);//первод в строку 
            }
        }

        
        public static bool VerifyPassword(string password, string salt, string storedHash)
        {
            string hash = HashPassword(password, salt);
            return hash == storedHash;
        }
    }
}