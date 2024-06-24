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
			{0, 0, 0, 0, 1, 0, 0, 0},
			{0, 0, 0, 1, 0, 1, 0, 0},
			{0, 0, 1, 0, 2, 0, 1, 0},
			{0, 1, 0, 2, 0, 2, 0, 0},
			{0, 0, 2, 0, 2, 0, 1, 0},
			{0, 1, 0, 1, 0, 2, 0, 0},
			{0, 0, 2, 0, 5, 0, 1, 0},
			{0, 1, 0, 3, 0, 1, 0, 0},
			{1, 0, 3, 0, 5, 0, 1, 0},
			{0, 3, 0, 5, 0, 1, 0, 1},
			{1, 0, 3, 0, 5, 0, 4, 0},
			{0, 5, 0, 3, 0, 4, 0, 1},
			{1, 0, 3, 0, 4, 0, 4, 0},
			{0, 1, 0, 4, 0, 4, 0, 1},
			{0, 0, 1, 0, 5, 0, 4, 0},
			{0, 0, 0, 4, 0, 1, 0, 1},
			{0, 0, 1, 0, 1, 0, 1, 0},
			{0, 0, 0, 1, 0, 0, 0, 0}
		};

		public MapService()
		{
			_hexagons = MapToHexos(_map);
		}

		public UniTask Update(HexagonDTO updatedHexagon)
		{
			return UniTask.CompletedTask;
		}

		private List<HexagonDTO> MapToHexos(int[,] map)
		{
			var hexos = new List<HexagonDTO>();
			for (byte i = 0; i < 18; i++)
			{
				for (byte j = 0; j < 8; j++)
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
							Population = 0,
						});
					}
				}
			}
			return hexos;
		}
	}
}