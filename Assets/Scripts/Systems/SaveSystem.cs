using System;
using System.Collections.Generic;
using System.Linq;
using Components;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class SaveSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly GameSaveRequests _gameSaveRequests;
        private readonly UserRequests _userRequests;
        private EcsPool<FyreCurrency> _fyrePool;
        private EcsFilter _gridUpdated;
        private EcsFilter _savableEntityFilter;
        private EcsFilter _saveMark;
        private EcsFilter _globalFyre;
        private DateTime _nextSave;
        private const int SAVE_INTERVAL = 60;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _savableEntityFilter = world.Filter<SavableEntity>().End();
            _saveMark = world.Filter<SaveMark>().End();
            _gridUpdated = world.Filter<GridUpdated>().End();
            _fyrePool = world.GetPool<FyreCurrency>();

            _globalFyre = world.Filter<FyreCurrency>().Inc<Global>().End();

            _nextSave = DateTime.Now.AddSeconds(SAVE_INTERVAL);
        }

        public SaveSystem(GameSaveRequests gameSaveRequests, UserRequests userRequests)
        {
            _gameSaveRequests = gameSaveRequests;
            _userRequests = userRequests;
        }

        public void Run(IEcsSystems systems)
        {
            if (DateTime.Now >= _nextSave)
            {
                _nextSave = DateTime.Now.AddSeconds(SAVE_INTERVAL);
            }
            else if (_saveMark.GetEntitiesCount() == 0 && _gridUpdated.GetEntitiesCount() == 0)
            {
                return;
            }

            SaveStruct saveStruct = new SaveStruct
            {
                Items = new List<List<HeaderStruct>>()
            };
            
            foreach (int savableEntity in _savableEntityFilter)
            {
                EcsWorld world = systems.GetWorld();
                object[] components = null;
                world.GetComponents(savableEntity, ref components);
                var savableComponents = components.OfType<ISerializableComponent>();
                
                List<HeaderStruct> list = (
                    from savableComponent in savableComponents
                    let serializedResult = savableComponent.Serialize()
                    where serializedResult != null
                    let typeName = savableComponent.GetType().Name
                    select new HeaderStruct
                    {
                        Name = typeName,
                        Content = serializedResult
                    }).ToList();

                if (list.Count > 0)
                {
                    saveStruct.Items.Add(list);
                }
            }
            
            string save = JsonConvert.SerializeObject(saveStruct);

            _gameSaveRequests.SaveGame(save);
            SetFyreBalance();
        }

        private void SetFyreBalance()
        {
            foreach (int fyreEntity in _globalFyre)
            {
                ref FyreCurrency fyreCurrency = ref  _fyrePool.Get(fyreEntity);
                _userRequests.SetBalance(fyreCurrency.Currency);
            }
        }

        [Serializable]
        public struct SaveStruct
        {
            public List<List<HeaderStruct>> Items;
        }
    }
}