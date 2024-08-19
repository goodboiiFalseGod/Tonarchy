using UnityEngine;

namespace Tonarchy.MiniGame.Constants
{
    [CreateAssetMenu(fileName = "StatueVariants", menuName = "ScriptableObjects/StatueVariants", order = 1)]
    public class StatueVariants : ScriptableObject
    {
        [SerializeField]
        public Sprite[] variants;
    }
}