using Tonarchy.MiniGame.UI;
using UnityEngine;

public class HexagonDataUIView : MonoBehaviour
{
    [SerializeField] private IncomeWindow _incomeWindowView;
    [SerializeField] private HeroesWindow _heroesWindowView;

    public HeroesWindow HeroesWindow => _heroesWindowView;
    public IncomeWindow IncomeWindow => _incomeWindowView;

    private void Start()
    {
        _incomeWindowView.gameObject.SetActive(false);
        _heroesWindowView.gameObject.SetActive(false);
    }
}
