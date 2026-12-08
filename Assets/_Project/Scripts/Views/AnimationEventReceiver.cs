using R3;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimationEventReceiver : MonoBehaviour
{
    private readonly Subject<Unit> _attackStruck = new Subject<Unit>();

    public Observable<Unit> AttackStruck => _attackStruck;

    // Вызывается Animation Event на клипах атак в момент удара или выстрела.
    private void OnAttackStrike()
    {
        _attackStruck.OnNext(Unit.Default);
    }

    private void OnDestroy()
    {
        _attackStruck.Dispose();
    }
}
