using Newtonsoft.Json;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame
{
    public class JsonHelperSingleton : SingletonBase<JsonHelperSingleton>
    {
        public JsonSerializer JsonSerializer { get; private set; } = CreateSerializer();
        
        private static JsonSerializer CreateSerializer()
        {
            JsonSerializer jsonSerializer = new JsonSerializer();
            jsonSerializer.Converters.Add(new SerializableHexagonConverter());
            jsonSerializer.Converters.Add(new DateTimeConverter());
            return jsonSerializer;
        }
    }

}