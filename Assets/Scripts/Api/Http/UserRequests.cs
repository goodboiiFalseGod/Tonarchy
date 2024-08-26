using Cysharp.Threading.Tasks;
using Requests;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Api.Http.Utils;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;

namespace Tonarchy.MiniGame.Api.Http
{
    public class UserRequests : RequestsBase
    {
        private const string Root = "user";
        private readonly string _uri = UrlBuilder.GetURL();
        private readonly string _getUserInfo = $"{Root}/";
        private readonly string _postNewAmount = $"{Root}/{{0}}";
        private readonly string _postResetBalance = $"{Root}/reset";

        public UserRequests(IMiniAppApi miniApp)
            : base(miniApp) { }

        public async UniTask<UserDTO> GetUserInfo()
        {
            var url = _uri + _getUserInfo;
            var headers = GetAuthHeader();

            var answer = await Request.Get<UserDTO>(url, headers);

            return answer;
        }

        public async UniTask<UserDTO> AddIncome(int newIncome)
        {
            var url = _uri + string.Format(_postNewAmount, newIncome);
            var headers = GetAuthHeader();
            var answer = await Request.Post<int, UserDTO>(url, newIncome, headers);
            return answer;
        }

        public async UniTask<User> ResetBalance()
        {
            var url = _uri + _postResetBalance;
            var headers = GetAuthHeader();
            var answer = await Request.Post<User>(url, headers);
            return answer;
        }
    }
}
