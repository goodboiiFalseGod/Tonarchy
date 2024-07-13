using System;
using Tonarchy.MiniGame.Api.Http.DTO;

namespace Tonarchy.MiniGame.Components
{
    [Serializable]
    public struct InstalledHero
    {
        public HeroDTO Hero;
        public float ActiveTime;
    }
}
