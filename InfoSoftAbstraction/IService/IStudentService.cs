using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IService
{
    public interface IStudentService
    {
       
        Task<ApiResponse<List<StudentRegModel>>> GetStudentReg();
        Task<ApiResponse<int>> AddStudent(StudentRegModel student);
        Task<StudentRegModel> GetStudentById(int Id);
        Task<ApiResponse<int>> DeleteStudentById(int Id);
    
    }

}