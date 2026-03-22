using System.Data;
using Dapper;
using InfoSoftAbstraction.IRepository;
using InfoSoftModel;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace InfoSoftRepository
{
    public class LogInRepository : ILogInRepository
    {
        private readonly string _ConnectionString = string.Empty;
        public LogInRepository(IConfiguration configuratiion)
        {
            _ConnectionString = configuratiion.GetConnectionString("DefaultConnection");
        }

        public async Task<LogInModel> GetLogin(LogInModel model)
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserEmail", model.UserEmail);
                parameters.Add("@Password", model.Password);

                var result = await conn.QueryFirstOrDefaultAsync<LogInModel>(
                    "usp_GetUserByLogin",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                    return result;
            }
        }
        public async Task<int> AddUser(LogInModel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    await conn.OpenAsync();
                    var queryParameter = new DynamicParameters();
                    queryParameter.Add("UserName", model.UserName);
                    queryParameter.Add("UserEmail", model.UserEmail);
                    queryParameter.Add("Password", model.Password);

                    var result = await conn.QuerySingleOrDefaultAsync<int>("usp_AddUser",
                        queryParameter, commandType: CommandType.StoredProcedure);
                    return result;
                }
            }
            catch (Exception ex)
            {
                // Log error
                Console.WriteLine(ex.Message);
                return -99; // Indicate error
            }
        }

        public async Task<int> ForgotPassword(LogInModel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    await conn.OpenAsync();
                    var queryParameter = new DynamicParameters();
                    queryParameter.Add("UserEmail", model.UserEmail);
                    queryParameter.Add("Password", model.Password);

                    var result = await conn.QuerySingleOrDefaultAsync<int>("usp_ForgotPassword",
                        queryParameter, commandType: CommandType.StoredProcedure);
                    return result;
                }
            }
            catch (Exception ex)
            {
                // Log error
                Console.WriteLine(ex.Message);
                return -99; // Indicate error
            }
        }

    }
}
