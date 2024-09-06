using System;
using System.Collections.Generic;
using System.Linq;
using Components;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class SaveSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly GameSaveRequests _gameSaveRequests;
        private readonly UserRequests _userRequests;
        private EcsPool<SavableEntity> _savableEntityPool;
        private EcsPool<FyreCurrency> _fyrePool;
        private EcsFilter _savableEntityFilter;
        private EcsFilter _mapChangedFilter;
        private EcsFilter _saveMark;
        private EcsFilter _globalFyre;
        private DateTime _nextSave;
        private readonly int _saveInterval = 60;



        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _savableEntityPool = world.GetPool<SavableEntity>();
            _savableEntityFilter = world.Filter<SavableEntity>().End();
            _mapChangedFilter = world.Filter<GridUpdated>().End();
            _saveMark = world.Filter<SaveMark>().End();
            _fyrePool = world.GetPool<FyreCurrency>();

            _globalFyre = world.Filter<FyreCurrency>().Inc<Global>().End();

            _nextSave = DateTime.Now.AddSeconds(_saveInterval);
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
                _nextSave = DateTime.Now.AddSeconds(_saveInterval);
            }
            else if (_mapChangedFilter.GetEntitiesCount() == 0 && _saveMark.GetEntitiesCount() == 0)
            {
                return;
            }
            
            string save = String.Empty;
            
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
            
            save = JsonConvert.SerializeObject(saveStruct);

            _gameSaveRequests.SaveGame(save);

            foreach (int fyreEntity in _globalFyre)
            {
                ref FyreCurrency fyreCurrency = ref  _fyrePool.Get(fyreEntity);
                _userRequests.SetBalance(fyreCurrency.Currency);
            }

/*#if UNITY_EDITOR
            string path = System.IO.Path.Combine(Application.persistentDataPath, "save.json");
            System.IO.File.WriteAllText(path, save);
#else

#endif
            //PlayerPrefs.SetString("Save", save);
            //PlayerPrefs.Save();*/
        }
        
        [Serializable]
        public struct SaveStruct
        {
            public List<List<HeaderStruct>> Items;
        }
    }
}