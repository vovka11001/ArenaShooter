using System;
using System.Collections.Generic;
using R3;
using UnityEngine;

public class EnemySpawner : IDisposable
{
    private readonly EnemyView.Factory _viewFactory;
    private readonly EnemyView.BossFactory _bossViewFactory;
    private readonly EnemyPresenter.Factory _presenterFactory;
    private readonly EnemySpawnPointsView _spawnPoints;
    private readonly GameConfig _config;
    private readonly List<EnemyPresenter> _aliveEnemies = new List<EnemyPresenter>();
    private readonly Subject<Unit> _enemyDied =  new Subject<Unit>();
    private readonly Subject<Vector3> _enemySpawned = new Subject<Vector3>();
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    public EnemySpawner(EnemyView.Factory viewFactory,EnemyView.BossFactory bossFactory, EnemyPresenter.Factory presenterFactory,
        EnemySpawnPointsView spawnPoints, GameConfig config)
    {
        _viewFactory = viewFactory;
        _presenterFactory = presenterFactory;
        _spawnPoints = spawnPoints;
        _config = config;
        _bossViewFactory = bossFactory;
    }

    public Observable<Unit> EnemyDied => _enemyDied;
    public Observable<Vector3> EnemySpawned => _enemySpawned;
    public int AliveCount => _aliveEnemies.Count;

    public void Spawn(EnemyKind kind)
    {
        Vector3 positon = _spawnPoints.GetRandomPosition();
        
        EnemyView view = CreateView(kind);
        view.PlaceAt(positon);
        
        EnemyPresenter enemy = _presenterFactory.Create(view, GetStats(kind));
        enemy.Initialize();
        
        enemy.Died.Take(1).Subscribe(_ => HandleEnemyDied(enemy)).AddTo(_subscriptions);
        
        _aliveEnemies.Add(enemy);
        _enemySpawned.OnNext(positon);
    }
    
    public void Dispose()
    {
        _subscriptions.Dispose();

        foreach (var enemy in _aliveEnemies )
            enemy.Dispose();
        
        _aliveEnemies.Clear();
        _enemySpawned.Dispose();
    }

    private EnemyView CreateView(EnemyKind kind)
    {
        return kind switch
        {
            EnemyKind.Regular => _viewFactory.Create(),EnemyKind.Boss => _bossViewFactory.Create(),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
        };
    }

    private EnemyStats GetStats(EnemyKind kind)
    {
        return kind switch
        {
            EnemyKind.Regular => _config.RegularEnemy,EnemyKind.Boss => _config.Boss,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
        };
    }
    
    private void HandleEnemyDied(EnemyPresenter enemy)
    {
        _aliveEnemies.Remove(enemy);
        enemy.Dispose();
        _enemyDied.OnNext(Unit.Default);
    }
}