using System.Data;
using System.Data.SqlTypes;

using InfoSoftModel;
using Microsoft.Data.SqlClient;
using Dapper;
using InfoSoftAbstraction.IRepository;
using System.Reflection;
using Microsoft.Extensions.Configuration;

namespace InfoSoftRepository
{
    public class SidebarMenuRepository : ISidebarMenuRepository
    {
        private readonly string _ConnectionString = string.Empty;
        public SidebarMenuRepository(IConfiguration configuratiion)
        {
            _ConnectionString = configuratiion.GetConnectionString("DefaultConnection");
        }

        public async Task<List<SidebarMenuModel>> GetSidebar()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    var parameters = new DynamicParameters();

                    var result = await conn.QueryAsync<SidebarMenuModel>(
                        "usp_GetSidebarMenu",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );
                    return result.ToList();

                }
            }
            catch(Exception ex)
            {
                throw;
            }
           
        }

        public async Task<int> AddSidebarMenu(SidebarMenuModel model)
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                await conn.OpenAsync();
                var queryParameter = new DynamicParameters();
                queryParameter.Add("Id", model.Id);
                queryParameter.Add("MenuName", model.MenuName);
                queryParameter.Add("DisplayName", model.DisplayName);
                queryParameter.Add("DisplayOrder", model.DisplayOrder);
                queryParameter.Add("CreatedBy", model.CreatedBy);

                var result = await conn.QuerySingleAsync<int>("usp_AddSidebarMenu",
                          queryParameter, commandType: CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<SidebarMenuModel> GetSidebarMenuById(int Id)
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", Id);

                var result = await conn.QuerySingleOrDefaultAsync<SidebarMenuModel>(
                    "usp_GetSidebarMenuById",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
        }
        //public async Task<Employee> DeleteById(int Id)
        //{
        //    using (SqlConnection conn = new SqlConnection(_ConnectionString))
        //    {
        //        var parameters = new DynamicParameters();
        //        parameters.Add("@Id", Id);

        //        var result = await conn.QuerySingleOrDefaultAsync<Employee>(
        //            "usp_DeleteById",
        //            parameters,
        //            commandType: CommandType.StoredProcedure
        //        );

        //        return result;
        //    }
        //}

    }
}
