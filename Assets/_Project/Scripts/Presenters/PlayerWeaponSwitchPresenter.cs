using System;
using R3;
using Zenject;

public class PlayerWeaponSwitchPresenter : IInitializable, IDisposable
{
    private readonly PlayerInputView _inputView;
    private readonly PlayerModel _playerModel;
    private readonly PlayerWeaponView _weaponView;
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    public PlayerWeaponSwitchPresenter(PlayerInputView playerInputView, PlayerModel playerModel,
        PlayerWeaponView weaponView)
    {
        _inputView = playerInputView;
        _playerModel = playerModel;
        _weaponView = weaponView;
    }

    public void Initialize()
    {
        _inputView.SwitchWeaponPressed.Subscribe(_ => _playerModel.SwitchWeapon()).AddTo(_subscriptions);
        _playerModel.CurrentWeapon.Subscribe(_weaponView.Show).AddTo(_subscriptions);
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
    }
}