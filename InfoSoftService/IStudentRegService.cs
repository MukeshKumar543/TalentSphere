//using System.Net;
//using InfoSoftCommon.ApiResponses;
//using InfoSoftAbstraction.IRepository;
//using InfoSoftAbstraction.IService;
//using InfoSoftModel;
//using InfoSoftRepository;


using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftService
{
    public interface IStudentRegService
    {
        Task<StudentRegModel> GetStudentById(int id);
        Task<ApiResponse<int>> AddStudent(StudentRegModel student);
    
        Task<ApiResponse<List<StudentRegModel>>> GetStudentById();


        
    }
}