using System;
using R3;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class CharacterAnimator : MonoBehaviour
{
    private const int BaseLayerIndex = 0;
    private const int ActionsLayerIndex = 1;

    [SerializeField] private Animator _animator;
    [SerializeField] private AnimationEventReceiver _eventReceiver;
    [SerializeField] private float _moveDampSeconds = 0.1f;
    [SerializeField] private float _deathFadeSeconds = 0.15f;

    private readonly Subject<WeaponType> _attackStruck = new Subject<WeaponType>();

    private WeaponType? _pendingAttack;
    private int _pendingTriggerHash;
    private int _pendingStateHash;
    private IDisposable _eventSubscription;

    public Observable<WeaponType> AttackStruck => _attackStruck;
    public bool IsAttacking => _pendingAttack.HasValue;

    private void Reset()
    {
        _animator = GetComponent<Animator>();
        _eventReceiver = GetComponent<AnimationEventReceiver>();
    }

    private void Awake()
    {
        _eventSubscription = _eventReceiver.AttackStruck.Subscribe(_ => ReleasePendingAttack());
    }

    private void Update()
    {
        if (IsAttacking && IsPendingAttackAnimationActive() == false)
            CancelInterruptedAttack();
    }

    private void OnDestroy()
    {
        _eventSubscription?.Dispose();
        _attackStruck.Dispose();
    }

    public void SetMoveDirection(Vector2 localDirection)
    {
        _animator.SetFloat(AnimationHashes.Parameters.MoveX, localDirection.x, _moveDampSeconds, Time.deltaTime);
        _animator.SetFloat(AnimationHashes.Parameters.MoveY, localDirection.y, _moveDampSeconds, Time.deltaTime);
    }

    public void SetWeapon(WeaponType weapon)
    {
        _animator.SetBool(AnimationHashes.Parameters.IsMelee, weapon == WeaponType.Melee);
    }

    public void PlayShoot()
    {
        StartAttack(WeaponType.Ranged, AnimationHashes.Parameters.Shoot, AnimationHashes.States.Shoot);
    }

    public void PlaySlash()
    {
        StartAttack(WeaponType.Melee, AnimationHashes.Parameters.Slash, AnimationHashes.States.Slash);
    }

    public void PlayHit()
    {
        if (IsAttacking)
            return;

        _animator.SetTrigger(AnimationHashes.Parameters.Hit);
    }

    public void PlayDeath()
    {
        _pendingAttack = null;
        _animator.SetBool(AnimationHashes.Parameters.IsDead, true);
        _animator.CrossFadeInFixedTime(AnimationHashes.States.Death, _deathFadeSeconds, BaseLayerIndex);

        if (_animator.layerCount > ActionsLayerIndex)
            _animator.CrossFadeInFixedTime(AnimationHashes.States.Empty, _deathFadeSeconds, ActionsLayerIndex);
    }

    private void StartAttack(WeaponType weapon, int triggerHash, int stateHash)
    {
        if (IsAttacking)
            return;

        _pendingAttack = weapon;
        _pendingTriggerHash = triggerHash;
        _pendingStateHash = stateHash;
        _animator.SetTrigger(triggerHash);
    }

    private void ReleasePendingAttack()
    {
        if (_pendingAttack.HasValue == false)
            return;

        WeaponType weapon = _pendingAttack.Value;
        _pendingAttack = null;
        _attackStruck.OnNext(weapon);
    }

    private bool IsPendingAttackAnimationActive()
    {
        if (_animator.GetBool(_pendingTriggerHash))
            return true;

        for (int layerIndex = BaseLayerIndex; layerIndex < _animator.layerCount; layerIndex++)
        {
            if (_animator.GetCurrentAnimatorStateInfo(layerIndex).shortNameHash == _pendingStateHash)
                return true;

            if (_animator.IsInTransition(layerIndex)
                && _animator.GetNextAnimatorStateInfo(layerIndex).shortNameHash == _pendingStateHash)
                return true;
        }

        return false;
    }

    private void CancelInterruptedAttack()
    {
        Debug.LogWarning($"{name}: атака {_pendingAttack} прервана до Animation Event, урон не нанесён.", this);
        _pendingAttack = null;
    }
}
