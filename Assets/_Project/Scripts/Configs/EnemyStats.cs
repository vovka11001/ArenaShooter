using System;
using UnityEngine;

[Serializable]
public class EnemyStats
{
    [SerializeField] private int _maxHealth = 75;
    [SerializeField] private int _attackDamage = 10;
    [SerializeField] private float _moveSpeed = 3.5f;
    [SerializeField] private float _attackRange = 2f;
    [SerializeField] private float _stoppingDistance = 1.5f;
    [SerializeField] private float _attackCoolDownSeconds = 1f;
    
    public int MaxHealth => _maxHealth;
    public int AttackDamage => _attackDamage;
    public float MoveSpeed => _moveSpeed;
    public float AttackRange => _attackRange;
    public float StoppingDistance => _stoppingDistance;
    public float AttackCoolDownSeconds => _attackCoolDownSeconds;
}