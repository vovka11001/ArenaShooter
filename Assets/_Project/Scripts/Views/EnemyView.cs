using UnityEngine;
using UnityEngine.AI;
using Zenject;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyView : MonoBehaviour
{
    private const float StoppedSpeed = 0f;

    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private HitReceiverView _hitReceiver;
    [SerializeField] private ParticleSystem _spawnSmoke;
    [SerializeField] private CharacterAnimator _animator;
    [SerializeField] private Collider _bodyCollider;
    [SerializeField] private float _corpseLifetimeSeconds = 3f;

    private ParticleSystem[] _spawnSmokeSystems;

    public HitReceiverView HitReceiver => _hitReceiver;
    public CharacterAnimator Animator => _animator;
    public Vector3 Position => transform.position;

    public Vector2 LocalMoveDirection
    {
        get
        {
            if (_agent.speed <= StoppedSpeed)
                return Vector2.zero;

            Vector3 localVelocity = transform.InverseTransformDirection(_agent.velocity) / _agent.speed;
            return new Vector2(localVelocity.x, localVelocity.z);
        }
    }

    private void Awake()
    {
        _spawnSmokeSystems = GetComponentsInChildren<ParticleSystem>();
    }

    public void PlaySpawnSmoke(float durationSeconds)
    {
        foreach (ParticleSystem smoke in _spawnSmokeSystems)
        {
            ParticleSystem.MainModule main = smoke.main;
            main.duration = durationSeconds;
        }

        _spawnSmoke.Play();
    }

    public void PlaceAt(Vector3 position)
    {
        _agent.Warp(position);
    }

    public void SetMoveSpeed(float speed)
    {
        _agent.speed = speed;
    }

    public void MoveTo(Vector3 destination)
    {
        _agent.SetDestination(destination);
    }

    public void PlayDeath()
    {
        _agent.enabled = false;
        _bodyCollider.enabled = false;
        _animator.PlayDeath();
        Destroy(gameObject, _corpseLifetimeSeconds);
    }

    public void SetStopDistance(float stopDistance)
    {
        _agent.stoppingDistance = stopDistance;
    }

    public class Factory : PlaceholderFactory<EnemyView>{}
    public class BossFactory : PlaceholderFactory<EnemyView>{}
}
