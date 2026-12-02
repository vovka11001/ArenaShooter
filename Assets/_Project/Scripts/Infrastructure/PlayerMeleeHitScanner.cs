using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMeleeHitScanner : MonoBehaviour, IMeleeHitScanner
{
    private const int MaxHits = 16;

    [SerializeField] private Transform _origin;
    [SerializeField] private float _attackHeight = 1f;
    [SerializeField] private LayerMask _hitMask;
    
    private readonly Collider[] _hitsBuffer = new Collider[MaxHits];
    private readonly List<HitReceiverView> _receivers = new List<HitReceiverView>();

    private Vector3 _lastScanCenter;
    private float _lastScanRadius;

    public IReadOnlyList<HitReceiverView> Scan(float reach, float radius)
    {
        _receivers.Clear();

        Vector3 center = _origin.position + Vector3.up * _attackHeight + _origin.forward * reach;
        int hitCount = Physics.OverlapSphereNonAlloc(center, radius, _hitsBuffer, _hitMask);

        for (int i = 0; i < hitCount; i++)
            if (_hitsBuffer[i].TryGetComponent(out HitReceiverView hitReceiverView))
                _receivers.Add(hitReceiverView);
        
        _lastScanCenter = center;
        _lastScanRadius = radius;
        
        return _receivers;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(_lastScanCenter, _lastScanRadius);
    }
}