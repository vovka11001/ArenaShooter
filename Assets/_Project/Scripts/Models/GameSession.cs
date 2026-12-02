using System;
using R3;
using Zenject;

public class GameSession : IInitializable, IDisposable
{
    private readonly PlayerModel _playerModel;
    private readonly WaveDirector _waveDirector;
    private readonly ReactiveProperty<GameState> _state =  new ReactiveProperty<GameState>(GameState.Playing);
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    public GameSession(PlayerModel playerModel, WaveDirector waveDirector)
    {
        _playerModel = playerModel;
        _waveDirector = waveDirector;
    }

    public ReadOnlyReactiveProperty<GameState> State => _state;

    public void Initialize()
    {
        _playerModel.Health.Died.Subscribe(_ => Finish(GameState.Lost)).AddTo(_subscriptions);
        _waveDirector.AllWavesCompleted.Subscribe(_ => Finish(GameState.Won)).AddTo(_subscriptions);
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
        _state.Dispose();
    }

    private void Finish(GameState result)
    {
        if (_state.Value != GameState.Playing)
            return;
        
        _state.Value = result;
    }
}