

using System.Linq;
using Domain;
using Interfaces;

namespace BLL
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _uow;
        public AuthService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public UserDto Login(string login, string password, UserRole? requiredRole = null)
        {
            var user = _uow.Users.GetAll().FirstOrDefault(u => u.Login == login);
            if (user == null) return null;
            if (!PasswordHelper.VerifyPassword(password, user.PasswordSalt, user.PasswordHash))
                return null;

            if (requiredRole.HasValue && user.Role != requiredRole.Value)
                return null;

            return new UserDto
            {
                Id = user.Id,
                Login = user.Login,
                Role = user.Role.ToString(),
                FullName = user.Full_name
            };
        }


        public bool Register(string login, string password, out string errorMessage)
        {
            errorMessage = "";
            
                // не занят ли логин
                if (_uow.Users.GetAll().Any(u => u.Login == login))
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

                
                _uow.Users.Create(customer);
                _uow.Save();
            return true;
            
        }
    }
}