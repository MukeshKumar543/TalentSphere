using InfoSoftCommon.ApiResponses;
using InfoSoftModel;

namespace InfoSoftAbstraction.IService
{
    public interface IDoctorService
    {
        Task<ApiResponse<int>> AddDoctor(DoctorModel doctor);
        Task<ApiResponse<List<DoctorModel>>> GetDoctor();
        Task<ApiResponse<DoctorModel>> GetDoctorById(int Id);


        

       
    }
}
