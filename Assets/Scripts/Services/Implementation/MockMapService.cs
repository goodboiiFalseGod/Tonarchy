using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Services.Infrastructure;

namespace Tonarchy.MiniGame.Services.Implementation
{
	public class MockMapService : IMapService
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

		public MockMapService()
		{
			_hexagons = MapToHexos(_map);
		}

		// TODO Remove it when hexagons will come from backend
		private List<HexagonDTO> MapToHexos(int[,] map)
		{
			var hexos = new List<HexagonDTO>();
			for (int i = 0; i < 8; i++)
			{
				for (int j = 0; j < 11; j++)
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

		public UniTask Update(List<HexagonDTO> updatedHexagons)
		{
			return UniTask.CompletedTask;
		}

		public UniTask Update(HexagonDTO[] updatedHexagons)
		{
			return UniTask.CompletedTask; 
		}

		public UniTask<HexagonDTO> WithdrawIncome(string hexId)
		{
			throw new NotImplementedException();
		}

		public UniTask<HexagonDTO> LevelUp(string hexId)
		{
			throw new NotImplementedException();
		}

		public HexagonDTO FindHex(string id)
		{
			return _hexagons.Find(hex => hex.Id == id);
		}
	}
}