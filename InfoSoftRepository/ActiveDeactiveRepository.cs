using System.Data;
using System.Net;
using Dapper;
using InfoSoftCommon.ApiResponses;
using InfoSoftAbstraction.IRepository;
using InfoSoftModel;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace InfoSoftRepository
{
    public class ActiveDeactiveRepository : IActiveDeactiveRepository
    {
        private readonly string _ConnectionString = string.Empty;
        public ActiveDeactiveRepository(IConfiguration configuratiion)
        {
            _ConnectionString = configuratiion.GetConnectionString("DefaultConnection");
        }

       
        public async Task<ApiResponse<bool>> DeleteById(ActiveDeactiveModel model)
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", model.id);
                parameters.Add("@IsActive", model.isActive);
                parameters.Add("@TableName ", model.TableName);

                var result = await conn.QuerySingleOrDefaultAsync<ApiResponse<bool>>(
                    "usp_ActiveDeactiveById",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
        }

    }
}
