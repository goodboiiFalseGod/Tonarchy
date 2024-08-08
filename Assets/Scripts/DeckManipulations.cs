using System.Collections.Generic;
using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame
{
    public static class DeckManipulations
    {
        public static ref DeckItem AddToDeck(EcsWorld world, HexagonPrefab hexagonPrefab, int count)
        {
            ref DeckItem deckItem = ref FindDeckItem(world, hexagonPrefab);
            deckItem.Count += count;

            return ref deckItem;
        }

        public static ref DeckItem RemoveFromDeck(EcsWorld world, HexagonPrefab hexagonPrefab, int count)
        {
            ref DeckItem deckItem = ref FindDeckItem(world, hexagonPrefab);
            deckItem.Count -= count;
            deckItem.Count = Mathf.Clamp(deckItem.Count, 0, int.MaxValue);

            return ref deckItem;
        }

        public static ref DeckItem FindDeckItem(EcsWorld world, HexagonPrefab hexagonPrefab)
        {
            EcsPool<DeckItem> _deckItemPool = world.GetPool<DeckItem>();
            EcsFilter _deckItemFilter = world.Filter<DeckItem>().End();

            foreach (int deckItemEntity in _deckItemFilter)
            {
                ref DeckItem deckItem = ref _deckItemPool.Get(deckItemEntity);

                if (deckItem.HexagonPrefab == hexagonPrefab)
                {
                    return ref deckItem;
                }
            }

            EcsPool<SavableEntity> saveableEntityPool = world.GetPool<SavableEntity>();
            int NewEntity = world.NewEntity();
            saveableEntityPool.Add(NewEntity);
            ref DeckItem newDeckItem = ref _deckItemPool.Add(NewEntity);
            newDeckItem.HexagonPrefab = hexagonPrefab;
            newDeckItem.Count = 0;

            return ref newDeckItem;
        }

        public static EcsFilter FindAll(EcsWorld world)
        {
            EcsFilter _deckItemFilter = world.Filter<DeckItem>().End();

            return _deckItemFilter;
        }
    }
}