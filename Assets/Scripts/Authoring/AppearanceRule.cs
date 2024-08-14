using Leopotam.EcsLite;
using UnityEngine;

namespace Authoring
{
	public abstract class AppearanceRule : MonoBehaviour
	{
		[SerializeField]
		protected int _threshhold;

		public abstract float GetAppearanceModifier(EcsWorld ecsWorld);
	}
}