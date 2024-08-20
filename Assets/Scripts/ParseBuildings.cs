#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Authoring;
using Authoring.AppearanceRules;
using Cysharp.Threading.Tasks;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class ParseBuildings : EditorWindow
{
    // The name of your application
    const string ApplicationName = "Tonarchy";
    const string SpreadsheetId = "1t4JjZweFk_YlQMfnDKwqi9mHiy99B6vT89Wj7depao4";
    const string SheetName = "B_Stats";
    const int RowFrom = 4;
    const int RowTo = 78;

    const string TexturesPath = "Assets/Textures/Buildings";
    const string GeneratedPath = "Assets/Prefabs/Buildings/Generated";
    const string BuildingsPrefabPath = "Assets/Prefabs/HexagonAuthoting/Buildings.prefab";

    [MenuItem("Tools/Parse Buildings Assets")]
    public static void ShowParseBuildings()
    {
        var wnd = GetWindow<ParseBuildings>();
        wnd.titleContent = new GUIContent("Parse Buildings Assets");
    }

    public void CreateGUI()
    {
        // Each editor window contains a root VisualElement object
        VisualElement root = rootVisualElement;

        // Create button
        Button button = new Button();
        button.name = "button";
        button.text = "Parse!";

        button.clicked += CreateAssets;

        root.Add(button);
    }

    private void CreateAssets()
    {
        var service = new SheetsService(
            new BaseClientService.Initializer()
            {
                ApiKey = "AIzaSyAFNRVvBSANkHGhoxyIQ-JNXDRED4UBU90",
                ApplicationName = ApplicationName,
            }
        );

        // Define the range of data you want to retrieve from the sheet
        string range = $"{SheetName}!B{RowFrom}:N{RowTo}"; // Modify this range as needed

        // Create the request to get data from the specified range
        SpreadsheetsResource.ValuesResource.GetRequest request = service.Spreadsheets.Values.Get(
            SpreadsheetId,
            range
        );

        // Execute the request and fetch the data
        ValueRange response = request.Execute();
        IList<IList<object>> values = response.Values;

        var buildingsData = new List<BuildingsDataDTO>();

        // Output the retrieved data
        if (values != null && values.Count > 0)
            foreach (var row in values)
                buildingsData.Add(ParseData(string.Join(", ", row)));
        else
            Debug.Log("No data found.");

        foreach (var item in buildingsData)
        {
            var objectToDuplicate = AssetDatabase.LoadAssetAtPath<GameObject>(
                BuildingsPrefabPath //     $"{DefaultsPath}/{item.Building_Name}.prefab"
            );

            // Modify the object before creating the prefab
            GameObject newObject = Instantiate(objectToDuplicate);
            newObject.transform.position = new Vector3(
                objectToDuplicate.transform.position.x + 1,
                objectToDuplicate.transform.position.y,
                objectToDuplicate.transform.position.z
            );

            newObject.name = item.Building_Name;
            var texture = AssetDatabase.LoadAssetAtPath<Sprite>(
                $"{TexturesPath}/{item.Building_Name}/{item.Building_Name}{item.B_Level}.png"
            );
            if (texture is not null)
                newObject.GetComponent<HexagonPrefab>().Sprite = texture;

            newObject.GetComponent<AppearenceRuleBaseChance>().BaseChance =
                item.B_Appear_BaseChance ?? 0;

            string prefabPath = Path.Combine(
                GeneratedPath,
                item.Building_Name + item.B_Level + ".prefab"
            );

            // Create the prefab
            PrefabUtility.SaveAsPrefabAsset(newObject, prefabPath);

            // Clean up the temporary GameObject in the scene
            DestroyImmediate(newObject);

            // Refresh the AssetDatabase to show the new prefab
        }
        AssetDatabase.Refresh();
    }

    private BuildingsDataDTO ParseData(string dataChunk)
    {
        var dataArray = dataChunk.Split(',');

        var res = new BuildingsDataDTO()
        {
            Building_Name = dataArray[0],
            B_Level = Convert.ToInt32(dataArray[1].Replace("LvL-", "")),
            B_Object_Tags = dataArray[2],
            B_Sprite_Name = dataArray[3],
            B_ForUpgrade = dataArray[4],
            B_UpgradeTime = Convert.ToInt32(dataArray[5]),
            B_BaseInc_FAYRb = Convert.ToInt32(dataArray[6]),
            B_BaseInc_AO = Convert.ToInt32(dataArray[7]),
            b_power = Convert.ToDouble(dataArray[8], CultureInfo.InvariantCulture),
            B_Appear_BaseChance =
                dataArray[9] != " "
                    ? float.Parse(dataArray[9], CultureInfo.InvariantCulture)
                    : null,
            B_MinimalChance = Convert.ToInt32(dataArray[10]),
            B_Appear_k_ChanceDown =
                dataArray.ElementAtOrDefault(11) != " "
                    ? Convert.ToDouble(
                        dataArray.ElementAtOrDefault(11),
                        CultureInfo.InvariantCulture
                    )
                    : null,
            when_chance_is_min =
                dataArray.ElementAtOrDefault(12) != " "
                    ? Convert.ToInt32(dataArray.ElementAtOrDefault(12))
                    : null,
        };
        return res;
    }
}
#endif
