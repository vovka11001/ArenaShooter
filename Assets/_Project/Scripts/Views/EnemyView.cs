using UnityEngine;
using UnityEngine.AI;
using Zenject;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyView : MonoBehaviour
{
    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private HitReceiverView _hitReceiver;
    
    public HitReceiverView HitReceiver => _hitReceiver;
    public Vector3 Position => transform.position;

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