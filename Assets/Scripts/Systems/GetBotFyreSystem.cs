using Components;
using Cysharp.Threading.Tasks;
using Leopotam.EcsLite;
using SevenBoldPencil.EasyEvents;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class GetBotFyreSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly FyreCurrencyView _fyreCurrencyView;
        private readonly UserRequests _userRequests;

        private EcsFilter _fyreFilter;
        private EcsPool<FyreCurrency> _fyreCurrencyPool;
        private EcsPool<SaveMark> _saveMarkPool;

        public GetBotFyreSystem(UserRequests userRequests, FyreCurrencyView fyreCurrencyView)
        {
            _userRequests = userRequests;
            _fyreCurrencyView = fyreCurrencyView;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _fyreCurrencyPool = world.GetPool<FyreCurrency>();
            _saveMarkPool = world.GetPool<SaveMark>();
            _fyreFilter = world.Filter<FyreCurrency>().Inc<Global>().End();

            GetBotFyre();
        }

        public void Run(IEcsSystems systems)
        {
            EventsBus eventsBus = systems.GetShared<SharedData>().EventsBus;
            
            if (!eventsBus.HasEventSingleton(out ApplicationPaused eventBody))
            {
                return;
            }

            if (eventBody.Paused)
            {
                return;
            }

            GetBotFyre();
        }

        private async void GetBotFyre()
        {
            // Получаем результат задачи
            UserDTO answer = await _userRequests.GetUserInfo();

            // Передаем результат в OnComplete
            OnComplete(answer);
        }
        
        private void OnComplete(UserDTO answer)
        {
            foreach (int fyreEntity in _fyreFilter)
            {
                ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Get(fyreEntity);
                fyreCurrency.Currency += (int)answer.User.QuestFyre;
                int newEntity = _fyreFilter.GetWorld().NewEntity();
                _saveMarkPool.Add(newEntity);
                _userRequests.ResetBalance();
                _fyreCurrencyView.SetCurrency(fyreCurrency.Currency);
            }
        }
    }
}