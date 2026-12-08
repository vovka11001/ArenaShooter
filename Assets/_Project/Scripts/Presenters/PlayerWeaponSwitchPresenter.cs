using System;
using R3;
using Zenject;

public class PlayerWeaponSwitchPresenter : IInitializable, IDisposable
{
    private readonly PlayerInputView _inputView;
    private readonly PlayerModel _playerModel;
    private readonly PlayerWeaponView _weaponView;
    private readonly PlayerView _playerView;
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    public PlayerWeaponSwitchPresenter(PlayerInputView playerInputView, PlayerModel playerModel,
        PlayerWeaponView weaponView, PlayerView playerView)
    {
        _inputView = playerInputView;
        _playerModel = playerModel;
        _weaponView = weaponView;
        _playerView = playerView;
    }

    public void Initialize()
    {
        _inputView.SwitchWeaponPressed.Subscribe(_ => _playerModel.SwitchWeapon()).AddTo(_subscriptions);
        _playerModel.CurrentWeapon.Subscribe(ShowWeapon).AddTo(_subscriptions);
    }

    private void ShowWeapon(WeaponType weapon)
    {
        _weaponView.Show(weapon);
        _playerView.Animator.SetWeapon(weapon);
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
    }
}