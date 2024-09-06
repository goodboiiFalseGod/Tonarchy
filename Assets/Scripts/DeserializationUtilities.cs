using Leopotam.EcsLite;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Tonarchy.MiniGame
{
    public static class DeserializationUtilities
    {
        public static T ContentToComponentData<T>(object content) where T : struct => ((JObject) content).ToObject<T>();
        public static T ContentToComponentData<T>(object content, JsonSerializer jsonSerializer) where T : struct => ((JObject) content).ToObject<T>(jsonSerializer);

        public static ref T DeserializeComponent<T>(EcsWorld world, int entity, T componentData) where T : struct
        {
            EcsPool<T> pool = world.GetPool<T>();
            ref T component = ref pool.Add(entity);
            component = componentData;
            return ref component;
        }

    }
}