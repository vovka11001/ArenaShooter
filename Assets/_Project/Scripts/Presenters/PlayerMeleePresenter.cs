using System;
using R3;
using Zenject;

public class PlayerMeleePresenter : IInitializable, IDisposable
{
    private readonly PlayerInputView _inputView;
    private readonly PlayerModel _playerModel;
    private readonly MeleeWeapon _weapon;
    private readonly IMeleeHitScanner _hitScanner;
    private readonly PlayerView _playerView;
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    public PlayerMeleePresenter(PlayerInputView inputView, PlayerModel playerModel, MeleeWeapon weapon,
        IMeleeHitScanner hitScanner, PlayerView playerView)
    {
        _inputView = inputView;
        _playerModel = playerModel;
        _weapon = weapon;
        _hitScanner = hitScanner;
        _playerView = playerView;
    }

    public void Initialize()
    {
        _inputView.FirePressed.Where(_ => _playerModel.CurrentWeapon.CurrentValue == WeaponType.Melee
                && _playerView.Animator.IsAttacking == false)
            .Subscribe(_ => _weapon.Swing())
            .AddTo(_subscriptions);
        _weapon.Swung.Where(_ => _playerModel.Health.IsDead == false).Subscribe(_ => _playerView.Animator.PlaySlash())
            .AddTo(_subscriptions);
        _playerView.Animator.AttackStruck.Where(weapon => weapon == WeaponType.Melee).Subscribe(_ => HandleSwing())
            .AddTo(_subscriptions);
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
    }

    private void HandleSwing()
    {
        foreach(HitReceiverView receiver in _hitScanner.Scan(_weapon.Reach, _weapon.Radius))
            receiver.ReceiveHit(_weapon.Damage);
    }
}