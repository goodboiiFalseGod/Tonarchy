using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
    public class IncomeWindow : MonoBehaviour
    {
        [SerializeField] private FogIncomeView _fogIncomeView;
        [SerializeField] private PopulationIncomeView _populationIncomeView;
        [SerializeField] private ButtonBarView _buttonBarView;
        [SerializeField] private IncomeCounter _incomeCounter;

        public FogIncomeView FogIncomeView => _fogIncomeView;
        public PopulationIncomeView PopulationIncomeView => _populationIncomeView;
        public ButtonBarView ButtonBarView => _buttonBarView;
        public IncomeCounter IncomeCounter => _incomeCounter;
    }
}
