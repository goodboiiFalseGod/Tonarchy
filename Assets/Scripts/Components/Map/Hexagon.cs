using Authoring;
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
		
		public int DecorationID { get; set; }
		
		public JObject Serialize()
		{
			string name = HexagonPrefab.name;
			
			SerializableHexagon serializableHexagon = new()
			{
				Position = this.Position,
				HexagonPrefabName = name,
				DecorationID = this.DecorationID
			};

			return JObject.FromObject(serializableHexagon, JsonHelperSingleton.Instance.JsonSerializer);
		}
	}
}