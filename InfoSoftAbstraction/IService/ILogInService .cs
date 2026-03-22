using InfoSoftModel;

namespace InfoSoftAbstraction.IService
{
    public interface ILogInService
    {
        Task<LogInModel> GetLogin(LogInModel login);
        Task<int> AddUser(LogInModel user);
        Task<int> ForgotPassword(LogInModel user);
        
    }
}
