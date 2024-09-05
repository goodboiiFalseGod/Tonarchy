using Authoring;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Views;
using UnityEngine;

namespace Tonarchy.MiniGame.Components
{
	public struct Hexagon : ISerializableComponent
	{
		public string Id { get; set; }
		public HexagonView View { get; set; }
		public Vector2Int Position { get; set; }
		public HexagonPrefab HexagonPrefab { get; set; }
		public AppearanceModifier AppearanceModifier { get; set; }
		public string Serialize()
		{
			string name = HexagonPrefab.name;
			
			var serializableHexagon = new SerializableHexagon
			{
				Position = this.Position,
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
	}
}