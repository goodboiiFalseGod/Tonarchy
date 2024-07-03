using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Requests;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Api.Http.Utils;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;

namespace Tonarchy.MiniGame.Api.Http
{
    public class BalanceRequests : RequestsBase
    {
        private const string Root = "balance";
        private readonly string _uri = UrlBuilder.GetURL();

        private readonly string _getTapsToOpen = $"{Root}/tapsToOpen";

        private readonly string _getFilthCooldown = $"{Root}/FilthCooldown";
        private readonly string _getFilthAppearSpeed = $"{Root}/FilthAppearSpeed";
        private readonly string _getTapsToRemoveFilth = $"{Root}/TapsToRemoveFilth";
        private readonly string _getFilthImpactOnSubjects = $"{Root}/FilthImpactOnSubjects";
        private readonly string _getSubjectsIncome = $"{Root}/SubjectsIncome";
        private readonly string _getMaxSubjectsPerHexLvl = $"{Root}/MaxSubjectsPerHexLvl";
        private readonly string _getAoIncomeCoefficient = $"{Root}/AoIncomeCoefficient";
        private readonly string _getSubjectsToAo = $"{Root}/SubjectsToAo";
        private readonly string _getMaxAoPerHexLvl = $"{Root}/MaxAoPerHexLvl";
        private readonly string _getAoToLvlUp = $"{Root}/AoToLvlUp";
        private readonly string _getHeroStats = $"{Root}/HeroStats";

        public BalanceRequests(IMiniAppApi miniApp)
            : base(miniApp) { }

        public async UniTask<List<TabsToOpenDTO>> GetTapsToOpen()
        {
            var url = _uri + _getTapsToOpen;
            var headers = GetAuthHeader();
            var answer = await Request.Get<List<TabsToOpenDTO>>(url, headers);
            return answer;
        }

        public async UniTask<List<FilthCooldownDTO>> GetFilthCooldown()
        {
            var url = _uri + _getFilthCooldown;
            var headers = GetAuthHeader();
            var answer = await Request.Get<List<FilthCooldownDTO>>(url, headers);
            return answer;
        }

        public async UniTask<List<FilthAppearSpeedDTO>> GetFilthAppearSpeed()
        {
            var url = _uri + _getFilthAppearSpeed;
            var headers = GetAuthHeader();
            var answer = await Request.Get<List<FilthAppearSpeedDTO>>(url, headers);
            return answer;
        }

        public async UniTask<List<TapsToRemoveFilthDTO>> GetTapsToRemoveFilth()
        {
            var url = _uri + _getTapsToRemoveFilth;
            var headers = GetAuthHeader();
            var answer = await Request.Get<List<TapsToRemoveFilthDTO>>(url, headers);
            return answer;
        }

        public async UniTask<List<FilthImpactOnSubjectsDTO>> GetFilthImpactOnSubjects()
        {
            var url = _uri + _getFilthImpactOnSubjects;
            var headers = GetAuthHeader();
            var answer = await Request.Get<List<FilthImpactOnSubjectsDTO>>(url, headers);
            return answer;
        }

        public async UniTask<List<SubjectsIncomeDTO>> GetSubjectsIncome()
        {
            var url = _uri + _getSubjectsIncome;
            var headers = GetAuthHeader();
            var answer = await Request.Get<List<SubjectsIncomeDTO>>(url, headers);
            return answer;
        }

        public async UniTask<List<MaxSubjectsPerHexLvlDTO>> GetMaxSubjectsPerHexLvl()
        {
            var url = _uri + _getMaxSubjectsPerHexLvl;
            var headers = GetAuthHeader();
            var answer = await Request.Get<List<MaxSubjectsPerHexLvlDTO>>(url, headers);
            return answer;
        }

        public async UniTask<List<AoIncomeCoefficientDTO>> GetAoIncomeCoefficient()
        {
            var url = _uri + _getAoIncomeCoefficient;
            var headers = GetAuthHeader();
            var answer = await Request.Get<List<AoIncomeCoefficientDTO>>(url, headers);
            return answer;
        }

        public async UniTask<List<SubjectsToAoDTO>> GetSubjectsToAo()
        {
            var url = _uri + _getSubjectsToAo;
            var headers = GetAuthHeader();
            var answer = await Request.Get<List<SubjectsToAoDTO>>(url, headers);
            return answer;
        }

        public async UniTask<List<MaxAoPerHexLvlDTO>> GetMaxAoPerHexLvl()
        {
            var url = _uri + _getMaxAoPerHexLvl;
            var headers = GetAuthHeader();
            var answer = await Request.Get<List<MaxAoPerHexLvlDTO>>(url, headers);
            return answer;
        }

        public async UniTask<List<AoToLvlUpDTO>> GetAoToLvlUp()
        {
            var url = _uri + _getAoToLvlUp;
            var headers = GetAuthHeader();
            var answer = await Request.Get<List<AoToLvlUpDTO>>(url, headers);
            return answer;
        }

        public async UniTask<List<HeroStatsDTO>> GetHeroStats()
        {
            var url = _uri + _getHeroStats;
            var headers = GetAuthHeader();
            var answer = await Request.Get<List<HeroStatsDTO>>(url, headers);
            return answer;
        }
    }
}
