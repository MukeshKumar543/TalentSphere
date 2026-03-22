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
    public class SidebarMenuItemRepository : ISidebarMenuItemRepository
    {
        private readonly string _ConnectionString = string.Empty;
        public SidebarMenuItemRepository(IConfiguration configuratiion)
        {
            _ConnectionString = configuratiion.GetConnectionString("DefaultConnection");
        }

        public async Task<List<SidebarMenuItemModel>> GetSidebar()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    var parameters = new DynamicParameters();

                    var result = await conn.QueryAsync<SidebarMenuItemModel>(
                        "usp_SidebarMenuItem",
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
        public async Task<List<SidebarMenuItemModel>> MenuDropdown()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    var parameters = new DynamicParameters();

                    var result = await conn.QueryAsync<SidebarMenuItemModel>(
                        "usp_SidebarMenudropdown",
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

        public async Task<ApiResponse<int>> AddSidebarMenuItem(SidebarMenuItemModel model)
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                await conn.OpenAsync();
                var queryParameter = new DynamicParameters();
                if (model.ParentId == 0)
                {
                    model.ParentId = null;
                    model.MenuName = model.DisplayName;
                }
                queryParameter.Add("Id", model.Id);
                queryParameter.Add("MenuName", model.MenuName);
                queryParameter.Add("DisplayName", model.DisplayName);
                queryParameter.Add("ControllerName", model.ControllerName);
                queryParameter.Add("ActionName", model.ActionName);
                queryParameter.Add("DisplayOrder", model.DisplayOrder);
                queryParameter.Add("ParentId", model.ParentId);
                queryParameter.Add("CreatedBy", model.CreatedBy);

                var result = await conn.QuerySingleAsync<(int Id, string Message)>("usp_AddSidebarMenuItem",
                          queryParameter, commandType: CommandType.StoredProcedure);
                //return result;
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
        public async Task<SidebarMenuItemModel> GetSidebarMenuItemById(int Id)
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", Id);

                var result = await conn.QuerySingleOrDefaultAsync<SidebarMenuItemModel>(
                    "usp_GetSidebarMenuItemById",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
        }
        public async Task<List<SidebarMenuItemModel>> GetSidebarByRoleAsync(int RoleId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    var parameters = new DynamicParameters();
                    
                    parameters.Add("@RoleId", RoleId);
                    var result = await conn.QueryAsync<SidebarMenuItemModel>(
                        "usp_GetMenuPermissionByRole",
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
        public async Task<List<SidebarMenuItemModel>> GetMenudata()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    var parameters = new DynamicParameters();

                    var result = await conn.QueryAsync<SidebarMenuItemModel>(
                        "usp_SidebarMenuItem",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );
                    var menuList = result.ToList();
                    var lookup = menuList.ToLookup(m => m.ParentId); 
                    foreach (var menu in menuList)
                    {
                        menu.Children = lookup[menu.Id].ToList();
                    }
                    return menuList.Where(m => m.ParentId == null).ToList();

                }
            }
            catch (Exception ex)
            {
                throw;
            }

        }
        public async Task<ApiResponse<int>> SubmitPermission(PermissionRequest model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    await conn.OpenAsync();

                    int lastInsertedId = 0;
                    string lastMessage = string.Empty;

                    foreach (var menuId in model.MenuIds)
                    {
                        var queryParameter = new DynamicParameters();
                        queryParameter.Add("MenuId", menuId);
                        queryParameter.Add("RoleId", model.RoleId);
                        queryParameter.Add("CreatedBy", model.CreatedBy);

                        var result = await conn.QueryFirstOrDefaultAsync<(int Id, string Message)>(
                            "usp_SavePermissionRequest",
                            queryParameter,
                            commandType: CommandType.StoredProcedure
                        );

                        if (result.Id <= 0)
                        {
                            // If any insert fails, return immediately
                            return new ApiResponse<int>
                            {
                                Data = result.Id,
                                Message = result.Message ?? ResponseMessages.RecordNotFond,
                                ResponseCode = HttpStatusCode.BadRequest,
                                Success = false
                            };
                        }

                        // Keep track of the last success
                        lastInsertedId = result.Id;
                        lastMessage = result.Message;
                    }

                    return new ApiResponse<int>
                    {
                        Data = lastInsertedId,
                        Message = lastMessage ?? ResponseMessages.SuccessMessage,
                        ResponseCode = HttpStatusCode.OK,
                        Success = true
                    };
                }
            }
            catch (Exception ex)
            {
                // Log the error properly (replace Console.WriteLine with a logger in production)
                Console.WriteLine($"Error: {ex}");

                return new ApiResponse<int>
                {
                    Success = false,
                    Message = "An error occurred while saving permissions.",
                    ResponseCode = HttpStatusCode.InternalServerError
                };
            }
        }


        public async Task<int> AssignRole(RolesModel model)
        {
            using (SqlConnection conn = new SqlConnection(_ConnectionString))
            {
                await conn.OpenAsync();

                int rowsAffected = 0;

                foreach (var role in model.SelectedRoles)
                {
                    var queryParameter = new DynamicParameters();
                    queryParameter.Add("Id", model.Id);
                    queryParameter.Add("Name", role); 
                    queryParameter.Add("CreatedBy", model.CreatedBy);

                    var result = await conn.ExecuteAsync("usp_AddRoles",
                                queryParameter, commandType: CommandType.StoredProcedure);

                    rowsAffected += result;
                }

                return rowsAffected;
            }
        }
        public async Task<List<LogInModel>> GetAllUsers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    var parameters = new DynamicParameters();

                    var result = await conn.QueryAsync<LogInModel>(
                        "usp_SidebarMenuItem",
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
