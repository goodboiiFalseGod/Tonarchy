using System;
using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Components
{
    [Serializable]
    public struct AvailableDraws : ISavebleComponent
    {
        public int AvaialbleDraw;
        public DateTime NextIncomeTime;
        
        public string GetJson()
        {
            return JsonConvert.SerializeObject(this);
        }
    }
}