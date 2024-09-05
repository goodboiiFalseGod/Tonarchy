using System;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Core.StateMachine.States;
using UnityEngine;
using DU = Tonarchy.MiniGame.DeserializationUtilities;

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
                // change maybe?
                case nameof(SerializableHexagon):
                {
                    DU.DeserializeComponent(world, entity, DU.ContentToComponentData<SerializableHexagon>(headerStruct.Content));
                    break;
                }
                case nameof(DeckItemSerializable):
                {
                    DU.DeserializeComponent(world, entity, DU.ContentToComponentData<DeckItemSerializable>(headerStruct.Content));
                    break;
                }
                // everything down is OK
                case nameof(FyreCurrency):
                {
                    DU.DeserializeComponent(world, entity, DU.ContentToComponentData<FyreCurrency>(headerStruct.Content));
                    break;
                }
                case nameof(AvailableDraws):
                {
                    DU.DeserializeComponent(world, entity, DU.ContentToComponentData<AvailableDraws>(headerStruct.Content));
                    break;
                }
                case nameof(MaxAchievedAO):
                {
                    DU.DeserializeComponent(world, entity, DU.ContentToComponentData<MaxAchievedAO>(headerStruct.Content));
                    break;
                }
                case nameof(HexagonIncome):
                {
                    DU.DeserializeComponent(world, entity, DU.ContentToComponentData<HexagonIncome>(headerStruct.Content));
                    break;
                }
            }
        }

    }
}