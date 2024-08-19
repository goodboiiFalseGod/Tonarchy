using Leopotam.EcsLite;
using UnityEngine;

namespace Authoring.AppearanceRules
{
    public class AppearenceRuleBaseChance : AppearanceRule
    {
        [SerializeField]
        private float _baseChance;

        public float BaseChance
        {
            get => _baseChance;
            set => _baseChance = value;
        }

        public override float GetAppearanceModifier(EcsWorld world)
        {
            return _baseChance;
        }
    }
}
