using System.Linq;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using UnityEditor;

namespace Tonarchy.MiniGame.Systems
{
    public class DeckInitializer : IEcsInitSystem
    {
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            EcsPool<HexagonPrefabsList> prefabsListPool = world.GetPool<HexagonPrefabsList>();
            EcsPool<DeckItemSerializable> deckItemSerializablePool = world.GetPool<DeckItemSerializable>();

            EcsFilter deckItemSerializableFilter = world.Filter<DeckItemSerializable>().End();
            EcsFilter prefabsListFilter = world.Filter<HexagonPrefabsList>().End();

            // if (deckItemSerializableFilter.GetEntitiesCount() <= 0)
            // {
                foreach (int prefabsListEntity in prefabsListFilter)
                {
                    ref HexagonPrefabsList hexagonPrefabsList = ref prefabsListPool.Get(prefabsListEntity);

                    foreach (HexagonPrefab hexagonPrefab in hexagonPrefabsList.Prefabs)
                    {
                        DeckManipulations<DeckItem>.AddToDeck(world, hexagonPrefab, 10);
                        DeckManipulations<ClaimItem>.AddToDeck(world, hexagonPrefab, 0);
                    }
                }
            // }
            // else
            // {
            //     foreach (int prefabsListEntity in prefabsListFilter)
            //     {
            //         ref HexagonPrefabsList hexagonPrefabsList = ref prefabsListPool.Get(prefabsListEntity);
            //
            //         foreach (int deckItemSerializableEntity in deckItemSerializableFilter)
            //         {
            //             ref DeckItemSerializable deckItemSerializable =
            //                 ref deckItemSerializablePool.Get(deckItemSerializableEntity);
            //
            //             string hexagonName = deckItemSerializable.HexagonPrefabName;
            //             
            //             HexagonPrefab hexagonPrefab = hexagonPrefabsList.Prefabs.FirstOrDefault(prefab => prefab.name == hexagonName);
            //
            //             DeckManipulations<DeckItem>.AddToDeck(world, hexagonPrefab, deckItemSerializable.Count);
            //         }
            //     }
            //
            // }
        }
    }
}