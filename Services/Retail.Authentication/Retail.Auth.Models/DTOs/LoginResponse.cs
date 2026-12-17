using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Retail.Auth.Models.DTOs
{
    public class LoginResponse
    {
        public int UserId { get; set; }
        public int TenantId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int? BranchId { get; set; }

        public List<string> Roles { get; set; } = new();

        public string Token { get; set; } = string.Empty;
        public string Token2 { get; set; } = string.Empty;
    }
}
