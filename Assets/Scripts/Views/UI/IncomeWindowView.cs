using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
    public class IncomeWindow : MonoBehaviour
    {
        [SerializeField] private FogIncomeView _fogIncomeView;
        [SerializeField] private PopulationIncomeView _populationIncomeView;
        [SerializeField] private LevelUpButtonView _levelUpButtonView;

        public FogIncomeView FogIncomeView => _fogIncomeView;
        public PopulationIncomeView PopulationIncomeView => _populationIncomeView;
        public LevelUpButtonView LevelUpButtonView => _levelUpButtonView;
    }
}
