using Dapper;
using Microsoft.Data.SqlClient;
using Retail.Auth.DataAccess.IRepository;
using Retail.Auth.Models.Entities;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Retail.Auth.DataAccess.Repository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly IConfiguration _configuration;

        public AuthRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<AuthUser?> GetUserForLoginAsync(
            int tenantId,
            string email)
        {
            using IDbConnection connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            var parameters = new DynamicParameters();

            parameters.Add("@TenantId", tenantId);
            parameters.Add("@Email", email);

            using var result = await connection.QueryMultipleAsync(
                "SP_User_Login",
                parameters,
                commandType: CommandType.StoredProcedure);

            // First result set: User
            var user = await result.ReadFirstOrDefaultAsync<AuthUser>();

            if (user == null)
                return null;

            // Second result set: Roles
            var roles = await result.ReadAsync<AuthRole>();

            user.Roles = roles.ToList();

            return user;
        }

        public async Task<(int userid, int Status)> SignUpAsync(int tenantId, string fullName, string email, string passwordHash, int roleId, int? branchId)
        {
            using var connection = new SqlConnection(
            _configuration.GetConnectionString("DefaultConnection"));

            var parameters = new DynamicParameters();

            parameters.Add("@TenantId", tenantId);
            parameters.Add("@FullName", fullName);
            parameters.Add("@Email", email);
            parameters.Add("@PasswordHash", passwordHash);
            parameters.Add("@RoleId", roleId);
            parameters.Add("@BranchId", branchId);

            parameters.Add("@UserId", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@Status", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                    "dbo.sp_UserSignUp",
                    parameters,
                    commandType: CommandType.StoredProcedure);

            int userId = parameters.Get<int>("@UserId");

            int status = parameters.Get<int>("@Status");

            return (userId, status);
        }
    }
}
