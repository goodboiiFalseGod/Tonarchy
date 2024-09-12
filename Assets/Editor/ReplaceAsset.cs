using UnityEditor;
using UnityEngine;
using System.IO;

public class ReplaceAsset : Editor
{
    [MenuItem("Assets/Replace Asset", false, 0)]
    static void ReplaceSelectedAsset()
    {
        // Получаем путь к выбранному ассету
        string selectedAssetPath = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (string.IsNullOrEmpty(selectedAssetPath))
        {
            Debug.LogError("No asset selected!");
            return;
        }

        // Открываем диалоговое окно для импорта нового ассета
        string newAssetPath = EditorUtility.OpenFilePanel("Import New Asset", "", "");
        if (string.IsNullOrEmpty(newAssetPath))
        {
            Debug.LogError("No new asset selected!");
            return;
        }

        // Копируем новый ассет в директорию проекта, используя старое имя ассета
        string oldAssetName = Path.GetFileName(selectedAssetPath);
        string newAssetDirectory = Path.GetDirectoryName(selectedAssetPath);
        string newAssetDestination = Path.Combine(newAssetDirectory, oldAssetName);

        // Удаляем старый ассет
        AssetDatabase.DeleteAsset(selectedAssetPath);

        // Копируем новый ассет с именем старого ассета
        File.Copy(newAssetPath, newAssetDestination, true);
        AssetDatabase.Refresh();

        Debug.Log($"Asset {oldAssetName} replaced successfully!");
    }
}
