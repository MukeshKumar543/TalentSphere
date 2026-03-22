//using System.Data;
//using System.Data.SqlClient;
//using Dapper;
//using InfoSoftAbstraction.IRepository;
//using InfoSoftCommon.ApiResponses;
//using InfoSoftModel;
//using Microsoft.Data.SqlClient;
//using Microsoft.Extensions.Configuration;
using System.Data;
using Dapper;
using InfoSoftAbstraction.IRepository;
using InfoSoftCommon.ApiResponses;
using InfoSoftModel;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace InfoSoftRepository
{
    public class BookDetailsRepository : IBookDetailsRepository
    {
        private readonly string _ConnectionString = string.Empty;
        public BookDetailsRepository(IConfiguration configuratiion)
        {
            _ConnectionString = configuratiion.GetConnectionString("DefaultConnection");
        }

        public async Task<List<BookDetailsModel>> GetBookDetails()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    var parameters = new DynamicParameters();

                    var result = await conn.QueryAsync<BookDetailsModel>(
                        "usp_GetBookDetails",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        public async Task<int> AddDepartment(Department model)
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                await conn.OpenAsync();
                var queryParameter = new DynamicParameters();
                queryParameter.Add("Id", model.Id);
                queryParameter.Add("DepartmentName", model.DepartmentName);

                var result = await conn.QuerySingleAsync<int>("usp_AddDepartment",
                          queryParameter, commandType: CommandType.StoredProcedure);
                return result;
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
        public async Task<ApiResponse<bool>> DeleteById(int Id, int isActive)
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", Id);
                parameters.Add("@IsActive", isActive);

                var result = await conn.QuerySingleOrDefaultAsync<ApiResponse<bool>>(
                    "usp_DeleteBookById",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
        }

    }
}
