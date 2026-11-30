using System;
using R3;
using Zenject;

public class EnemyPresenter : IDisposable
{
    private readonly EnemyView _view;
    private readonly IPlayerTarget _playerTarget;
    private readonly Health _health;
    private readonly TimeSpan _repathInterval;
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    public EnemyPresenter(EnemyView view, GameConfig config, IPlayerTarget playerTarget)
    {
        _view = view;
        _playerTarget = playerTarget;
        _health = new Health(config.EnemyMaxHealth);
        _repathInterval = TimeSpan.FromSeconds(config.EnemyRepathIntervalSeconds);
        
        _view.SetMoveSpeed(config.EnemyMoveSpeed);
    }

    public Observable<Unit> Died => _health.Died;

    public void Initialize()
    {
        _view.HitReceiver.HitReceived.Subscribe(_health.TakeDamage).AddTo(_subscriptions);
        _health.Died.Subscribe(_ => HandleDeath()).AddTo(_subscriptions);
        
        ChasePlayer();
        
        Observable.Interval(_repathInterval).Subscribe(_ => ChasePlayer()).AddTo(_subscriptions);
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
        _health.Dispose();
    }

    private void ChasePlayer()
    {
        _view.MoveTo(_playerTarget.Position);
    }

    private void HandleDeath()
    {
        _subscriptions.Dispose();
        _view.PlayDeath();
    }
    
    public class Factory : PlaceholderFactory<EnemyView,EnemyPresenter>{}
}