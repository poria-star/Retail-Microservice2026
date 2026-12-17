using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Retail.Auth.Models.DTOs
{
    public class LoginRequest
    {
        public int TenantId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Email1 { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Passwordd { get; set; } = string.Empty;
    }
}
