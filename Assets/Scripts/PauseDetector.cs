using System;
using UnityEngine;

namespace Tonarchy.MiniGame
{
    public class PauseDetector : MonoBehaviour
    {
        public event Action<bool> ApplicationPaused;

        private void OnApplicationPause(bool pauseStatus)
        {
            ApplicationPaused?.Invoke(pauseStatus);
        }
    }
}