using Cysharp.Threading.Tasks;
using Tonarchy.MiniGame.Api.Http.DTO;

namespace Tonarchy.MiniGame.Services.Infrastructure
{
    public interface IUserService
    {
        UniTask<UserDTO> AddIncome(int newIncome);
    }
}