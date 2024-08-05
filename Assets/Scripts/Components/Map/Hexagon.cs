using Authoring;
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
		public ApperanceModifier AppearanceModifier { get; set; }
		public string GetJson()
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

			string result = JsonUtility.ToJson(serializableHexagon);
			return result;
		}
	}

	public interface ISavebleComponent
	{
		public string GetJson();
	}
}