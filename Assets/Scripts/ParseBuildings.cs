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
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class ParseBuildings : EditorWindow
{
    // The name of your application
    const string ApplicationName = "Tonarchy";
    const string SpreadsheetId = "1t4JjZweFk_YlQMfnDKwqi9mHiy99B6vT89Wj7depao4";
    const string StatsSheetName = "B_Stats";
    const string ComboSheetName = "oldB_Combo";
    const int StatsRowFrom = 4;
    const int StatsRowTo = 78;
    const int ComboRowFrom = 5;
    const int ComboRowTo = 294;

    const string TexturesPath = "Assets/Textures/Buildings";
    const string GeneratedPath = "Assets/Prefabs/Buildings/Generated";
    const string BuildingsPrefabPath = "Assets/Prefabs/Buildings/BuildingsBase.prefab";
    const string TagsPath = "Assets/Prefabs/HexagonAuthoting/Tags";

    readonly List<string> EmptyBuildingsNames = new List<string>() { "H_Empty", "B_Empty" };

    IntegerField StatsRowFromField;
    IntegerField StatsRowToField;

    IntegerField ComboRowFromField;
    IntegerField ComboRowToField;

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

        root.Add(new Label("\n"));

        root.Add(new Label("Stats Row From"));
        StatsRowFromField = new IntegerField() { value = StatsRowFrom };
        root.Add(StatsRowFromField);

        root.Add(new Label("Stats Row To"));
        StatsRowToField = new IntegerField() { value = StatsRowTo };
        root.Add(StatsRowToField);

        root.Add(new Label("\n\n"));

        root.Add(new Label("Combo Row From"));
        ComboRowFromField = new IntegerField() { value = ComboRowFrom };
        root.Add(ComboRowFromField);

        root.Add(new Label("Combo Row To"));
        ComboRowToField = new IntegerField() { value = ComboRowTo };
        root.Add(ComboRowToField);

        root.Add(new Label("\n"));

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

        // var buildingsData = FetchStats(service);

        // // Creating new assets
        // foreach (var item in buildingsData)
        // {
        //     var objectToDuplicate = AssetDatabase.LoadAssetAtPath<GameObject>(BuildingsPrefabPath);

        //     // Modify the object before creating the prefab
        //     GameObject newObject = Instantiate(objectToDuplicate);
        //     newObject.transform.position = new Vector3(
        //         objectToDuplicate.transform.position.x + 1,
        //         objectToDuplicate.transform.position.y,
        //         objectToDuplicate.transform.position.z
        //     );

        //     newObject.name = item.Building_Name;
        //     var texture = AssetDatabase.LoadAssetAtPath<Sprite>(
        //         $"{TexturesPath}/{item.Building_Name.Trim()}/{item.Building_Name.Trim()}_{item.B_Level}.png"
        //     );

        //     // Adding texture
        //     if (texture is not null)
        //         newObject.GetComponent<HexagonPrefab>().Sprite = texture;

        //     // Setting appearance rule
        //     newObject.GetComponent<AppearenceRuleBaseChance>().BaseChance =
        //         item.B_Appear_BaseChance ?? 0;

        //     // Adding Hexgaon type tag
        //     var tagObg = AssetDatabase.LoadAssetAtPath<GameObject>(
        //         $"{TagsPath}/{item.Required_Hex}.prefab"
        //     );

        //     newObject.GetComponent<PlacementRuleTagsInRadius>().AddTag(tagObg);

        //     // Create the prefab
        //     PrefabUtility.SaveAsPrefabAsset(
        //         newObject,
        //         $"{GeneratedPath}/{item.Building_Name.Trim()}{item.B_Level}.prefab"
        //     );

        //     // Clean up the temporary GameObject in the scene
        //     DestroyImmediate(newObject);
        // }

        // // Refresh the AssetDatabase to show the new prefab
        // AssetDatabase.Refresh();

        // Combos
        var combos = FetchCombos(service)
            // filtering empty buildings
            .Where(x =>
                !EmptyBuildingsNames.Contains(x.Building)
                && !EmptyBuildingsNames.Contains(x.BuildingNear)
            )
            .ToList();
        // Filtering duplicates
        var filteredCombos = new List<CombosDataDTO>();
        for (int i = 0; i < combos.Count; i++)
        {
            if (
                !filteredCombos.Any(x =>
                    x.Building == combos[i].BuildingNear && x.BuildingNear == combos[i].Building
                )
            )
                filteredCombos.Add(combos[i]);
        }

        foreach (
            var combo in filteredCombos //Directory.GetFiles(GeneratedPath).Where(x => !x.EndsWith(".meta"))
        )
        {
            /*  var gameObject = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
              var gameObjectNameBase = gameObject.name.Remove(gameObject.name.Length - 1, 1).Trim();
              var itemCombos = combos.Where(x => x.Building.Trim() == gameObjectNameBase).ToList();
  
              foreach (var combo in itemCombos)
              {
                  ParsePlacementRuleTagsCombo(gameObject, combo);
                  ParseAdjacencyRuleTagsCombo(gameObject, combo);
              }
  
              var gameObjectLevel = Convert.ToInt32(
                  gameObject.name.Substring(gameObject.name.Length - 1)
              );
  
              var mergeRuleWithSelfComponent = gameObject.GetComponent<MergeRuleWithSelf>();
              if (gameObjectLevel < 5)
                  mergeRuleWithSelfComponent.UpgradedHexagon =
                      AssetDatabase.LoadAssetAtPath<HexagonPrefab>(
                          $"{GeneratedPath}/{gameObjectNameBase}{gameObjectLevel + 1}.prefab"
                      );
              else
                  DestroyImmediate(mergeRuleWithSelfComponent, true);*/

            var rootGameObject = AssetDatabase.LoadAssetAtPath<GameObject>(
                $"{GeneratedPath}/Root/{combo.Building}.prefab"
            );
            if (rootGameObject is null)
            {
                var objectToDuplicate = AssetDatabase.LoadAssetAtPath<GameObject>(
                    BuildingsPrefabPath
                );
                // Modify the object before creating the prefab
                GameObject newObject = Instantiate(objectToDuplicate);
                newObject.transform.position = new Vector3(
                    objectToDuplicate.transform.position.x + 1,
                    objectToDuplicate.transform.position.y,
                    objectToDuplicate.transform.position.z
                );

                newObject.name = combo.Building.Trim();

                // Create the prefab
                rootGameObject = PrefabUtility.SaveAsPrefabAsset(
                    newObject,
                    $"{GeneratedPath}/Root/{newObject.name}.prefab"
                );
                // Clean up the temporary GameObject in the scene
                DestroyImmediate(newObject);
            }
        }
        AssetDatabase.Refresh();

        // after all root buildings creation
        foreach (
            var rootBuildingPath in Directory
                .GetFiles($"{GeneratedPath}/Root")
                .Where(x => !x.EndsWith(".meta"))
        )
        {
            var rootBuilding = AssetDatabase.LoadAssetAtPath<GameObject>(rootBuildingPath);
            ParsePlacementRuleTagsCombo(rootBuilding, combos);
            ParseAdjacencyRuleTagsCombo(rootBuilding, combos);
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

    private List<BuildingsDataDTO> FetchStats(SheetsService service)
    { // Define the range of data you want to retrieve from the sheet
        string range = $"{StatsSheetName}!B{StatsRowFromField.value}:N{StatsRowToField.value}"; // Modify this range as needed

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
        return buildingsData;
    }

    private List<CombosDataDTO> FetchCombos(SheetsService service)
    {
        string range = $"{ComboSheetName}!B{ComboRowFromField.value}:N{ComboRowToField.value}";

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
                        // BuildingLevel = Convert.ToInt32(row[1].ToString().Replace("LvL-", "")),
                        BuildingNear = row[1].ToString(),
                        // BuildingNearLevel = Convert.ToInt32(row[3].ToString().Replace("LvL-", "")),
                        Radius = Convert.ToInt32(row.ElementAtOrDefault(2)),
                        Bonus = Convert.ToInt32(row.ElementAtOrDefault(3)),
                    }
                );
            }
        else
            Debug.Log("No combo data found.");

        return combosData;
    }

    private void ParsePlacementRuleTagsCombo(GameObject building, List<CombosDataDTO> combos)
    {
        var filteredCombos = combos.Where(x => x.Building == building.name).ToList();

        foreach (var combo in filteredCombos)
        {
            if (combo.Bonus > 0)
            {
                var placementRuleComponent = building
                    .GetComponents<PlacementRuleTagsInRadius>()
                    .ToList()
                    .FirstOrDefault(x => x.Radius == combo.Radius);

                if (placementRuleComponent is null)
                {
                    placementRuleComponent = building.AddComponent<PlacementRuleTagsInRadius>();
                    placementRuleComponent.Radius = combo.Radius;
                }

                placementRuleComponent.AddTag(
                    AssetDatabase.LoadAssetAtPath<GameObject>(
                        $"{GeneratedPath}/Root/{combo.BuildingNear}.prefab"
                    )
                );
            }
        }
    }

    private void ParseAdjacencyRuleTagsCombo(GameObject building, List<CombosDataDTO> combos)
    {
        var filteredCombos = combos.Where(x => x.Building == building.name).ToList();

        foreach (var combo in filteredCombos)
        {
            if (combo.Bonus != 0)
            {
                var placementRuleComponent = building
                    .GetComponents<AdjacencyRuleTagsInRadius>()
                    .ToList()
                    .FirstOrDefault(x => x.Radius == combo.Radius);

                if (placementRuleComponent is null)
                {
                    placementRuleComponent = building.AddComponent<AdjacencyRuleTagsInRadius>();

                    placementRuleComponent.Radius = combo.Radius;
                }

                placementRuleComponent.AddTag(
                    AssetDatabase.LoadAssetAtPath<GameObject>(
                        $"{GeneratedPath}/Root/{combo.BuildingNear}.prefab"
                    ),
                    combo.Bonus
                );
            }
        }
    }
}

#endif
