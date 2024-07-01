using System;
using Tonarchy.MiniGame.Components;
using UnityEngine;

[Serializable]
public struct HexagonSaveData
{
    public Vector2Int Position;
    public Health Health;
    public Population Population;
    public FogGrowthData FogGrowthData;
    public Cooldown Cooldown;
}
