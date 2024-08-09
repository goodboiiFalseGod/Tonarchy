using IngameDebugConsole;
using UnityEditor;
using UnityEngine;

namespace Tonarchy.MiniGame.Console
{
    public class ConsoleCommands
    {
        [ConsoleMethod( "DelSave", "Clear current save" )]
        public static void DeleteSave()
        {
            PlayerPrefs.SetInt("ClearSave", 1);
        }
    }
}