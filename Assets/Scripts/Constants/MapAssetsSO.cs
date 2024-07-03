using UnityEngine;

namespace Tonarchy.MiniGame.Constants
{
    [CreateAssetMenu(fileName = "MapAssets", menuName = "ScriptableObjects/MapAssets", order = 1)]
    public class MapAssetsSO : ScriptableObject
    {
        [SerializeField]
        public BiomeAssets[] biomes;
    }
}