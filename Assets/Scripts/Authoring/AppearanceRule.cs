using Leopotam.EcsLite;
using UnityEngine;

namespace Authoring
{
	public abstract class AppearanceRule : MonoBehaviour
	{
		[SerializeField]
		protected int _threshhold;
		[SerializeField]
		protected AppearanceModifier _trueModifier;
		[SerializeField]
		protected AppearanceModifier _falseModifier;

		public abstract AppearanceModifier GetAppearanceModifier(EcsWorld ecsWorld);
	}
}