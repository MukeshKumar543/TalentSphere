using InfoSoftModel;

namespace InfoSoftAbstraction.IRepository
    {
        public interface ILogInRepository
        {
            Task<LogInModel> GetLogin(LogInModel login);
            Task<int> AddUser(LogInModel user);
            Task<int> ForgotPassword(LogInModel user);
        
        }
}
