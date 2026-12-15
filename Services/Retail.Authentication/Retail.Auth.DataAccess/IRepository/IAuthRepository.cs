using Retail.Auth.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Retail.Auth.DataAccess.IRepository
{
    public interface IAuthRepository
    {
        Task<AuthUser?> GetUserForLoginAsync(
            int tenantId,
            string email);

        Task<(int userid,int Status)> SignUpAsync(int tenantId,
        string fullName,
        string email,
        string passwordHash,
        int roleId,
        int? branchId);
    }

   
}
