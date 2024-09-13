using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;
using Tonarchy.MiniGame.Views;

namespace Tonarchy.MiniGame.Systems
{
    public class GetDrawsCompensation : IEcsInitSystem
    {
        private readonly UserRequests _userRequests;
        private readonly DrawHexagonsButton _drawHexagonsButton;

        private EcsPool<AvailableDraws> _availableDrawsPool;
        private EcsFilter _availableDrawsFilter;
        private EcsPool<SaveMark> _saveMarkPool;

        public GetDrawsCompensation(UserRequests userRequests, DrawHexagonsButton drawHexagonsButton)
        {
            _userRequests = userRequests;
            _drawHexagonsButton = drawHexagonsButton;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _availableDrawsPool = world.GetPool<AvailableDraws>();
            _saveMarkPool = world.GetPool<SaveMark>();

            _availableDrawsFilter = world.Filter<AvailableDraws>().End();

            GetBotFyre();
        }
        
        private async void GetBotFyre()
        {
            UserDTO answer = await _userRequests.GetUserInfo();
            
            OnComplete(answer);
        }
        
        private void OnComplete(UserDTO answer)
        {
            foreach (int availableDrawsEntity in _availableDrawsFilter)
            {
                ref AvailableDraws availableDraws = ref _availableDrawsPool.Get(availableDrawsEntity);
                availableDraws.AvaialbleDraw = answer.User.HexagonCompensation;
                int newEntity = _availableDrawsFilter.GetWorld().NewEntity();
                _saveMarkPool.Add(newEntity);
                _userRequests.ResetCompensation();
                _drawHexagonsButton.SetAvailableDraw(availableDraws.AvaialbleDraw);
            }
        }
    }
}