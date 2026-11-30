using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Configs/GameConfig")]
public class GameConfig : ScriptableObject
{
    [SerializeField] private float _playerMoveSpeed = 5f;
    [SerializeField] private float _fireCooldownSeconds = 0.25f;
    [SerializeField] private float _shotRange = 100f;
    [SerializeField] private int _rangedDamage = 25;
    [SerializeField] private int _enemyMaxHealth = 75;
    [SerializeField] private float _enemyMoveSpeed = 3.5f;
    [SerializeField] private float _enemyRepathIntervalSeconds = 0.25f;
    
    public float PlayerMoveSpeed => _playerMoveSpeed;
    public float FireCooldownSeconds => _fireCooldownSeconds;
    public float ShotRange => _shotRange;
    public int RangedDamage => _rangedDamage;
    public int EnemyMaxHealth => _enemyMaxHealth;
    public float EnemyMoveSpeed => _enemyMoveSpeed;
    public float EnemyRepathIntervalSeconds => _enemyRepathIntervalSeconds;
}