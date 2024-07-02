using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
    public class HeroesWindow : MonoBehaviour
    {
        [SerializeField] private GameObject _target;

        public GameObject Target => _target;
    }
}
