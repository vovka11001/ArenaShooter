using UnityEngine;
using Zenject;

public class GameInstaller : MonoInstaller
{
    private const string EnemiesGroupName = "Enemies";
    
    [SerializeField] private GameConfig _gameConfig;
    [SerializeField] private PlayerInputView _playerInputView;
    [SerializeField] private CameraView _cameraView;
    [SerializeField] private PlayerView _playerView;
    [SerializeField] private CameraShotRayCaster _shotRayCaster;
    [SerializeField] private EnemyView _enemyPrefab;
    [SerializeField] private EnemySpawnPointsView _enemySpawnPoints;
     
    public override void InstallBindings()
    {
        BindConfigs();
        BindPlayer();
        BindEnemies();
    }

    private void BindConfigs()
    {
        Container.BindInstance(_gameConfig);
    }

    private void BindPlayer()
    {
        Container.BindInstance(_playerInputView);
        Container.BindInstance(_cameraView);
        Container.BindInterfacesAndSelfTo<PlayerView>().FromInstance(_playerView);
        Container.BindInterfacesTo<PlayerMovementPresenter>().AsSingle();
        Container.BindInterfacesAndSelfTo<RangedWeapon>().AsSingle();
        Container.Bind<IShotRayCaster>().FromInstance(_shotRayCaster);
        Container.BindInterfacesTo<PlayerShootingPresenter>().AsSingle();
    }

    private void BindEnemies()
    {
        Container.BindInstance(_enemySpawnPoints);
        Container.BindFactory<EnemyView,EnemyView.Factory>().FromComponentInNewPrefab(_enemyPrefab).UnderTransformGroup(EnemiesGroupName);
        Container.BindFactory<EnemyView, EnemyPresenter, EnemyPresenter.Factory>();
        Container.BindInterfacesTo<EnemySpawner>().AsSingle();
    }
}