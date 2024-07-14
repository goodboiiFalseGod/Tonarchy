using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Services.Infrastructure;

namespace Tonarchy.MiniGame.Services.Implementation
{
	public class MapService : IMapService
	{
		public List<HexagonDTO> Hexagons => _hexagons;
		private List<HexagonDTO> _hexagons;
		private readonly int[,] _map = {
		//   0  1  2  3  4  5  6  7  8  9  10 11 12 13 14 15 16 17 18 19 20 21 22
			{0, 1, 0, 1, 0, 1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 1, 0, 1, 0, 0, 0, 0, 0}, // 0
			{1, 0, 4, 0, 4, 0, 4, 0, 4, 0, 3, 0, 3, 0, 2, 0, 2, 0, 2, 0, 1, 0, 0}, // 1
			{0, 0, 0, 4, 0, 4, 0, 4, 0, 3, 0, 3, 0, 3, 0, 2, 0, 2, 0, 2, 0, 1, 0}, // 2
			{0, 0, 1, 0, 4, 0, 4, 0, 4, 0, 3, 0, 3, 0, 2, 0, 2, 0, 2, 0, 2, 0, 1}, // 3
			{0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0}, // 4
		};

		public MapService()
		{
			_hexagons = MapToHexos(_map);
		}

		public UniTask Update(HexagonDTO updatedHexagon)
		{
			return UniTask.CompletedTask;
		}

		// TODO Remove it when hexagons will come from backend
		private List<HexagonDTO> MapToHexos(int[,] map)
		{
			var hexos = new List<HexagonDTO>();
			for (byte i = 0; i < 5; i++)
			{
				for (byte j = 0; j < 23; j++)
				{
					var value = map[i, j];
					if (value > 0)
					{
						hexos.Add(new HexagonDTO
						{
							Id = Guid.NewGuid().ToString(),
							Coordinates = new[] { j, i },
							Type = (BiomeType) map[i, j],
							Chip = null,
							MistRate = 100,
							Level = 1,
							Population = 0,
						});
					}
				}
			}
			return hexos;
		}

		public HexagonDTO FindHex(string id)
		{
			return _hexagons.Find(hex => hex.Id == id);
		}
	}
}