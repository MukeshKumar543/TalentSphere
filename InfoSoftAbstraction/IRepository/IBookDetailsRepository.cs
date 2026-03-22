using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IRepository
{
    public interface IBookDetailsRepository
    {
        Task<List<BookDetailsModel>> GetBookDetails();
        //Task<int> AddDepartment(Department employee);
        //Task<Department> GetDepartmentById(int Id);
        Task<ApiResponse<bool>> DeleteById(int Id, int isActive);

    }
}
