using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
    public class RecordProgressBarView : MonoBehaviour
    {
        //TODO: Replace after TMP fix
        [SerializeField] private Text _text;

        public void SetProgress(float current, float max)
        {
            _text.text = current.ToString() + "/" + max.ToString();
        }
    }
}