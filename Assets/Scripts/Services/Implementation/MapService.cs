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
			{0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0},
			{0, 0, 0, 1, 0, 1, 0, 1, 0, 1, 0},
			{2, 0, 1, 0, 1, 0, 0, 0, 1, 0, 0},
			{0, 0, 0, 1, 0, 2, 0, 0, 0, 0, 0},
			{2, 0, 0, 0, 2, 0, 2, 0, 3, 0, 0},
			{0, 2, 0, 2, 0, 2, 0, 3, 0, 0, 0},
			{0, 0, 3, 0, 3, 0, 3, 0, 3, 0, 3},
			{0, 3, 0, 0, 0, 3, 0, 0, 0, 3, 0}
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
			var rand = new Random();
			for (byte i = 0; i < 8; i++)
			{
				for (byte j = 0; j < 11; j++)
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
							Seed = (byte)rand.Next(byte.MaxValue)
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