using Cysharp.Threading.Tasks;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Services.Infrastructure;

namespace Tonarchy.MiniGame.Services.Implementation
{
    public class UserService : IUserService
    {
        private UserRequests _userRequests;

        public UserService(UserRequests userRequests)
        {
            _userRequests = userRequests;
        }
        
        public UniTask<UserDTO> AddIncome(int newIncome)
        {
            return _userRequests.AddIncome(newIncome);
        }
    }
}