using System;
using Newtonsoft.Json;

namespace Tonarchy.MiniGame
{
    public class DateTimeConverter : JsonConverter<DateTime>
    {
        public override void WriteJson(JsonWriter writer, DateTime value, JsonSerializer serializer)
        {
            // Serialize the DateTime to a long representing the number of ticks
            writer.WriteValue(value.Ticks);
        }

        public override DateTime ReadJson(JsonReader reader, Type objectType, DateTime existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            // Read the JSON value as a long and create a DateTime from the ticks
            long ticks = (long)reader.Value;
            return new DateTime(ticks);
        }
    }
}