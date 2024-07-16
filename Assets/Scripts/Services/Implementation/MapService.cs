using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Services.Infrastructure;

namespace Tonarchy.MiniGame.Services.Implementation
{
    public class MapService : IMapService
    {
        private readonly MapRequests _mapRequests;
        public List<HexagonDTO> Hexagons { get; }

        public MapService(List<HexagonDTO> hexagons, MapRequests mapRequests)
        {
            _mapRequests = mapRequests;
            Hexagons = hexagons;
        }

        public UniTask Update(List<HexagonDTO> updatedHexagons)
        {
            return _mapRequests.UpdateHexagons(updatedHexagons.ToArray());
        }
        public UniTask Update(HexagonDTO[] updatedHexagons)
        {
            return _mapRequests.UpdateHexagons(updatedHexagons);
        }

        public UniTask<HexagonDTO> WithdrawIncome(string hexId)
        {
            return _mapRequests.WithdrawIncome(hexId);
        }

        public UniTask<HexagonDTO> LevelUp(string hexId)
        {
            return _mapRequests.LevelUp(hexId);
        }

        public HexagonDTO FindHex(string id)
        {
            return Hexagons.Find(hex => hex.Id == id);
        }
    }
}