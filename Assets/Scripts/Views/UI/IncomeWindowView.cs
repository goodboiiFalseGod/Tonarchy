using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
    public class IncomeWindow : MonoBehaviour
    {
        [SerializeField] private FogIncomeView _fogIncomeView;
        [SerializeField] private PopulationIncomeView _populationIncomeView;

        public FogIncomeView FogIncomeView => _fogIncomeView;
        public PopulationIncomeView PopulationIncomeView => _populationIncomeView;
    }
}
