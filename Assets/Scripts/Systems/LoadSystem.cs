using Leopotam.EcsLite;
using Newtonsoft.Json;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class LoadSystem : IEcsInitSystem
    {
        public void Init(IEcsSystems systems)
        {
            if (!PlayerPrefs.HasKey("Save"))
            {
                return;
            }
            
            EcsWorld world = systems.GetWorld();
            
            var saveStruct = JsonConvert.DeserializeObject<SaveSystem.SaveStruct>(PlayerPrefs.GetString("Save"));

            if (saveStruct.Items == null)
            {
                return;
            }
            
            foreach (var itemJson in saveStruct.Items)
            {
                int entity = world.NewEntity();
                
                foreach (var stringItem in itemJson)
                {
                    DeserializeItem(stringItem, entity, world);
                }
            }
        }

        private static void DeserializeItem(string itemJson, int entity, EcsWorld world)
        {
            if (itemJson.Contains("Currency"))
            {
                EcsPool<FyreCurrency> fyreCurrencyPool = world.GetPool<FyreCurrency>();
                ref FyreCurrency fyreCurrency = ref fyreCurrencyPool.Add(entity);
                var fyreCurrencyLoaded = JsonConvert.DeserializeObject<FyreCurrency>(itemJson);
                fyreCurrency = fyreCurrencyLoaded;
            }
            else if (itemJson.Contains("AvaialbleDraw"))
            {
                EcsPool<AvailableDraws> fyreCurrencyPool = world.GetPool<AvailableDraws>();
                ref AvailableDraws fyreCurrency = ref fyreCurrencyPool.Add(entity);
                var availableDraws = JsonConvert.DeserializeObject<AvailableDraws>(itemJson);
                fyreCurrency = availableDraws;
            }
            else if (itemJson.Contains("MaxAchievedAo"))
            {
                EcsPool<MaxAchievedAO> fyreCurrencyPool = world.GetPool<MaxAchievedAO>();
                ref MaxAchievedAO fyreCurrency = ref fyreCurrencyPool.Add(entity);
                var maxAchievedAo = JsonConvert.DeserializeObject<MaxAchievedAO>(itemJson);
                fyreCurrency = maxAchievedAo;
            }
            else if (itemJson.Contains("Position"))
            {
                EcsPool<SerializableHexagon> fyreCurrencyPool = world.GetPool<SerializableHexagon>();
                ref SerializableHexagon fyreCurrency = ref fyreCurrencyPool.Add(entity);
                var hexagon = JsonConvert.DeserializeObject<SerializableHexagon>(itemJson);
                fyreCurrency = hexagon;
            }
            else if (itemJson.Contains("IncomeValue"))
            {
                EcsPool<AOIncome> fyreCurrencyPool = world.GetPool<AOIncome>();
                ref AOIncome fyreCurrency = ref fyreCurrencyPool.Add(entity);
                var aoIncome = JsonConvert.DeserializeObject<AOIncome>(itemJson);
                fyreCurrency = aoIncome;
            }
            else if (itemJson.Contains("Count"))
            {
                DeckItemSerializable deckItemSerializable =
                    JsonConvert.DeserializeObject<DeckItemSerializable>(itemJson);

                if (deckItemSerializable.HexagonPrefabName == null)
                {
                    return;
                }
                
                EcsPool<DeckItemSerializable> fyreCurrencyPool = world.GetPool<DeckItemSerializable>();
                ref DeckItemSerializable fyreCurrency = ref fyreCurrencyPool.Add(entity);

                fyreCurrency = deckItemSerializable;
            }
        }
    }
}