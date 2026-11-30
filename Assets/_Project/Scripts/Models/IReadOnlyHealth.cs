using R3;

public interface IReadOnlyHealth 
{
    int Max { get; }
    ReadOnlyReactiveProperty<int> Current { get; }
    Observable<Unit> Died { get; }
    bool IsDead { get; }
}