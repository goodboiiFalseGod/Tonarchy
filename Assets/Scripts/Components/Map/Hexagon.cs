using System;
using Authoring;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Views;
using UnityEditor;
using UnityEngine;

namespace Tonarchy.MiniGame.Components
{
	public struct Hexagon : ISavebleComponent
	{
		public string Id { get; set; }
		public HexagonView View { get; set; }
		public Vector2Int Position { get; set; }
		public BiomeType Type { get; set; }
		public HexagonPrefab HexagonPrefab { get; set; }
		public AppearanceModifier AppearanceModifier { get; set; }
		public string Serialize()
		{
			string name = HexagonPrefab.name;
			
			var serializableHexagon = new SerializableHexagon
			{
				Id = this.Id,
				Position = this.Position,
				Type = this.Type,
				AppearanceModifier = this.AppearanceModifier,
				HexagonPrefabName = name
			};

			var headerStruct = new HeaderStruct
			{
				Name = nameof(SerializableHexagon),
				Content = serializableHexagon
			};
			
			string result = JsonConvert.SerializeObject(headerStruct);
			return result;
		}

		public static void Deserialize(HeaderStruct headerStruct, EcsWorld world, int entity)
		{
			EcsPool<SerializableHexagon> fyreCurrencyPool = world.GetPool<SerializableHexagon>();
			ref SerializableHexagon fyreCurrency = ref fyreCurrencyPool.Add(entity);
			JObject jObject = (JObject)headerStruct.Content;
			fyreCurrency = jObject.ToObject<SerializableHexagon>();
		}
	}

	public interface ISavebleComponent
	{
		public string Serialize();

		public static void Deserialize(HeaderStruct headerStruct, EcsWorld world, int entity)
		{
			
		}
	}

	[Serializable]
	public struct HeaderStruct
	{
		public string Name;
		public object Content;
	}
}