using System;
using R3;
using TMPro;
using Zenject;

public class HudPresenter : IInitializable, IDisposable
{
    private readonly IReadOnlyHealth _playerHealth;
    private readonly WaveDirector _waveDirector;
    private readonly PlayerHealthBarView _healthBarView;
    private readonly WaveCounterView _waveCounterView;
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    public HudPresenter(PlayerModel playerModel, WaveDirector waveDirector, WaveCounterView waveCounterView,
        PlayerHealthBarView healthBarView)
    {
        _playerHealth = playerModel.Health;
        _waveDirector = waveDirector;
        _healthBarView = healthBarView;
        _waveCounterView = waveCounterView;
    }

    public void Initialize()
    {
        _playerHealth.Current.Subscribe(current => _healthBarView.SetHealth(current,_playerHealth.Max)).AddTo(_subscriptions);
        _waveDirector.CurrentWaveNumber.Where(waveNumber => waveNumber != WaveDirector.NoWaveNumber)
            .Subscribe(waveNumber => _waveCounterView.Show(waveNumber, _waveDirector.TotalWaves)).AddTo(_subscriptions);
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
    }
}