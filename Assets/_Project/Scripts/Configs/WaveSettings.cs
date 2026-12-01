using System;
using UnityEngine;

[Serializable]
public class WaveSettings
{
    [SerializeField] private int _regularEnemyCount = 4;
    [SerializeField] private int _bossCount = 1;

    public int RegularEnemyCount => _regularEnemyCount;
    public int BossCount => _bossCount;
    public int TotalEnemyCount => _regularEnemyCount + _bossCount;
}