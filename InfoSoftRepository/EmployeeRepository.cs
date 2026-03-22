using System.Data;
using System.Data.SqlClient;
using System.Net;
using Dapper;
using InfoSoftAbstraction.IRepository;
using InfoSoftCommon.ApiResponses;
using InfoSoftModel;
using Microsoft.Extensions.Configuration;
namespace InfoSoftRepository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _ConnectionString = string.Empty;
        public EmployeeRepository(IConfiguration configuratiion)
        {
            _ConnectionString = configuratiion.GetConnectionString("DefaultConnection");
        }

        public async Task<List<EmployeeModel>> GetEmployee()
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                var parameters = new DynamicParameters();

                var result = await conn.QueryAsync<EmployeeModel>(
                    "usp_GetAllEmployees",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return result.ToList();
            }
        }

        public async Task<ApiResponse<int>> AddEmployee(EmployeeModel mode)
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                await conn.OpenAsync();
                var queryParameter = new DynamicParameters();
                queryParameter.Add("Id", mode.Id);
                queryParameter.Add("EmployeeName", mode.EmployeeName);
                queryParameter.Add("Email", mode.Email);
                queryParameter.Add("PhoneNo", mode.PhoneNo);
                queryParameter.Add("Gender", mode.Gender);
                queryParameter.Add("Department", mode.Department);
                queryParameter.Add("IsActive", mode.IsActive);

                var result = await conn.QuerySingleAsync<(int Id, string Message)>("usp_AddEmployee",
                          queryParameter, commandType: CommandType.StoredProcedure);
                

                if (result.Id > 0)
                {
                    return new ApiResponse<int>
                    {
                        Data = result.Id,
                        Message = result.Message ?? ResponseMessages.SuccessMessage,
                        ResponseCode = HttpStatusCode.OK,
                        Success = true
                    };
                }

                return new ApiResponse<int>
                {
                    Data = result.Id,
                    Message = result.Message ?? ResponseMessages.RecordNotFond,
                    ResponseCode = HttpStatusCode.NotFound,
                    Success = false
                };
            }
        }
        public async Task<EmployeeModel> GetEmployeeById(int Id)
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", Id);

                var result = await conn.QuerySingleOrDefaultAsync<EmployeeModel>(
                    "usp_GetById",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
        }
        public async Task<ApiResponse<bool>> DeleteById(int Id, bool isActive)
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", Id);
                parameters.Add("@IsActive", isActive);

                var result = await conn.QuerySingleOrDefaultAsync<ApiResponse<bool>>(
                    "usp_DeleteById",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
        }

    }
}
