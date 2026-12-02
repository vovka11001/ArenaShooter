using System;
using R3;
using Zenject;

public class GameFlowPresenter : IInitializable, IDisposable
{
    private readonly GameSession _session;
    private readonly PlayerInputView _inputView;
    private readonly VictoryWindowView _victoryWindow;
    private readonly ISceneReloader _sceneReloader;
    private readonly TimeSpan _restartDelay;
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();
    
    public GameFlowPresenter(GameSession session, PlayerInputView inputView, VictoryWindowView victoryWindow
        , ISceneReloader sceneReloader, GameConfig config)
    {
      _session = session;
      _inputView = inputView;
      _victoryWindow = victoryWindow;
      _sceneReloader = sceneReloader;
      _restartDelay = TimeSpan.FromSeconds(config.RestartDelaySeconds);
    }

    public void Initialize()
    {
        _session.State.Where(state => state != GameState.Playing).Subscribe(_ => _inputView.DisableInput()).AddTo(_subscriptions);
        _session.State.Where(state => state == GameState.Lost).Subscribe(_ => ScheludeRestart()).AddTo(_subscriptions);
        _session.State.Where(state => state == GameState.Won).Subscribe(_ => _victoryWindow.Show()).AddTo(_subscriptions);
        _victoryWindow.RestartClicked.Subscribe(_ => _sceneReloader.Reload()).AddTo(_subscriptions);
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
    }

    private void ScheludeRestart()
    {
        Observable.Timer(_restartDelay).Subscribe(_ => _sceneReloader.Reload()).AddTo(_subscriptions);
    }
}