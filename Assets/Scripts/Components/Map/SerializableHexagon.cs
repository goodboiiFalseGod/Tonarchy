using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Tonarchy.MiniGame.Components
{
    [Serializable]
    public struct SerializableHexagon
    {
        public Vector2Int Position;
        public string HexagonPrefabName;
        public int DecorationID;
    }
    
    public class SerializableHexagonConverter : JsonConverter<SerializableHexagon>
    {
        public override SerializableHexagon ReadJson(JsonReader reader, Type objectType, SerializableHexagon existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            JObject jsonObject = JObject.Load(reader);

            // Extract the "Position" object
            JToken position = jsonObject["Position"];

            int decorationID = 0;
            
            try
            {
                decorationID = (int)jsonObject["DecorationID"];
            }
            catch (Exception e)
            {
                decorationID = -2;
            }
            
            // Create a new instance of SerializableHexagon
            return new SerializableHexagon
            {
                Position = new Vector2Int(
                    (int)position["x"],
                    (int)position["y"]
                ),
                HexagonPrefabName = (string)jsonObject["HexagonPrefabName"],
                DecorationID = decorationID
            };
        }

        public override void WriteJson(JsonWriter writer, SerializableHexagon value, JsonSerializer serializer)
        {
            writer.WriteStartObject();
        
            writer.WritePropertyName("Position");
            writer.WriteStartObject();
            writer.WritePropertyName("x");
            writer.WriteValue(value.Position.x);
            writer.WritePropertyName("y");
            writer.WriteValue(value.Position.y);
            writer.WriteEndObject();
        
            writer.WritePropertyName("HexagonPrefabName");
            writer.WriteValue(value.HexagonPrefabName);
            
            writer.WritePropertyName("DecorationID");
            writer.WriteValue(value.DecorationID);
        
            writer.WriteEndObject();
        }
    }
}