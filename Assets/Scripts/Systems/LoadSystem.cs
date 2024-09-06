using System;
using System.Collections.Generic;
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
            
            foreach (List<HeaderStruct> componentsList in saveStruct.Items)
            {
                int entity = world.NewEntity();
                
                foreach (HeaderStruct componentHeaderStruct in componentsList)
                {
                    DeserializeItem(componentHeaderStruct, entity, world);
                }
            }
        }

        private void DeserializeItem(HeaderStruct componentHeaderStruct, int entity, EcsWorld world)
        {
            HeaderStruct headerStruct = componentHeaderStruct;
            
            if (headerStruct.Content == null)
            {
                PlayerPrefs.DeleteAll();
                Debug.LogError("Save data corrupted, deleting, please restart the game");
                return;
            }
            
            switch (headerStruct.Name)
            {
                // change maybe?
                case nameof(Hexagon):
                {
                    DU.DeserializeComponent(world, entity, DU.ContentToComponentData<SerializableHexagon>(headerStruct.Content, JsonHelperSingleton.Instance.JsonSerializer));
                    break;
                }
                case nameof(DeckItem):
                {
                    DU.DeserializeComponent(world, entity, DU.ContentToComponentData<DeckItemSerializable>(headerStruct.Content));
                    break;
                }
                // everything down is OK
                case nameof(FyreCurrency):
                {
                    DU.DeserializeComponent(world, entity, DU.ContentToComponentData<FyreCurrency>(headerStruct.Content, JsonHelperSingleton.Instance.JsonSerializer));
                    break;
                }
                case nameof(AvailableDraws):
                {
                    DU.DeserializeComponent(world, entity, DU.ContentToComponentData<AvailableDraws>(headerStruct.Content, JsonHelperSingleton.Instance.JsonSerializer));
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