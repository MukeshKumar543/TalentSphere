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
    public class DoctorRepository : IDoctorRepository
    {

        private readonly string _ConnectionString = string.Empty;
        // private readonly ILogger<DepartmentService> _logger;
        // private readonly IUOW _uow;
        public DoctorRepository(IConfiguration configuratiion)
        {
            _ConnectionString = configuratiion.GetConnectionString("DefaultConnection");
        }

        public async Task<List<DoctorModel>> GetDoctor()
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                var parameters = new DynamicParameters();

                var result = await conn.QueryAsync<DoctorModel>(
                    "usp_GetDoctor",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return result.ToList();
            }
        }

        public async Task<ApiResponse<int>> AddDoctor(DoctorModel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    await conn.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@TenantId", model.TenantId);
                    parameters.Add("@FirstName", model.FirstName);
                    parameters.Add("@LastName", model.LastName);
                    parameters.Add("@DoctorCode", model.DoctorCode);
                     parameters.Add("@GenderId", model.GenderId);
                    parameters.Add("@DOB", model.DOB);
                    parameters.Add("@PhoneNumber", model.PhoneNumber);
                    parameters.Add("@Email", model.Email);
                    parameters.Add("@Address", model.Address);
                  //  parameters.Add("@SpecializationId", model.SpecializationId);

                    parameters.Add("@Qualification", model.Qualification);
                    parameters.Add("@ExperienceYears", model.ExperienceYears);
                    parameters.Add("@RegistrationNumber", model.RegistrationNumber);
                    parameters.Add("@ConsultationFee", model.ConsultationFee);
                    parameters.Add("@Bio", model.Bio);
                    parameters.Add("@ProfileImageUrl", model.ProfileImageUrl);

                   







                    // assuming your SP returns Id + Message
                    var result = await conn.QueryFirstOrDefaultAsync<(int Id, string Message)>(
                        "usp_AddDoctor",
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

        //public async Task<List<RoleModel>> GetUsersByRole(int RoleId)
        //{
        //    try
        //    {
        //        using (SqlConnection conn = new SqlConnection(_ConnectionString))
        //        {
        //            var parameters = new DynamicParameters();
        //            parameters.Add("@RoleId", RoleId);

        //            var result = await conn.QueryAsync<RoleModel>(
        //                "usp_GetUserByRole",
        //                parameters,
        //                commandType: CommandType.StoredProcedure
        //            );

        //            return result.ToList();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Exception bubble up to controller
        //        throw new Exception("Error fetching users by role: " + ex.Message);
        //    }
        //}
        public async Task<DoctorModel> GetDoctorById(int Id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", Id);

                    var result = await conn.QuerySingleOrDefaultAsync<DoctorModel>(
                        "usp_GetCountry",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result;
                }
            }
            catch (Exception ex)
            {
                // Exception bubble up to controller
                throw new Exception("Error fetching users by role: " + ex.Message);
            }
        }
        //public async Task<ApiResponse<int>> AssignRoles(RolesModel model)
        //{
        //    using (SqlConnection conn = new SqlConnection(_ConnectionString))
        //    {
        //        await conn.OpenAsync();

        //        int rowsAffected = 0;

        //        foreach (var role in model.SelectedRoles)
        //        {
        //            var queryParameter = new DynamicParameters();
        //            queryParameter.Add("Id", model.Id);
        //            queryParameter.Add("Name", role);
        //            queryParameter.Add("CreatedBy", model.CreatedBy);

        //            var result = await conn.ExecuteAsync("usp_AddRoles",
        //                        queryParameter, commandType: CommandType.StoredProcedure);

        //            rowsAffected += result;
        //        }

        //        // return rowsAffected;
        //        return new ApiResponse<int>
        //        {
        //            Success = rowsAffected > 0,
        //            Message = rowsAffected > 0 ? "Roles assigned successfully" : "No roles were assigned",
        //            Data = rowsAffected
        //        };
        //    }
        //}
    }
}
