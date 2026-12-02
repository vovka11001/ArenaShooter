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
    [SerializeField] private EnemyView _bossPrefab;
    [SerializeField] private EnemySpawnPointsView _enemySpawnPoints;
    [SerializeField] private PlayerHealthBarView _playerHealthBarView;
    [SerializeField] private WaveCounterView _waveCounterView;
    [SerializeField] private VictoryWindowView _victoryWindowView;
    [SerializeField] private PlayerMeleeHitScanner _playerMeleeHitScanner;
    [SerializeField] private PlayerWeaponView _playerWeaponView;
     
    public override void InstallBindings()
    {
        BindConfigs();
        BindPlayer();
        BindEnemies();
        BindGameFlow();
        BindHud();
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
        Container.BindInterfacesAndSelfTo<PlayerModel>().AsSingle();
        Container.BindInterfacesTo<PlayerHealthPresenter>().AsSingle();
        Container.BindInterfacesAndSelfTo<MeleeWeapon>().AsSingle();
        Container.Bind<IMeleeHitScanner>().FromInstance(_playerMeleeHitScanner);
        Container.BindInstance(_playerWeaponView);
        Container.BindInterfacesTo<PlayerMeleePresenter>().AsSingle();
        Container.BindInterfacesTo<PlayerWeaponSwitchPresenter>().AsSingle();
    }

    private void BindEnemies()
    {
        Container.BindInstance(_enemySpawnPoints);
        Container.BindFactory<EnemyView,EnemyView.Factory>().FromComponentInNewPrefab(_enemyPrefab).UnderTransformGroup(EnemiesGroupName);
        Container.BindFactory<EnemyView,EnemyView.BossFactory>().FromComponentInNewPrefab(_bossPrefab).UnderTransformGroup(EnemiesGroupName);
        Container.BindFactory<EnemyView, EnemyStats, EnemyPresenter, EnemyPresenter.Factory>();
        Container.BindInterfacesAndSelfTo<EnemySpawner>().AsSingle();
        Container.BindInterfacesAndSelfTo<WaveDirector>().AsSingle();
    }

    private void BindHud()
    {
        Container.BindInstance(_waveCounterView);
        Container.BindInstance(_playerHealthBarView);
        Container.BindInterfacesTo<HudPresenter>().AsSingle();
    }

    private void BindGameFlow()
    {
        Container.BindInterfacesAndSelfTo<GameSession>().AsSingle();
        Container.BindInterfacesTo<GameFlowPresenter>().AsSingle();
        Container.Bind<ISceneReloader>().To<SceneReloader>().AsSingle();
        Container.BindInstance(_victoryWindowView);
    }
}