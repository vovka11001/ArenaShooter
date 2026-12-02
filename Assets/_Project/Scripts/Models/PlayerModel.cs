using System;
using R3;

public class PlayerModel : IDisposable
{
    private readonly ReactiveProperty<WeaponType> _currentWeapon = new ReactiveProperty<WeaponType>(WeaponType.Ranged);    
    public PlayerModel(GameConfig config)
    {
        Health = new Health(config.PlayerMaxHealth);
    }
    
    public Health Health { get; }
    public ReadOnlyReactiveProperty<WeaponType> CurrentWeapon => _currentWeapon;

    public void Dispose()
    {
        Health.Dispose();
        _currentWeapon.Dispose();
    }

    public void SwitchWeapon()
    {
        _currentWeapon.Value = _currentWeapon.Value == WeaponType.Ranged ? WeaponType.Melee : WeaponType.Ranged;
    }
}