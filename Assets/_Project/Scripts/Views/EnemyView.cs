using UnityEngine;
using UnityEngine.AI;
using Zenject;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyView : MonoBehaviour
{
    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private HitReceiverView _hitReceiver;
    [SerializeField] private ParticleSystem _spawnSmoke;

    private ParticleSystem[] _spawnSmokeSystems;
    
    public HitReceiverView HitReceiver => _hitReceiver;
    public Vector3 Position => transform.position;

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
        Destroy(gameObject);
    }

    public void SetStopDistance(float stopDistance)
    {
        _agent.stoppingDistance = stopDistance;
    }
    
    public class Factory : PlaceholderFactory<EnemyView>{}
    public class BossFactory : PlaceholderFactory<EnemyView>{}
}