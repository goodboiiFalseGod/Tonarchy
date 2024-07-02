using System;
using Tonarchy.MiniGame.Components;
using UnityEngine;

[Serializable]
public struct HexagonSaveData
{
    public Vector2Int Position;
    public Fog Health;
    public Population Population;
    public FogGrowthData FogGrowthData;
    public Cooldown Cooldown;
}
