using System.Collections.Generic;
using Tonarchy.MiniGame.Api.Http.DTO;
using UnityEngine;
using Zenject;

namespace Tonarchy.MiniGame.UI
{
    public class HeroesWindow : MonoBehaviour, IInitializable
    {
        [SerializeField] private GameObject _target;

        [SerializeField] private HeroView _heroViewPrefab;
        [SerializeField] private GameObject _heroesContent;
        private List<HeroView> _heroViewsInstances;
        private Queue<HeroView> _heroViewPool;

        public GameObject Target => _target;

        public void Initialize()
        {
            _heroViewsInstances = new List<HeroView>();
            _heroViewPool = new Queue<HeroView>();
        }

        public void UpdateHeroesContent(IEnumerable<HeroDTO> heroes)
        {
            foreach (var heroView in _heroViewsInstances)
            {
                heroView.gameObject.SetActive(false);
                _heroViewPool.Enqueue(heroView);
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
                }

                instance.UpdateView(hero);
                _heroViewsInstances.Add(instance);
            }
        }
    }

}
