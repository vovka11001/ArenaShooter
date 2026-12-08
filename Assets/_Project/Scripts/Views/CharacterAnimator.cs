using UnityEngine;

[RequireComponent(typeof(Animator))]
public class CharacterAnimator : MonoBehaviour
{
    private const int BaseLayerIndex = 0;
    private const int ActionsLayerIndex = 1;

    [SerializeField] private Animator _animator;
    [SerializeField] private float _moveDampSeconds = 0.1f;
    [SerializeField] private float _deathFadeSeconds = 0.15f;

    private void Reset()
    {
        _animator = GetComponent<Animator>();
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
        _animator.SetTrigger(AnimationHashes.Parameters.Shoot);
    }

    public void PlaySlash()
    {
        _animator.SetTrigger(AnimationHashes.Parameters.Slash);
    }

    public void PlayHit()
    {
        _animator.SetTrigger(AnimationHashes.Parameters.Hit);
    }

    public void PlayDeath()
    {
        _animator.SetBool(AnimationHashes.Parameters.IsDead, true);
        _animator.CrossFadeInFixedTime(AnimationHashes.States.Death, _deathFadeSeconds, BaseLayerIndex);

        if (_animator.layerCount > ActionsLayerIndex)
            _animator.CrossFadeInFixedTime(AnimationHashes.States.Empty, _deathFadeSeconds, ActionsLayerIndex);
    }
}
