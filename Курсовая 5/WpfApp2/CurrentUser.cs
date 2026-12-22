using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL;
using Interfaces;

namespace WpfApp2
{
    public static class CurrentUser
    {
        public static UserDto? User { get; set; }
    }
}
