using System.Data;
using System.Net;
using Dapper;
using InfoSoftCommon.ApiResponses;
using InfoSoftAbstraction.IRepository;

using InfoSoftModel;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using InfoSoftAbstraction.IService;
//using InfoSoftCrudExpression.DataAccessLayer;

namespace InfoSoftRepository
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly string _ConnectionString = string.Empty;
       // private readonly ILogger<DepartmentService> _logger;
       // private readonly IUOW _uow;
        public DepartmentRepository(IConfiguration configuratiion)
        {
            _ConnectionString = configuratiion.GetConnectionString("DefaultConnection");
        }

        public async Task<List<Department>> GetDepartment()
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                var parameters = new DynamicParameters();

                var result = await conn.QueryAsync<Department>(
                    "usp_GetDepartment",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return result.ToList();
            }
        }

        //public async Task<ApiResponse<int>> AddDepartment(Department model)
        //{
        //    using (SqlConnection conn = new SqlConnection(_ConnectionString))
        //    {
        //        await conn.OpenAsync();
        //        var queryParameter = new DynamicParameters();
        //        queryParameter.Add("Id", model.Id);
        //        queryParameter.Add("DepartmentName", model.DepartmentName);

        //        var result = await conn.ExecuteScalarAsync<int>("usp_AddDepartment",
        //                  queryParameter, commandType: CommandType.StoredProcedure);
        //        string message = parameters.Get<string>("Message");
        //        int id = parameters.Get<int>("Id");
        //        return new ApiResponse<int>
        //        {
        //            Data = result,
        //            Success = true,
        //            ResponseCode = HttpStatusCode.OK,
        //            Message = "message"
        //        };
        //    }
        //}
        public async Task<ApiResponse<int>> AddDepartment(Department model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    await conn.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", model.Id);
                    parameters.Add("@DepartmentName", model.DepartmentName);

                    // assuming your SP returns Id + Message
                    var result = await conn.QueryFirstOrDefaultAsync<(int Id, string Message)>(
                        "usp_AddDepartment",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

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
            catch (Exception ex)
            {
               // _logger.LogError("Exception: " + ex.Message);
                return new ApiResponse<int>
                {
                    Data = 0,
                    Message = ResponseMessages.Exception,
                    ResponseCode = HttpStatusCode.InternalServerError,
                    Success = false
                };
            }
        }

        public async Task<Department> GetDepartmentById(int Id)
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", Id);

                var result = await conn.QuerySingleOrDefaultAsync<Department>(
                    "usp_GetDepartmentById",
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
                    "usp_DeleteDepartmentById",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
        }
        public async Task<ApiResponse<int>> CheckDuplicateDept(string DepartmentName)
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                var parameters = new DynamicParameters();
                //parameters.Add("@Id", Id);
                parameters.Add("@DepartmentName", DepartmentName);
                var result = await conn.QuerySingleOrDefaultAsync<ApiResponse<int>>(
                    "usp_CheckDuplicteDepartmentName",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return result;
            }
        }

    }
}
