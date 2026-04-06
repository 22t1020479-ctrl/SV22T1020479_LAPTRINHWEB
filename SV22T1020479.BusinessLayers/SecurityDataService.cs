using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020479.Models.Security;
using System.Data;

namespace SV22T1020479.BusinessLayers
{
    public static class SecurityDataService
    {
        private static IDbConnection OpenConnection()
        {
            var connection = new SqlConnection(Configuration.ConnectionString);
            connection.Open();
            return connection;
        }

        /// <summary>
        /// Xác thực nhân viên dựa trên Email (username) và mật khẩu đã hash (MD5).
        /// Lấy RoleNames từ bảng Employees để phục vụ phân quyền.
        /// </summary>
        public static async Task<UserAccount?> EmployeeAuthorizeAsync(string userName, string password)
        {
            using var connection = OpenConnection();

            var sql = @"
                SELECT TOP (1)
                    CAST(EmployeeID AS varchar(20)) AS UserId,
                    Email AS UserName,
                    FullName AS DisplayName,
                    Email,
                    Photo,
                    RoleNames
                FROM Employees
                WHERE Email = @userName
                  AND [Password] = @password
                  AND IsWorking = 1;
            ";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(sql, new { userName, password });
        }
    }
}