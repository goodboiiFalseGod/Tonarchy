using System;
using System.Collections.Generic;
using System.Linq;
using Components;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class SaveSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<SavableEntity> _savableEntityPool;
        private EcsFilter _savableEntityFilter;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _savableEntityPool = world.GetPool<SavableEntity>();
            _savableEntityFilter = world.Filter<SavableEntity>().End();
        }

        public void Run(IEcsSystems systems)
        {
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
                var saveableComponents = components.OfType<ISavebleComponent>();

                if (saveableComponents.Count() == 0)
                {
                    continue;
                }
                
                List<string> list = new List<string>();

                foreach (ISavebleComponent saveableComponent in saveableComponents)
                {
                    list.Add(saveableComponent.Serialize());
                }

                saveStruct.Items.Add(list);
            }
            
            save = JsonConvert.SerializeObject(saveStruct);

#if UNITY_EDITOR
            string path = System.IO.Path.Combine(Application.persistentDataPath, "save.json");
            System.IO.File.WriteAllText(path, save);
#else
            PlayerPrefs.SetString("Save", save);
            PlayerPrefs.Save();
#endif
        }
        
        [Serializable]
        public struct SaveStruct
        {
            public List<List<string>>  Items;
        }
    }
}