using InfoSoftAbstraction.IRepository;
using InfoSoftAbstraction.IService;
using InfoSoftModel;

namespace InfoSoftService
{
    public class LogInService : ILogInService
    {
        private readonly ILogInRepository _loginRepository;
        public LogInService(ILogInRepository loginRepository)
        {
            this._loginRepository =loginRepository;
        }
        public async Task<LogInModel> GetLogin(LogInModel login)
        {
            return await _loginRepository.GetLogin(login);
        }
        public async Task<int> AddUser(LogInModel user)
        {
            return await _loginRepository.AddUser(user);
        }
        public async Task<int> ForgotPassword(LogInModel user)
        {
            return await _loginRepository.ForgotPassword(user);
        }

    }
}
