using System.Net;
using InfoSoftAbstraction.IRepository;
using InfoSoftAbstraction.IService;
using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftService
{
    public class BookDetailsService : IBookDetailsService
    {
        private readonly IBookDetailsRepository _bookDetailsRepository;
        public BookDetailsService(IBookDetailsRepository bookDetailsRepository)
        {
            _bookDetailsRepository = bookDetailsRepository;
        }
        public async Task<ApiResponse<List<BookDetailsModel>>> GetBookDetails()
        {
            var book = await _bookDetailsRepository.GetBookDetails();
            return new ApiResponse<List<BookDetailsModel>>
            {
                ResponseCode = HttpStatusCode.OK,
                Success = true,
                Data = book,
                Message = "Book list fetched successfully",
                TotalCount = book.Count
            };
        }

        //public async Task<int> AddDepartment(Department department)
        //{
        //    return await _departmentRepository.AddDepartment(department);
        //}

        //public async Task<Department> GetDepartmentById(int Id)
        //{
        //    return await _departmentRepository.GetDepartmentById(Id);
        //}

        public async Task<ApiResponse<bool>> DeleteById(int id, int isActive)
        {
            return await _bookDetailsRepository.DeleteById(id, isActive);
        }
    }
}
