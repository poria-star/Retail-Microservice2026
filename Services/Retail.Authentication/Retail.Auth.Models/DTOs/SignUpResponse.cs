using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Retail.Auth.Models.DTOs
{
    public class SignUpResponse
    {
        public int UserId { get; set; }

        public string Message { get; set; }
    }
}
