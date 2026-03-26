using System.Data;
using System.Net;
using Dapper;
using InfoSoftAbstraction.IRepository;
using InfoSoftCommon.ApiResponses;
using InfoSoftModel;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
//using InfoSoftCrudExpression.DataAccessLayer;

namespace InfoSoftRepository
{
    public class GuestPageRepository : IGuestPageRepository
    {
        private readonly string _ConnectionString = string.Empty;
        // private readonly ILogger<GuestPageService> _logger;
        //private readonly IUOW _uow;
        public GuestPageRepository(IConfiguration configuratiion)
        {
            _ConnectionString = configuratiion.GetConnectionString("DefaultConnection");
        }

        public async Task<List<GuestPageModel>> GetAllGuest()
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                var parameters = new DynamicParameters();

                var result = await conn.QueryAsync<GuestPageModel>(
                    "usp_GetGuest",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return result.ToList();
            }
        }

        public async Task<ApiResponse<int>> AddGuest(GuestPageModel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    await conn.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", model.Id);
                    parameters.Add("@FullName ", model.FullName);
                    parameters.Add("@Amount", model.Amount);
                    parameters.Add("@Address", model.Address);

                    // assuming your SP returns Id + Message
                    var result = await conn.QueryFirstOrDefaultAsync<(int Id, string Message)>(
                        "sp_SaveGuest",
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

        ////public async Task<List<RoleModel>> GetUsersByRole(int RoleId)
        ////{
        ////    try
        ////    {
        ////        using (SqlConnection conn = new SqlConnection(_ConnectionString))
        ////        {
        ////            var parameters = new DynamicParameters();
        ////            parameters.Add("@RoleId", RoleId);

        ////            var result = await conn.QueryAsync<RoleModel>(
        ////                "usp_GetUserByRole",
        ////                parameters,
        ////                commandType: CommandType.StoredProcedure
        ////            );

        ////            return result.ToList();
        ////        }
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        // Exception bubble up to controller
        ////        throw new Exception("Error fetching users by role: " + ex.Message);
        ////    }
        ////}
        //public async Task<StateModel> GetStateById(int Id)
        //{
        //    try
        //    {
        //        using (SqlConnection conn = new SqlConnection(_ConnectionString))
        //        {
        //            var parameters = new DynamicParameters();
        //            parameters.Add("@Id", Id);

        //            var result = await conn.QuerySingleOrDefaultAsync<StateModel>(
        //                "usp_GetState",
        //                parameters,
        //                commandType: CommandType.StoredProcedure
        //            );

        //            return result;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Exception bubble up to controller
        //        throw new Exception("Error fetching users by role: " + ex.Message);
        //    }
        //}

        //public async Task<ApiResponse<bool>> DeleteById(int Id, bool isActive)
        //{
        //    using (SqlConnection conn = new SqlConnection(_ConnectionString))
        //    {
        //        var parameters = new DynamicParameters();
        //        parameters.Add("@Id", Id);
        //        parameters.Add("@IsActive", isActive);

        //        var result = await conn.QuerySingleOrDefaultAsync<ApiResponse<bool>>(
        //            "usp_DeleteDepartmentById",
        //            parameters,
        //            commandType: CommandType.StoredProcedure
        //        );

        //        return result;
        //    }
        //}
    }
}
