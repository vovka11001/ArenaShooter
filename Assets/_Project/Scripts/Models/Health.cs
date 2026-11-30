using System;
using R3;

public class Health : IReadOnlyHealth, IDisposable
{
    private const int MinHealth = 0;
    private const int MinDamage = 1;

    private readonly ReactiveProperty<int> _current;
    private readonly Subject<Unit> _died = new Subject<Unit>();

    public Health(int max)
    {
        _current = new ReactiveProperty<int>(max);
        Max = max;
    }
    
    public int Max { get; }
    public ReadOnlyReactiveProperty<int> Current => _current;
    public Observable<Unit> Died => _died;
    public bool IsDead => _current.Value <= MinHealth;

    public void TakeDamage(int amount)
    {
        if (IsDead || amount < MinDamage)
            return;
        
        _current.Value = Math.Max(_current.Value - amount, MinHealth);
        
        if (IsDead)
            _died.OnNext(Unit.Default);
    }

    public void Dispose()
    {
        _current.Dispose();
        _died.Dispose();
    }
}