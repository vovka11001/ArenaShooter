using System;
using R3;
using UnityEngine;
using Zenject;

public class PlayerShootingPresenter : IInitializable, IDisposable
{
    private readonly PlayerInputView _inputView;
    private readonly RangedWeapon _weapon;
    private readonly IShotRayCaster _shotRayCaster;
    private readonly PlayerModel _playerModel;
    private readonly PlayerView _playerView;
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    public PlayerShootingPresenter(PlayerInputView playerInputView, RangedWeapon rangedWeapon, IShotRayCaster shotRayCaster
        , PlayerModel playerModel, PlayerView playerView)

    {
        _inputView = playerInputView;
        _weapon = rangedWeapon;
        _shotRayCaster = shotRayCaster;
        _playerModel = playerModel;
        _playerView = playerView;
    }

    public void Initialize()
    {
        _inputView.FirePressed.Where(_ => _playerModel.CurrentWeapon.CurrentValue == WeaponType.Ranged
                && _playerView.Animator.IsAttacking == false)
            .Subscribe(_ => _weapon.PullTrigger()).AddTo(_subscriptions);
        _weapon.Fired.Where(_ => _playerModel.Health.IsDead == false).Subscribe(_ => _playerView.Animator.PlayShoot())
            .AddTo(_subscriptions);
        _playerView.Animator.AttackStruck.Where(weapon => weapon == WeaponType.Ranged).Subscribe(_ => HandleShot())
            .AddTo(_subscriptions);
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
    }

    private void HandleShot()
    {
        if (_shotRayCaster.TryGetHit(_weapon.Range, out RaycastHit hit) == false)
            return;
        
        if (hit.collider.TryGetComponent(out HitReceiverView hitReceiverView))
            hitReceiverView.ReceiveHit(_weapon.Damage);
    }
}