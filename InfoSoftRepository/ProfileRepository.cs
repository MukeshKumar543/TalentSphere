using System.Data;
using Dapper;
using InfoSoftAbstraction.IRepository;
using InfoSoftModel;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace InfoSoftRepository
{
    public class ProfileRepository : IProfileRepository
    {
        private readonly string _ConnectionString = string.Empty;
        public ProfileRepository(IConfiguration configuratiion)
        {
            _ConnectionString = configuratiion.GetConnectionString("DefaultConnection");
        }



        public async Task<int> AddProfile(ProfileModel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    await conn.OpenAsync();
                    var queryParameter = new DynamicParameters();

                    //queryParameter.Add("Id", model.Id);
                    queryParameter.Add("UserEmail", model.UserEmail);
                    queryParameter.Add("FullName", model.FullName);
                    queryParameter.Add("Email", model.Email);
                    queryParameter.Add("PhoneNo", model.PhoneNo);
                    queryParameter.Add("ProfileImage", model.ProfileImagePath);
                    queryParameter.Add("IsAdmin", model.IsAdmin);
                    queryParameter.Add("CreatedBy", model.CreatedBy);

                    var result = await conn.QuerySingleOrDefaultAsync<int>("usp_AddProfile",
                              queryParameter, commandType: CommandType.StoredProcedure);
                    return result;
                }
            }
            catch(Exception ex)
            {
                throw;
            }
           
        }
        public async Task<ProfileModel> GetProfileById(int Id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", Id);

                    var result = await conn.QuerySingleOrDefaultAsync<ProfileModel>(
                        "usp_GetProfileById",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result;
                }
            }
            catch(Exception ex)
            {
                throw;
            }
            
        }
        //public async Task<Department> DeleteById(int Id)
        //{
        //    using (SqlConnection conn = new SqlConnection(_ConnectionString))
        //    {
        //        var parameters = new DynamicParameters();
        //        parameters.Add("@Id", Id);

        //        var result = await conn.QuerySingleOrDefaultAsync<Department>(
        //            "usp_DeleteDepartmentById",
        //            parameters,
        //            commandType: CommandType.StoredProcedure
        //        );

        //        return result;
        //    }
        //}

    }
}
