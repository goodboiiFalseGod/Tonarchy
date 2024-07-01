using UnityEngine;

namespace Tonarchy.MiniGame.Constants
{
    [CreateAssetMenu(fileName = "PlayerInputConfig", menuName = "ScriptableObjects/PlayerInputConfig", order = 1)]
    public class PlayerInputConfig : ScriptableObject
    {
        public float MinCameraOrthographicSize;
        public float MaxCameraOrthographicSize;
    }
}