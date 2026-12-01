using System;
using System.Collections.Generic;
using R3;
using Zenject;

public class WaveDirector : IInitializable, IDisposable
{
    public const int NoWaveNumber = 0;
    
    private const int FirstWaveIndex = 0;
    private const int WaveIndexToNumberOffset = 1;
    private const int NoKills = 0;
    
    private int _currentWaveIndex;
    private int _killedInWave;
    
    private readonly GameConfig _config;
    private readonly EnemySpawner _spawner;
    private readonly TimeSpan _spawnInterval;
    private readonly TimeSpan _delayBetweenWaves;
    
    private readonly ReactiveProperty<int> _currentWaveNumber = new ReactiveProperty<int>(NoWaveNumber);
    private readonly Subject<Unit> _allWavesCompleted = new Subject<Unit>();
    private readonly Queue<EnemyKind> _spawnQueue = new Queue<EnemyKind>();
    private readonly SerialDisposable _pendingWork = new SerialDisposable();
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    public WaveDirector(GameConfig config, EnemySpawner spawner)
    {
        _config = config;
        _spawner = spawner;
        _spawnInterval = TimeSpan.FromSeconds(config.EnemySpawnIntervalSeconds);
        _delayBetweenWaves = TimeSpan.FromSeconds(config.DelayBetweenWavesSeconds);
    }
    
    public ReadOnlyReactiveProperty<int> CurrentWaveNumber => _currentWaveNumber;
    public Observable<Unit> AllWavesCompleted => _allWavesCompleted;
    public int TotalWaves => _config.Waves.Count;
    
    private WaveSettings CurrentWave => _config.Waves[_currentWaveIndex];

    public void Initialize()
    {
        _spawner.EnemyDied.Subscribe(_ => HandleEnemyDied()).AddTo(_subscriptions);
        StartWave(FirstWaveIndex);
    }

    public void Dispose()
    {
        _pendingWork.Dispose();
        _subscriptions.Dispose();
        _allWavesCompleted.Dispose();
        _currentWaveNumber.Dispose();
    }
    
    private void StartWave(int waveIndex)
    {
        _currentWaveIndex = waveIndex;
        _killedInWave = NoKills;
        FillSpawnQueue(CurrentWave);
        
        _currentWaveNumber.Value = waveIndex + WaveIndexToNumberOffset;
        
        _pendingWork.Disposable = Observable.Interval(_spawnInterval).Take(_spawnQueue.Count)
            .Subscribe(_ => _spawner.Spawn(_spawnQueue.Dequeue()));
    }

    private void FillSpawnQueue(WaveSettings wave)
    {
        _spawnQueue.Clear();
        
        for(int i = 0; i < wave.RegularEnemyCount; i ++)
            _spawnQueue.Enqueue(EnemyKind.Regular);
        for (int i = 0; i < wave.BossCount; i++)
            _spawnQueue.Enqueue(EnemyKind.Boss);
    }

    private void HandleEnemyDied()
    {
        _killedInWave++;
        
        if(_killedInWave < CurrentWave.TotalEnemyCount)
            return;

        CompleteWave();
    }

    private void CompleteWave()
    {
        int nextWaveIndex = _currentWaveIndex + WaveIndexToNumberOffset;

        if (nextWaveIndex >= _config.Waves.Count)
        {
            _allWavesCompleted.OnNext(Unit.Default);
            return;
        }
        
        _pendingWork.Disposable = Observable.Timer(_delayBetweenWaves).Subscribe(_ => StartWave(nextWaveIndex));
    }
}