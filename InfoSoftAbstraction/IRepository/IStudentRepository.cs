using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IRepository
{
    public interface IStudentRepository
    {
        Task<List<StudentRegModel>> GetStudentReg();

        // Add Student
        Task<ApiResponse<int>> AddStudent(StudentRegModel student);

        //Get Student By Id
        Task<StudentRegModel> GetStudentById(int Id);


        // Delete Student
        Task<ApiResponse<int>> DeleteStudentById(int id);

    }
   

      
 }
