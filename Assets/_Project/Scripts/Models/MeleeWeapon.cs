using System;
using R3;

public class MeleeWeapon : IDisposable
{
    private readonly Subject<Unit> _swingRequested = new Subject<Unit>();

    public MeleeWeapon(GameConfig config)
    {
        Damage = config.MeleeDamage;
        Reach = config.MeleeReach;
        Radius = config.MeleeRadius;
        Swung = _swingRequested.ThrottleFirst(TimeSpan.FromSeconds(config.MeleeCooldownSeconds));
    }
    
    public int Damage { get; }
    public float Reach { get; }
    public float Radius { get; }
    public Observable<Unit> Swung { get; }

    public void Swing()
    {
        _swingRequested.OnNext(Unit.Default);
    }

    public void Dispose()
    {
        _swingRequested.Dispose();
    }
}