using System;
using R3;
using UnityEngine;
using Zenject;

public class EnemyPresenter : IDisposable
{
    private const float DebugLogDistance = 4f;

    private readonly float _spawnSmokeSeconds;
    private readonly EnemyView _view;
    private readonly IPlayerTarget _playerTarget;
    private readonly Health _health;
    private readonly TimeSpan _repathInterval;
    private readonly MeleeAttack _attack;
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    public EnemyPresenter(EnemyView view,EnemyStats stats, GameConfig config, IPlayerTarget playerTarget)
    {
        _spawnSmokeSeconds = config.EnenemySpawnSmokeSeconds;
        _view = view;
        _playerTarget = playerTarget;
        _health = new Health(stats.MaxHealth);
        _attack = new MeleeAttack(stats.AttackDamage, stats.AttackRange, stats.AttackCoolDownSeconds);
        _repathInterval = TimeSpan.FromSeconds(config.EnemyRepathIntervalSeconds);
        
        _view.SetMoveSpeed(stats.MoveSpeed);
        _view.SetStopDistance(stats.StoppingDistance);
    }

    public Observable<Unit> Died => _health.Died;

    public void Initialize()
    {
        _view.PlaySpawnSmoke(_spawnSmokeSeconds);
        _view.HitReceiver.HitReceived.Subscribe(HandleHit).AddTo(_subscriptions);
        _health.Died.Subscribe(_ => HandleDeath()).AddTo(_subscriptions);

        ChasePlayer();

        Observable.Interval(_repathInterval).Subscribe(_ => ChasePlayer()).AddTo(_subscriptions);
        Observable.EveryUpdate().Subscribe(_ => UpdateEnemy()).AddTo(_subscriptions);

        _attack.Performed.Subscribe(_ => _view.Animator.PlaySlash()).AddTo(_subscriptions);
        _view.Animator.AttackStruck.Subscribe(_ => StrikePlayer()).AddTo(_subscriptions);
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
        _health.Dispose();
        _attack.Dispose();
    }

    private void ChasePlayer()
    {
        _view.MoveTo(_playerTarget.Position);
    }

    private void UpdateEnemy()
    {
        _view.Animator.SetMoveDirection(_view.LocalMoveDirection);
        TryAttackPlayer();
    }

    private void TryAttackPlayer()
    {
        if (_view.Animator.IsAttacking)
            return;

        _attack.TryAttack(GetSqrDistanceToPlayer());
    }

    private void StrikePlayer()
    {
        if (_attack.IsInRange(GetSqrDistanceToPlayer()))
            _playerTarget.HitReceiver.ReceiveHit(_attack.Damage);
    }

    private float GetSqrDistanceToPlayer()
    {
        return (_playerTarget.Position - _view.Position).sqrMagnitude;
    }

    private void HandleHit(int damage)
    {
        _health.TakeDamage(damage);

        if (_health.IsDead == false)
            _view.Animator.PlayHit();
    }

    private void HandleDeath()
    {
        _subscriptions.Dispose();
        _view.PlayDeath();
    }
    
    public class Factory : PlaceholderFactory<EnemyView,EnemyStats,EnemyPresenter>{}
}