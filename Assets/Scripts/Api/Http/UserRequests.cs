using Cysharp.Threading.Tasks;
using Requests;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Api.Http.Utils;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Api.Http
{
    public class UserRequests : RequestsBase
    {
        private const string Root = "user";
        private readonly string _uri = UrlBuilder.GetURL();
        private readonly string _getUserInfo = $"{Root}/";
        private readonly string _postResetBalance = $"{Root}/reset";
        private readonly string _postAddIncome = $"{Root}/{{0}}";
        private readonly string _postSetBalance = $"{Root}/set/{{0}}";
        private readonly string _getCompensation = $"{Root}/compensation";
        private readonly string _resetCompensation = $"{Root}/compensation";
        private ConnectionErrorView _connectionErrorView;

        public UserRequests(IMiniAppApi miniApp, ConnectionErrorView connectionErrorView)
            : base(miniApp)
        {
            _connectionErrorView = connectionErrorView;
        }

        public async UniTask<UserDTO> GetUserInfo()
        {
            var url = _uri + _getUserInfo;
            var headers = GetAuthHeader();

            var answer = await Request.Get<UserDTO>(url, _connectionErrorView, headers);

            return answer;
        }

        public async UniTask<UserDTO> AddIncome(int newIncome)
        {
            var url = _uri + string.Format(_postAddIncome, newIncome);
            var headers = GetAuthHeader();
            var answer = await Request.Post<int, UserDTO>(
                url,
                newIncome,
                _connectionErrorView,
                headers
            );
            return answer;
        }

        public async UniTask<User> SetBalance(int amount)
        {
            var url = _uri + string.Format(_postSetBalance, amount);
            var headers = GetAuthHeader();
            var answer = await Request.Post<User>(url, _connectionErrorView, headers: headers);
            return answer;
        }

        public async UniTask<User> ResetBalance()
        {
            var url = _uri + _postResetBalance;
            var headers = GetAuthHeader();
            var answer = await Request.Post<User>(url, _connectionErrorView, headers: headers);
            return answer;
        }

        public async UniTask<int> GetCompensation()
        {
            var url = _uri + _getCompensation;
            var headers = GetAuthHeader();
            var answer = await Request.Get<int>(url, _connectionErrorView, headers: headers);
            return answer;
        }

        public async UniTask<User> ResetCompensation()
        {
            var url = _uri + _resetCompensation;
            var headers = GetAuthHeader();
            var answer = await Request.Post<User>(url, _connectionErrorView, headers: headers);

            return answer;
        }
    }
}
