using System;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Core.StateMachine.States;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class LoadSystem : IEcsInitSystem
    {
        public void Init(IEcsSystems systems)
        {
            SaveSystem.SaveStruct saveStruct;

            string save = LoadingState.saveResult;

            try
            {
                saveStruct = JsonConvert.DeserializeObject<SaveSystem.SaveStruct>(save);
            }
            catch (Exception e)
            {
                return;
            }


            EcsWorld world = systems.GetWorld();
            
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
            HeaderStruct headerStruct = JsonConvert.DeserializeObject<HeaderStruct>(itemJson);
            
            if (headerStruct.Content == null)
            {
                PlayerPrefs.DeleteAll();
                Debug.LogError("Save data corrupted, deleting, please restart the game");
                return;
            }
            
            switch (headerStruct.Name)
            {
                case string name when name == nameof(SerializableHexagon):
                    Hexagon.Deserialize(headerStruct, world, entity);
                    break;
                case string name when name == nameof(FyreCurrency):
                    FyreCurrency.Deserialize(headerStruct, world, entity);
                    break;
                case string name when name == nameof(AvailableDraws):
                    AvailableDraws.Deserialize(headerStruct, world, entity);
                    break;
                case string name when name == nameof(MaxAchievedAO):
                    MaxAchievedAO.Deserialize(headerStruct, world, entity);
                    break;
                case string name when name == nameof(HexagonIncome):
                    HexagonIncome.Deserialize(headerStruct, world, entity);
                    break;
                case string name when name == nameof(DeckItemSerializable):
                    DeckItem.Deserialize(headerStruct, world, entity);
                    break;
            }
        }
    }
}