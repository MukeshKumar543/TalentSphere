using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IService
{
    public interface IBookDetailsService
    {
       
        Task<ApiResponse<List<BookDetailsModel>>> GetBookDetails();
        //Task<int> AddDepartment(BookDetailsModel book);
        //Task<Department> GetDepartmentById(int Id);
        Task<ApiResponse<bool>> DeleteById(int Id, int isActive);

    }
}
