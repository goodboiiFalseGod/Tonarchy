using TMPro;
using UnityEngine;

namespace Tonarchy.MiniGame.Views
{
    public class LevelView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _text;

        public void SetLevel(float level)
        {
            _text.text = "Lvl " + level.ToString();
        }
    }
}