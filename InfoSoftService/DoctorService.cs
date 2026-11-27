using System.Net;
using InfoSoftCommon.ApiResponses;
using InfoSoftAbstraction.IRepository;
using InfoSoftAbstraction.IService;
using InfoSoftModel;


namespace InfoSoftService
{
    public class DoctorService : IDoctorService     
    {
        private readonly IDoctorRepository _doctorRepository;
        public DoctorService(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }
        public async Task<ApiResponse<List<DoctorModel>>> GetDoctor()
        {
            var doctor = await _doctorRepository.GetDoctor();
            return new ApiResponse<List<DoctorModel>>
            {
                  ResponseCode = HttpStatusCode.OK,
                  Success = true,
                  Data = doctor,
                  Message = "Doctor list fetched successfully",
                  TotalCount = doctor.Count
            };
        }

        public async Task<ApiResponse<int>> AddDoctor(DoctorModel doctor)
        {
            return await _doctorRepository.AddDoctor(doctor);
        }

        //public async Task<List<RoleModel>> GetUsersByRole(int RoleId)
        //{
        //    return await _roleRepository.GetUsersByRole(RoleId);
        //}

        //public async Task<DoctorModel> GetDoctorById(int Id)
        //{
        //    return await _doctorRepository.GetDoctorById(Id);
        //}

        public async Task<ApiResponse<DoctorModel>> GetDoctorById(int Id)
        {
            var doctor = await _doctorRepository.GetDoctorById(Id);

            return new ApiResponse<DoctorModel>
            {
                Success = true,
                ResponseCode = HttpStatusCode.OK,
                Data = doctor,
                Message = "Doctor fetched successfully"
            };
        }



        //public async Task<ApiResponse<int>> AssignRoles(RolesModel roles)
        //{
        //    return  await _roleRepository.AssignRoles(roles);

        //}
    }
}
