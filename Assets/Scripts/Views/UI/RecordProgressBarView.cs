using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
    public class RecordProgressBarView : MonoBehaviour
    {
        //TODO: Replace after TMP fix
        [SerializeField] private Text _text;
        [SerializeField] private List<Image> _progressBars;

        public void SetProgress(float current, float max)
        {
            //_text.text = current.ToString();
            float progressPerBar = max / _progressBars.Count;

            foreach (var bar in _progressBars)
            {
                float progress = current >= progressPerBar ? 1 : current/progressPerBar;
                bar.fillAmount = progress;
                current = current >= progressPerBar ? current - progressPerBar : 0;
            }
        }
    }
}