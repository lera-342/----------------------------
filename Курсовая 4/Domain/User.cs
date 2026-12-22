using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public abstract class User
    { 
        public int Id { get; set; }
        public string Login { get; set; }          
        public string PasswordHash { get; set; }   
        public string PasswordSalt { get; set; }
        public string? Email {  get; set; }
        public string? Phone {  get; set; }
        public UserRole Role { get; set; }
        public string? Full_name { get; set; } 
        
    }
}
