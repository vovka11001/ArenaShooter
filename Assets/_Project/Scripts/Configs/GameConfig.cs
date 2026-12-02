using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Configs/GameConfig")]
public class GameConfig : ScriptableObject
{
    [SerializeField] private int _meleeDamage = 40;
    [SerializeField] private int _playerMaxHealth = 100;
    [SerializeField] private int _rangedDamage = 25;
    [SerializeField] private float _meleeReach = 1.2f;
    [SerializeField] private float _meleeRadius = 1f;
    [SerializeField] private float _meleeCooldownSeconds = 0.6f;
    [SerializeField] private float _playerMoveSpeed = 5f;
    [SerializeField] private float _fireCooldownSeconds = 0.25f;
    [SerializeField] private float _shotRange = 100f;
    [SerializeField] private float _enemyRepathIntervalSeconds = 0.25f;
    [SerializeField] private float _enemySpawnIntervalSeconds = 0.8f;
    [SerializeField] private float _delayBetweenWavesSeconds = 4f;
    [SerializeField] private float _restartDelaySeconds = 2f;
    [SerializeField] private float _enemySpawnSmokeSeconds = 5f;
    [SerializeField] private EnemyStats _regularEnemy = new EnemyStats();
    [SerializeField] private EnemyStats _boss = new EnemyStats();
    [SerializeField] private WaveSettings[] _waves;
    
    public float PlayerMoveSpeed => _playerMoveSpeed;
    public float FireCooldownSeconds => _fireCooldownSeconds;
    public float ShotRange => _shotRange;
    public int RangedDamage => _rangedDamage;
    public float EnemyRepathIntervalSeconds => _enemyRepathIntervalSeconds;
    public int PlayerMaxHealth => _playerMaxHealth;
    public EnemyStats RegularEnemy => _regularEnemy;
    public EnemyStats Boss => _boss;
    public IReadOnlyList<WaveSettings> Waves => _waves;
    public float DelayBetweenWavesSeconds => _delayBetweenWavesSeconds;
    public float EnemySpawnIntervalSeconds => _enemySpawnIntervalSeconds;
    public float RestartDelaySeconds => _restartDelaySeconds;
    public int MeleeDamage => _meleeDamage;
    public float MeleeReach => _meleeReach;
    public float MeleeRadius => _meleeRadius;
    public float MeleeCooldownSeconds => _meleeCooldownSeconds;
    public float EnenemySpawnSmokeSeconds => _enemySpawnSmokeSeconds;
}