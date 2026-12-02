using System;
using R3;
using Zenject;

public class PlayerMeleePresenter : IInitializable, IDisposable
{
    private readonly PlayerInputView _inputView;
    private readonly PlayerModel _playerModel;
    private readonly MeleeWeapon _weapon;
    private readonly IMeleeHitScanner _hitScanner;
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    public PlayerMeleePresenter(PlayerInputView inputView, PlayerModel playerModel, MeleeWeapon weapon,
        IMeleeHitScanner hitScanner)
    {
        _inputView = inputView;
        _playerModel = playerModel;
        _weapon = weapon;
        _hitScanner = hitScanner;
    }

    public void Initialize()
    {
        _inputView.FirePressed.Where(_ => _playerModel.CurrentWeapon.CurrentValue == WeaponType.Melee).Subscribe(_ => _weapon.Swing())
            .AddTo(_subscriptions);
        _weapon.Swung.Subscribe(_ => HandleSwing()).AddTo(_subscriptions);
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