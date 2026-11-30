using System;
using System.Collections.Generic;
using R3;
using UnityEngine;
using Zenject;

public class EnemySpawner : IInitializable, IDisposable
{
    private readonly EnemyView.Factory _viewFactory;
    private readonly EnemyPresenter.Factory _presenterFactory;
    private readonly EnemySpawnPointsView _spawnPoints;
    private readonly List<EnemyPresenter> _aliveEnemies = new List<EnemyPresenter>();
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    public EnemySpawner(EnemyView.Factory viewFactory, EnemyPresenter.Factory presenterFactory,
        EnemySpawnPointsView spawnPoints)
    {
        _viewFactory = viewFactory;
        _presenterFactory = presenterFactory;
        _spawnPoints = spawnPoints;
    }

    public void Initialize()
    {
        foreach (var position in _spawnPoints.GetPositions())
            Spawn(position);
    }

    public void Dispose()
    {
        _subscriptions.Dispose();

        foreach (var enemy in _aliveEnemies )
            enemy.Dispose();
        
        _aliveEnemies.Clear();
    }

    private void Spawn(Vector3 position)
    {
        EnemyView view = _viewFactory.Create();
        view.PlaceAt(position);
        
        EnemyPresenter enemy = _presenterFactory.Create(view);
        enemy.Initialize();
        
        enemy.Died.Take(1).Subscribe(_ => HandleEnemyDied(enemy)).AddTo(_subscriptions);
        
        _aliveEnemies.Add(enemy);
    }

    private void HandleEnemyDied(EnemyPresenter enemy)
    {
        _aliveEnemies.Remove(enemy);
        enemy.Dispose();
    }
}