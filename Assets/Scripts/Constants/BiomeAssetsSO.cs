using UnityEngine;

namespace Tonarchy.MiniGame.Constants
{
    [CreateAssetMenu(fileName = "BiomeAssets", menuName = "ScriptableObjects/BiomeAssets", order = 1)]
    public class BiomeAssetsSO : ScriptableObject
    {
        [SerializeField]
        public BiomeAssets[] biomes;
    }
}