using System.Net;
using InfoSoftCommon.ApiResponses;
using InfoSoftAbstraction.IRepository;
using InfoSoftAbstraction.IService;
using InfoSoftModel;


namespace InfoSoftService
{
    public class CountryService : ICountryService
    {
        private readonly ICountryRepository _countryRepository;
        public CountryService(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }
        public async Task<ApiResponse<List<CountryModel>>> GetCountry()
        {
            var country = await _countryRepository.GetCountry();
            return new ApiResponse<List<CountryModel>>
            {
                  ResponseCode = HttpStatusCode.OK,
                  Success = true,
                  Data = country,
                  Message = "Country list fetched successfully",
                  TotalCount = country.Count
            };
        }

        public async Task<ApiResponse<int>> AddCountry(CountryModel country)
        {
            return await _countryRepository.AddCountry(country);
        }

        //public async Task<List<RoleModel>> GetUsersByRole(int RoleId)
        //{
        //    return await _roleRepository.GetUsersByRole(RoleId);
        //}

        public async Task<CountryModel> GetCountryById(int Id)
        {
            return await _countryRepository.GetCountryById(Id);
        }
        //public async Task<ApiResponse<int>> AssignRoles(RolesModel roles)
        //{
        //    return  await _roleRepository.AssignRoles(roles);

        //}
    }
}
