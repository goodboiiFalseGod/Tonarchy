using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Tonarchy.MiniGame.Api.Http.DTO;

namespace Tonarchy.MiniGame.Services.Infrastructure
{
	public interface IMapService
	{
		List<HexagonDTO> Hexagons { get; }
		UniTask Update(List<HexagonDTO> updatedHexagons);
		HexagonDTO FindHex(string id);		
		UniTask Update(HexagonDTO[] updatedHexagons);
		UniTask<HexagonDTO> WithdrawIncome(string hexId);
		UniTask<HexagonDTO> LevelUp(string hexId);
	}
}