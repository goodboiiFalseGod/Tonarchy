#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Authoring.AppearanceRules;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Newtonsoft.Json;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Authoring;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class ParseBuildings : EditorWindow
{
    // The name of your application
    const string ApplicationName = "Tonarchy";
    const string SpreadsheetId = "1t4JjZweFk_YlQMfnDKwqi9mHiy99B6vT89Wj7depao4";
    const string StatsSheetName = "B_Stats";
    const string ComboSheetName = "B_Combo";
    const int RowFrom = 4;
    const int RowTo = 78;

    const string TexturesPath = "Assets/Textures/Buildings";
    const string GeneratedPath = "Assets/Prefabs/Buildings/Generated";
    const string BuildingsPrefabPath = "Assets/Prefabs/Buildings/BuildingsBase.prefab";
    const string TagsPath = "Assets/Prefabs/HexagonAuthoting/Tags";

    IntegerField RowFromField;
    IntegerField RowToField;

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

        root.Add(new Label("Row From"));
        RowFromField = new IntegerField() { value = RowFrom };
        root.Add(RowFromField);

        root.Add(new Label("Row To"));
        RowToField = new IntegerField() { value = RowTo };
        root.Add(RowToField);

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
        string range = $"{StatsSheetName}!B{RowFromField.value}:N{RowToField.value}"; // Modify this range as needed

        // Create the request to get data from the specified range
        var request = service.Spreadsheets.Values.Get(SpreadsheetId, range);

        // Execute the request and fetch the data
        var response = request.Execute();
        var values = response.Values;

        var buildingsData = new List<BuildingsDataDTO>();

        // Output the retrieved data
        if (values != null && values.Count > 0)
            foreach (var row in values)
                buildingsData.Add(ParseData(string.Join(", ", row)));
        else
            Debug.Log("No data found.");

        // Creating new assets
        foreach (var item in buildingsData)
        {
            var objectToDuplicate = AssetDatabase.LoadAssetAtPath<GameObject>(BuildingsPrefabPath);

            // Modify the object before creating the prefab
            GameObject newObject = Instantiate(objectToDuplicate);
            newObject.transform.position = new Vector3(
                objectToDuplicate.transform.position.x + 1,
                objectToDuplicate.transform.position.y,
                objectToDuplicate.transform.position.z
            );

            newObject.name = item.Building_Name;
            var texture = AssetDatabase.LoadAssetAtPath<Sprite>(
                $"{TexturesPath}/{item.Building_Name.Trim()}/{item.Building_Name.Trim()}{item.B_Level}.png"
            );

            // Adding texture
            if (texture is not null)
                newObject.GetComponent<HexagonPrefab>().Sprite = texture;

            // Setting appearance rule
            newObject.GetComponent<AppearenceRuleBaseChance>().BaseChance =
                item.B_Appear_BaseChance ?? 0;

            // Adding Hexgaon type tag
            var tagObg = AssetDatabase.LoadAssetAtPath<GameObject>(
                $"{TagsPath}/{item.Required_Hex}.prefab"
            );

            newObject.GetComponent<PlacementRuleTagsInRadius>().AddTag(tagObg);

            // Create the prefab
            PrefabUtility.SaveAsPrefabAsset(
                newObject,
                $"{GeneratedPath}/{item.Building_Name.Trim()}{item.B_Level}.prefab"
            );

            // Clean up the temporary GameObject in the scene
            DestroyImmediate(newObject);
        }
        // Refresh the AssetDatabase to show the new prefab
        AssetDatabase.Refresh();

        // Combos
        var combos = FetchCombos(service);
        foreach (
            var assetPath in Directory.GetFiles(GeneratedPath).Where(x => !x.EndsWith(".meta"))
        )
        {
            var gameObject = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            var gameObjectNameBase = gameObject.name.Remove(gameObject.name.Length - 1, 1).Trim();
            var itemCombos = combos.Where(x => x.Building.Trim() == gameObjectNameBase).ToList();

            foreach (var combo in itemCombos)
            {
                // ParseRuleTagsCombo<PlacementRuleTagsInRadius>(gameObject, combo);
                // ParseRuleTagsCombo<AdjacencyRuleTagsInRadius>(gameObject, combo);
                ParsePlacementRuleTagsCombo(gameObject, combo);
                AdjacencyRuleTagsCombo(gameObject, combo);
            }
        }
    }

    private BuildingsDataDTO ParseData(string dataChunk)
    {
        var dataArray = dataChunk.Split(',');

        var res = new BuildingsDataDTO()
        {
            Required_Hex = dataArray[0],
            Building_Name = dataArray[1],
            B_Level = Convert.ToInt32(dataArray[2].Replace("LvL-", "")),
            B_Object_Tags = dataArray[3],
            B_Sprite_Name = dataArray[4],
            B_ForUpgrade = dataArray[5],
            B_UpgradeTime = Convert.ToInt32(dataArray[6]),
            B_BaseInc_FAYRb = Convert.ToInt32(dataArray[7]),
            B_BaseInc_AO = Convert.ToInt32(dataArray[8]),
            b_power = Convert.ToDouble(dataArray[9], CultureInfo.InvariantCulture),
            B_Appear_BaseChance =
                dataArray[10] != " "
                    ? float.Parse(dataArray[10], CultureInfo.InvariantCulture)
                    : null,
            B_MinimalChance = Convert.ToInt32(dataArray[11]),
            B_Appear_k_ChanceDown =
                dataArray.ElementAtOrDefault(12) != " "
                    ? Convert.ToDouble(
                        dataArray.ElementAtOrDefault(12),
                        CultureInfo.InvariantCulture
                    )
                    : null,
            when_chance_is_min =
                dataArray.ElementAtOrDefault(13) != " "
                    ? Convert.ToInt32(dataArray.ElementAtOrDefault(13))
                    : null,
        };
        return res;
    }

    private List<CombosDataDTO> FetchCombos(SheetsService service)
    {
        var from = 5;
        var to = 6378;

        string range = $"{ComboSheetName}!B{from}:N{to}";

        var request = service.Spreadsheets.Values.Get(SpreadsheetId, range);

        var response = request.Execute();
        var values = response.Values;

        //  Filtering empty entries
        values = values.Where(x => x.Count > 1).ToList();

        var combosData = new List<CombosDataDTO>();

        if (values != null && values.Count > 0)
            foreach (var row in values)
            {
                combosData.Add(
                    new CombosDataDTO()
                    {
                        Building = row[0].ToString(),
                        BuildingLevel = Convert.ToInt32(row[1].ToString().Replace("LvL-", "")),
                        BuildingNear = row[2].ToString(),
                        BuildingNearLevel = Convert.ToInt32(row[3].ToString().Replace("LvL-", "")),
                        Radius = Convert.ToInt32(row.ElementAtOrDefault(4)),
                        Bonus = Convert.ToInt32(row.ElementAtOrDefault(5)),
                    }
                );
            }
        else
            Debug.Log("No combo data found.");

        return combosData;
    }

    private void ParsePlacementRuleTagsCombo(GameObject gameObject, CombosDataDTO combo)
    {
        var placementRuleComponents = gameObject
            .GetComponents<PlacementRuleTagsInRadius>()
            .ToList();

        // First one comes from Hexagon Type tag
        if (placementRuleComponents.Count == 1)
        {
            var comp = gameObject.AddComponent<PlacementRuleTagsInRadius>();

            comp.AddTag(
                AssetDatabase.LoadAssetAtPath<GameObject>(
                    $"{GeneratedPath}/{combo.BuildingNear}{combo.BuildingNearLevel}.prefab"
                )
            );
            comp.Radius = combo.Radius;
        }
        else
        {
            var exisitingComponent = placementRuleComponents.FirstOrDefault(x =>
                x.Radius == combo.Radius
            );

            // If we already have a component with the same radius - add new tag
            if (exisitingComponent is not null)
            {
                exisitingComponent.AddTag(
                    AssetDatabase.LoadAssetAtPath<GameObject>(
                        $"{GeneratedPath}/{combo.BuildingNear}{combo.BuildingNearLevel}.prefab"
                    )
                );
            }
            // Otherwise - create new component
            else
            {
                var comp = gameObject.AddComponent<PlacementRuleTagsInRadius>();
                comp.AddTag(
                    AssetDatabase.LoadAssetAtPath<GameObject>(
                        $"{GeneratedPath}/{combo.BuildingNear}{combo.BuildingNearLevel}.prefab"
                    )
                );
                comp.Radius = combo.Radius;
            }
        }
    }

    private void AdjacencyRuleTagsCombo(GameObject gameObject, CombosDataDTO combo)
    {
        var adjacencyRuleComponents = gameObject
            .GetComponents<AdjacencyRuleTagsInRadius>()
            .ToList();

        // First one comes from Hexagon Type tag
        if (adjacencyRuleComponents.Count == 1)
        {
            var comp = gameObject.AddComponent<AdjacencyRuleTagsInRadius>();

            comp.AddTag(
                AssetDatabase.LoadAssetAtPath<GameObject>(
                    $"{GeneratedPath}/{combo.BuildingNear}{combo.BuildingNearLevel}.prefab"
                ),
                combo.Bonus
            );
            comp.Radius = combo.Radius;
        }
        else
        {
            var exisitingComponent = adjacencyRuleComponents.FirstOrDefault(x =>
                x.Radius == combo.Radius
            );

            // If we already have a component with the same radius - add new tag
            if (exisitingComponent is not null)
            {
                exisitingComponent.AddTag(
                    AssetDatabase.LoadAssetAtPath<GameObject>(
                        $"{GeneratedPath}/{combo.BuildingNear}{combo.BuildingNearLevel}.prefab"
                    ),
                    combo.Bonus
                );
            }
            // Otherwise - create new component
            else
            {
                var comp = gameObject.AddComponent<AdjacencyRuleTagsInRadius>();
                comp.AddTag(
                    AssetDatabase.LoadAssetAtPath<GameObject>(
                        $"{GeneratedPath}/{combo.BuildingNear}{combo.BuildingNearLevel}.prefab"
                    ),
                    combo.Bonus
                );
                comp.Radius = combo.Radius;
            }
        }
    }

    private void ParseRuleTagsCombo<T>(GameObject gameObject, CombosDataDTO combo)
        where T : Component, IAddRuleTag
    {
        //AdjacencyRuleTagsInRadius

        var adjacencyRuleComponents = gameObject.GetComponents<T>().ToList();

        // First one comes from Hexagon Type tag
        if (adjacencyRuleComponents.Count == 1)
        {
            var comp = gameObject.AddComponent<T>();

            comp.AddTag(
                AssetDatabase.LoadAssetAtPath<GameObject>(
                    $"{GeneratedPath}/{combo.BuildingNear}{combo.BuildingNearLevel}.prefab"
                )
            );
            comp.Radius = combo.Radius;
        }
        else
        {
            var exisitingComponent = adjacencyRuleComponents
                .Skip(1)
                .FirstOrDefault(x => x.Radius == combo.Radius);

            // If we already have a component with the same radius - add new tag
            if (exisitingComponent is not null)
            {
                exisitingComponent.AddTag(
                    AssetDatabase.LoadAssetAtPath<GameObject>(
                        $"{GeneratedPath}/{combo.BuildingNear}{combo.BuildingNearLevel}.prefab"
                    )
                );
            }
            // Otherwise - create new component
            else
            {
                var comp = gameObject.AddComponent<T>();
                comp.AddTag(
                    AssetDatabase.LoadAssetAtPath<GameObject>(
                        $"{GeneratedPath}/{combo.BuildingNear}{combo.BuildingNearLevel}.prefab"
                    )
                );
                comp.Radius = combo.Radius;
            }
        }
    }
}

class CombosDataDTO
{
    public string Building { get; set; }
    public int BuildingLevel { get; set; }
    public string BuildingNear { get; set; }
    public int BuildingNearLevel { get; set; }
    public int Radius { get; set; }
    public int Bonus { get; set; }
}
#endif
