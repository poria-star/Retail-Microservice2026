using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Retail.Auth.Models.Entities
{
    public class AuthRole
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
    }
}
