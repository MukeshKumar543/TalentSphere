using InfoSoftAbstraction.IRepository;
using InfoSoftAbstraction.IService;
using InfoSoftCommon.ApiResponses;
using InfoSoftModel;
using InfoSoftRepository;
using System.Net;

namespace InfoSoftService
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        
       

        public async Task<ApiResponse<List<StudentRegModel>>> GetStudentReg()
        {
            var country = await _studentRepository.GetStudentReg();
            return new ApiResponse<List<StudentRegModel>>
            {
                ResponseCode = HttpStatusCode.OK,
                Success = true,
                Data = country,
                Message = "Student list fetched successfully",
                TotalCount = country.Count
            };
        }
        public async Task<ApiResponse<int>> AddStudent(StudentRegModel student)
        {
            return await _studentRepository.AddStudent(student);
        }
        public async Task<StudentRegModel> GetStudentById(int Id)
        {
            return await _studentRepository.GetStudentById(Id);
        }

        public async Task<ApiResponse<int>> DeleteStudentById(int Id)
        {
            return await _studentRepository.DeleteStudentById(Id);
        }
    }
}