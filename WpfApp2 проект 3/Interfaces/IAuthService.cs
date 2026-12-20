using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace Interfaces
{
    public interface IAuthService
    {
        UserDto Login(string login, string password, UserRole? requiredRole = null);
        bool Register(string login, string password, out string error);
    }
}
