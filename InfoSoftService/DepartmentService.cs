using System.Net;
using InfoSoftCommon.ApiResponses;
using InfoSoftAbstraction.IRepository;
using InfoSoftAbstraction.IService;
using InfoSoftModel;


namespace InfoSoftService
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;
        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }
        public async Task<ApiResponse<List<Department>>> GetDepartment()
        {
            var departments = await _departmentRepository.GetDepartment();
            return new ApiResponse<List<Department>>
            {
                ResponseCode = HttpStatusCode.OK,
                Success = true,
                Data = departments,
                Message = "Department list fetched successfully",
                TotalCount = departments.Count
            };
        }

        public async Task<ApiResponse<int>> AddDepartment(Department department)
        {
            return await _departmentRepository.AddDepartment(department);
        }

        public async Task<Department> GetDepartmentById(int Id)
        {
            return await _departmentRepository.GetDepartmentById(Id);
        }

        public async Task<ApiResponse<bool>> DeleteById(int id, bool isActive)
        {
            return await _departmentRepository.DeleteById(id,  isActive);
        }
        public async Task<ApiResponse<int>> CheckDuplicateDept(string DepartmentName)
        {
            return await _departmentRepository.CheckDuplicateDept(DepartmentName);
        }
    }
}
