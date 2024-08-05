using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using UnityEngine;

namespace Authoring
{
	public class HexTokenAuthoring : ComponentAuthoringBase
	{
		[SerializeField] private BiomeType _type;
		public override void Process(EcsWorld world, int entity)
		{
			var hexTokenPool = world.GetPool<HexToken>();
			ref var hexToken = ref hexTokenPool.Add(entity);

			hexToken.type = _type;
		}
	}
}