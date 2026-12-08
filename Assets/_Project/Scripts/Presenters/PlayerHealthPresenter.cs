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
        _playerView.HitReceiver.HitReceived.Subscribe(HandleHit).AddTo(_subscriptions);
        _playerModel.Health.Died.Subscribe(_ => _playerView.Animator.PlayDeath()).AddTo(_subscriptions);
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
    }

    private void HandleHit(int damage)
    {
        _playerModel.Health.TakeDamage(damage);

        if (_playerModel.Health.IsDead == false)
            _playerView.Animator.PlayHit();
    }
}