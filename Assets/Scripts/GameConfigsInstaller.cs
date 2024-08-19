using Tonarchy.MiniGame.Constants;
using UnityEngine;
using Zenject;

[CreateAssetMenu(fileName = "GameConfigsInstaller", menuName = "Installers/GameConfigsInstaller")]
public class GameConfigsInstaller : ScriptableObjectInstaller<GameConfigsInstaller>
{
    [SerializeField]
    private BiomeAssetsSO _biomeAssets;
    [SerializeField]
    private MapConfig _mapConfig;
    [SerializeField]
    private FogGrowthConfig _fogCooldownConfig;
    [SerializeField]
    private PopGrowthCongif _popGrowthCongif;
    [SerializeField] 
    private PlayerInputConfig _playerInputConfig;
    [SerializeField] 
    private IncomesSettings _incomesSettings;
    [SerializeField] 
    private StatueVariants _statueVariants;

    public override void InstallBindings()
    {
        Container.BindInstances(_biomeAssets);
        Container.BindInstances(_mapConfig);
        Container.BindInstances(_fogCooldownConfig);
        Container.BindInstance(_popGrowthCongif);
        Container.BindInstance(_playerInputConfig);
        Container.BindInstances(_incomesSettings);
        Container.BindInstances(_statueVariants);
    }
}