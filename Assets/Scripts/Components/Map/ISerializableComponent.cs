using Newtonsoft.Json.Linq;

namespace Tonarchy.MiniGame.Components
{
    public interface ISerializableComponent
    {
        public JObject Serialize();
    }
}