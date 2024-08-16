using System.IO;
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
#if UNITY_EDITOR
            string path = System.IO.Path.Combine(Application.persistentDataPath, "save.json");
            File.Delete(path);
#else
            PlayerPrefs.SetInt("ClearSave", 1);
#endif
        }
    }
}