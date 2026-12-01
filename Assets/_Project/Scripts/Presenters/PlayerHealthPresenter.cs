using System;
using R3;
using UnityEngine;
using Zenject;

public class PlayerHealthPresenter : IInitializable,IDisposable
{
    private readonly PlayerView _playerView;
    private readonly PlayerModel _playerModel;
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    public PlayerHealthPresenter(PlayerView playerView, PlayerModel playerModel)
    {
        _playerView = playerView;
        _playerModel = playerModel;
    }

    public void Initialize()
    {
        _playerView.HitReceiver.HitReceived.Subscribe(_playerModel.Health.TakeDamage).AddTo(_subscriptions);
        _playerModel.Health.Died.Subscribe(_ => Debug.Log("Игрок погиб")).AddTo(_subscriptions);
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
    }
}