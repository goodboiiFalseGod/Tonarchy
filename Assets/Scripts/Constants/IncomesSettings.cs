using UnityEngine;

namespace Tonarchy.MiniGame.Constants
{
    [CreateAssetMenu(fileName = "IncomeSettings", menuName = "ScriptableObjects/IncomeSettings")]
    public class IncomesSettings : ScriptableObject
    {
        public int NewDrawTickTime => _newDrawTickTime;
        public int NewDrawCount => _newDrawCount;
        public int AoToNewRecord => _aOToNewRecord;
        public int RecordDrawReward => _recordDrawReward;
        public int FyreIncomeTime => _fyreIncomeTime;
        public int FyreCollectThreshold => _fyreCollectThreshold;
        public int PackSizeOnOneDraw => _packSizeOnOneDraw;
        
        [SerializeField] private int _newDrawTickTime;
        [SerializeField] private int _newDrawCount;
        [SerializeField] private int _aOToNewRecord;
        [SerializeField] private int _recordDrawReward;
        [SerializeField] private int _fyreIncomeTime;
        [SerializeField] private int _fyreCollectThreshold;
        [SerializeField] private int _packSizeOnOneDraw;
    }
}