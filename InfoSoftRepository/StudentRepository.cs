using Dapper;
using InfoSoftAbstraction.IRepository;
using InfoSoftCommon.ApiResponses;
using InfoSoftModel;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq.Expressions;
using System.Net;
using System.Text.Json.Nodes;

namespace InfoSoftRepository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly string _ConnectionString = string.Empty;
        public StudentRepository(IConfiguration configuratiion)
        {
            _ConnectionString = configuratiion.GetConnectionString("DefaultConnection");
        }
        public async Task<List<StudentRegModel>> GetStudentReg()
        {
            List<StudentRegModel> students = new List<StudentRegModel>();

            using (SqlConnection con = new SqlConnection(_ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("usp_GetStudent", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    StudentRegModel student = new StudentRegModel();

                    student.StudentId = Convert.ToInt32(dr["StudentId"]);
                    student.RollNo = Convert.ToInt32(dr["RollNo"]);
                    student.FullName = dr["FullName"].ToString();
                    student.FatherName = dr["FatherName"].ToString();
                    student.DateBirth = Convert.ToDateTime(dr["DateBirth"]).ToString();
                    student.MobileNo = dr["MobileNo"].ToString();
                    student.EmailId = dr["EmailId"].ToString();
                    student.Gender = dr["Gender"].ToString();
                    student.Department = dr["Department"].ToString();
                    student.Course = dr["Course"].ToString();
                    student.ProfilepicturePath = dr["ProfilepicturePath"].ToString();
                    student.City = dr["City"].ToString();
                    student.Address = dr["Address"].ToString();

                    student.IsActive = Convert.ToInt32(dr["IsActive"]);
                    student.IsDeleted = Convert.ToInt32(dr["IsDeleted"]);

                    students.Add(student);
                }

                con.Close();
            }

            return students;
        }
         


        public async Task<ApiResponse<int>> AddStudent(StudentRegModel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    await conn.OpenAsync();

                    var parameters = new DynamicParameters();

                    parameters.Add("@RollNo", model.RollNo);
                    parameters.Add("@FullName", model.FullName);
                    parameters.Add("@FatherName", model.FatherName);
                    parameters.Add("@DateBirth", model.DateBirth);
                    parameters.Add("@MobileNo", model.MobileNo);
                    parameters.Add("@EmailId", model.EmailId);
                    parameters.Add("@Gender", model.Gender);
                    parameters.Add("@Department", model.Department);
                    parameters.Add("@Course", model.Course);
                    parameters.Add("@ProfilePicture", model.ProfilepicturePath);
                    parameters.Add("@City", model.City);
                    parameters.Add("@Address", model.Address);
                    //parameters.Add("@IsActive", model.IsActive);
                    //parameters.Add("@IsDeleted", model.IsDeleted);
                    parameters.Add("@CreatedBy", model.CreatedBy ?? 0);
                    parameters.Add("@UpdatedBy", model.UpdatedBy);
                    // assuming your SP returns Id + Message
                    var result = await conn.QueryFirstOrDefaultAsync<(int Id, string Message)>(
                        "usp_AddUpdateStudent",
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
                return new ApiResponse<int>
                {
                    Data = 0,
                    Message = ResponseMessages.Exception,
                    ResponseCode = HttpStatusCode.InternalServerError,
                    Success = false
                };
            }

        }
        public async Task<StudentRegModel> GetStudentById(int Id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@StudentId", Id);

                    var result = await conn.QuerySingleOrDefaultAsync<StudentRegModel>(
                        "usp_GetStudent",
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

        public async Task<ApiResponse<int>> DeleteStudentById(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@StudentId", id);
                    parameters.Add("@Mode", 1);


                    var result = await conn.QuerySingleOrDefaultAsync<(int Id, string Message)>(
                        "usp_GetStudent",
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
                return new ApiResponse<int>
                {
                    Data = 0,
                    Message = ResponseMessages.Exception,
                    ResponseCode = HttpStatusCode.InternalServerError,
                    Success = false
                };
            }

        }


    }
}
