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
        private EcsPool<SavableEntity> _savableEntityPool;
        private EcsFilter _savableEntityFilter;
        private EcsFilter _mapChangedFilter;
        private EcsFilter _saveMark;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _savableEntityPool = world.GetPool<SavableEntity>();
            _savableEntityFilter = world.Filter<SavableEntity>().End();
            _mapChangedFilter = world.Filter<GridUpdated>().End();
            _saveMark = world.Filter<SaveMark>().End();

            _nextSave = DateTime.Now.AddSeconds(_savePeriod);
        }

        private DateTime _nextSave;
        private int _savePeriod = 10;

        public SaveSystem(GameSaveRequests gameSaveRequests)
        {
            _gameSaveRequests = gameSaveRequests;
        }

        public void Run(IEcsSystems systems)
        {
            if (DateTime.Now >= _nextSave)
            {
                _nextSave = DateTime.Now.AddSeconds(3f);
            }
            else if (_mapChangedFilter.GetEntitiesCount() == 0 && _saveMark.GetEntitiesCount() == 0)
            {
                return;
            }
            
            string save = String.Empty;
            var saveStruct = new SaveStruct
            {
                Items = new List<List<string>>()
            };
            
            foreach (int savableEntity in _savableEntityFilter)
            {
                EcsWorld world = systems.GetWorld();
                object[] components = null;
                world.GetComponents(savableEntity, ref components);
                var savableComponents = components.OfType<ISavebleComponent>();

                if (savableComponents.Count() == 0)
                {
                    continue;
                }
                
                List<string> list = new List<string>();

                foreach (var savableComponent in savableComponents)
                {
                    var serializedResult = savableComponent.Serialize();
                    if (serializedResult != null)
                    {
                        list.Add(serializedResult);
                    }
                }

                if (list.Count > 0)
                {
                    saveStruct.Items.Add(list);
                }
            }
            
            save = JsonConvert.SerializeObject(saveStruct);

            _gameSaveRequests.SaveGame(save);

            Vector2 desired = Vector2.up;
            Vector2 needed = Vector2.left;

            Vector2 delta = desired - needed;
            
            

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
            public List<List<string>>  Items;
        }
    }
}