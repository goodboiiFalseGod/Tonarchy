using System;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
    [Serializable]
    public class BuildingsDataDTO
    {
        public string Required_Hex { get; set; }
        public string Building_Name { get; set; }
        public int B_Level { get; set; }
        public string B_Object_Tags { get; set; }
        public string B_Sprite_Name { get; set; }
        public string B_ForUpgrade { get; set; }
        public int B_UpgradeTime { get; set; }
        public int B_BaseInc_FAYRb { get; set; }
        public int B_BaseInc_AO { get; set; }
        public double b_power { get; set; }
        public float? B_Appear_BaseChance { get; set; }
        public int B_MinimalChance { get; set; }
        public double? B_Appear_k_ChanceDown { get; set; }
        public int? when_chance_is_min { get; set; }
    }
}
