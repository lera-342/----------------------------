using DAL;

using System.Linq;

namespace BLL
{
    public class AuthService
    {
        
        public UserDto Login(string login, string password)
        {
            using (var db = new StContext())
            {
                var user = db.User.FirstOrDefault(u => u.Login == login);
                if (user == null) return null;

                // проверяем пароль
                bool isPasswordCorrect = PasswordHelper.VerifyPassword(password, user.PasswordSalt, user.PasswordHash);
                if (!isPasswordCorrect) return null;

                // пароль верный 
                return new UserDto
                {
                    Id = user.Id,
                    Login = user.Login,
                    Role = user.Role.ToString(),
                    FullName = user.Full_name
                };
            }
        }

        
        public bool Register(string login, string password, out string errorMessage)
        {
            errorMessage = "";
            using (var db = new StContext())
            {
                // не занят ли логин
                if (db.User.Any(u => u.Login == login))
                {
                    errorMessage = "Пользователь с таким логином уже существует";
                    return false;
                }

                
                string salt = PasswordHelper.GenerateSalt();
                string hash = PasswordHelper.HashPassword(password, salt);

                var customer = new Customer
                {
                    Login = login,
                    PasswordHash = hash,
                    PasswordSalt = salt,
                    Role = UserRole.CUSTOMER
                };

                
                db.User.Add(customer);
                db.SaveChanges();
                return true;
            }
        }
    }
}