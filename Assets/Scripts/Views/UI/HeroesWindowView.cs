using System;
using System.Collections.Generic;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Api.Telegram;
using Tonarchy.MiniGame.Api.Telegram.DTO;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;
using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
    public class HeroesWindow : MonoBehaviour
    {
        public event Action<HeroDTO> OnHeroClick;
        public GameObject Target => _target;
        
        [SerializeField] private GameObject _target;
        [SerializeField] private HeroView _heroViewPrefab;
        [SerializeField] private GameObject _heroesContent;
        [SerializeField] private GameObject _unavailableHeroesContent;
        [SerializeField] private Button _inviteButton;
        
        private List<HeroView> _heroViewsInstances;
        private Queue<HeroView> _heroViewPool;
        private List<HeroView> _unavailableHeroViewsInstances;
        private Queue<HeroView> _unavailableHeroViewPool;
        private IMiniAppApi _miniAppApi;

        public HeroesWindow()
        {
            _heroViewsInstances = new List<HeroView>();
            _heroViewPool = new Queue<HeroView>();
            
            _unavailableHeroViewsInstances = new List<HeroView>();
            _unavailableHeroViewPool = new Queue<HeroView>();
        }

        private void Awake()
        {
            _miniAppApi = MiniAppApiProvider.Create();
            _inviteButton.onClick.AddListener(InviteNewUser);
        }

        public void UpdateHeroesContent(IEnumerable<HeroDTO> heroes)
        {
            foreach (var heroView in _heroViewsInstances)
            {
                heroView.gameObject.SetActive(false);
                _heroViewPool.Enqueue(heroView);
                //OnHeroClick = null;
            }
            _heroViewsInstances.Clear();

            foreach (var hero in heroes)
            {
                HeroView instance;
                if (_heroViewPool.Count > 0)
                {
                    instance = _heroViewPool.Dequeue();
                    instance.gameObject.SetActive(true);
                }
                else
                {
                    instance = Instantiate(_heroViewPrefab, _heroesContent.transform);
                    instance.Clicked += (x) => OnHeroClick?.Invoke(x);
                }

                instance.UpdateView(hero);
                _heroViewsInstances.Add(instance);
            }
        }
        
        public void UpdateUnavailableHeroesContent(IEnumerable<HeroDTO> heroes)
        {
            foreach (var heroView in _unavailableHeroViewsInstances)
            {
                heroView.gameObject.SetActive(false);
                _unavailableHeroViewPool.Enqueue(heroView);
            }
            _unavailableHeroViewsInstances.Clear();

            foreach (var hero in heroes)
            {
                HeroView instance;
                if (_unavailableHeroViewPool.Count > 0)
                {
                    instance = _unavailableHeroViewPool.Dequeue();
                    instance.gameObject.SetActive(true);
                }
                else
                {
                    instance = Instantiate(_heroViewPrefab, _unavailableHeroesContent.transform);
                }

                instance.UpdateView(hero);
                _unavailableHeroViewsInstances.Add(instance);
            }
        }

        private void InviteNewUser()
        {
            var message = new MessageForBot()
            {
                Method = "getRefLink",
                Params = new string[]{}
            };
            _miniAppApi.SendMessageToBot(message);
        }

        private void OnDestroy()
        {
            _inviteButton.onClick.RemoveListener(InviteNewUser);
        }
    }

}
