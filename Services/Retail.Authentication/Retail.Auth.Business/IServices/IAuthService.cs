using Retail.Auth.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Retail.Auth.Business.IServices
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
        Task<SignUpResponse> SignUpAsync(SignUpRequest request);

        Task<SignUpResponse> Dev2(SignUpRequest request);
    }
}
