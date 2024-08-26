using System;
using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame
{
    public static class DeckManipulations<T> where T : struct, IDeckItem
    {
        public static event Action DeckChanged;
        
        public static ref T AddToDeck(EcsWorld world, HexagonPrefab hexagonPrefab, int count)
        {
            ref var deckItem = ref FindDeckItem(world, hexagonPrefab);
            deckItem.Count += count;

            DeckChanged?.Invoke();
            
            return ref deckItem;
        }
        
        public static ref T SetToDeck(EcsWorld world, HexagonPrefab hexagonPrefab, int count)
        {
            ref var deckItem = ref FindDeckItem(world, hexagonPrefab);
            deckItem.Count = count;

            DeckChanged?.Invoke();
            
            return ref deckItem;
        }

        public static ref T RemoveFromDeck(EcsWorld world, HexagonPrefab hexagonPrefab, int count)
        {
            ref var deckItem = ref FindDeckItem(world, hexagonPrefab);
            deckItem.Count -= count;
            deckItem.Count = Mathf.Clamp(deckItem.Count, 0, int.MaxValue);

            DeckChanged?.Invoke();
            
            return ref deckItem;
        }

        public static ref T FindDeckItem(EcsWorld world, HexagonPrefab hexagonPrefab)
        {
            var _deckItemPool = world.GetPool<T>();
            var _deckItemFilter = world.Filter<T>().End();

            foreach (int deckItemEntity in _deckItemFilter)
            {
                ref var deckItem = ref _deckItemPool.Get(deckItemEntity);

                if (deckItem.HexagonPrefab == hexagonPrefab)
                {
                    return ref deckItem;
                }
            }

            EcsPool<SavableEntity> saveableEntityPool = world.GetPool<SavableEntity>();
            int NewEntity = world.NewEntity();
            saveableEntityPool.Add(NewEntity);
            ref var newDeckItem = ref _deckItemPool.Add(NewEntity);
            newDeckItem.HexagonPrefab = hexagonPrefab;
            newDeckItem.Count = 0;

            return ref newDeckItem;
        }

        public static EcsFilter FindAll(EcsWorld world)
        {
            var _deckItemFilter = world.Filter<T>().End();

            return _deckItemFilter;
        }
    }
}