using System;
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
    public override void InstallBindings()
    {
        Container.BindInstances(_biomeAssets);
        Container.BindInstances(_mapConfig);
    }
}