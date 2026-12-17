using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Retail.Auth.Models.DTOs
{
    public class SignUpRequest
    {
        [Required]
        public int TenantId { get; set; }
        [Required]
        public int RoleId { get; set; }
        public int RoleId1 { get; set; }

        [Required]
        [StringLength(150)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(8)]
        public string Password { get; set; }

        public int? BranchId { get; set; }
    }
}
