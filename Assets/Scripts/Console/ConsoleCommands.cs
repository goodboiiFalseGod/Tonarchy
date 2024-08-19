using IngameDebugConsole;
using UnityEditor;
using UnityEngine;

namespace Tonarchy.MiniGame.Console
{
    public class ConsoleCommands : MonoBehaviour
    {
#if UNITY_EDITOR
        [MenuItem("Game/Clear save")]
        private static void DoSomething()
        {
            ClearSave();
        }
#endif
        
        [ConsoleMethod( "DelSave", "Clear current save" )]
        public static void DeleteSave()
        {
            ClearSave();
        }

        private static void ClearSave()
        {
            PlayerPrefs.SetInt("ClearSave", 1);
        }
    }
}