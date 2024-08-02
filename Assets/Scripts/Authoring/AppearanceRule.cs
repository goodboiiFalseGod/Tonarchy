using Leopotam.EcsLite;
using UnityEngine;

namespace Authoring
{
	public abstract class AppearanceRule : MonoBehaviour
	{
		public abstract ApperanceModifier GetAppearanceModifier(EcsWorld ecsWorld);
	}
}