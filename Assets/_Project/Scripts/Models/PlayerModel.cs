using System;

public class PlayerModel : IDisposable
{
    public PlayerModel(GameConfig config)
    {
        Health = new Health(config.PlayerMaxHealth);
    }
    
    public Health Health { get; }

    public void Dispose()
    {
        Health.Dispose();
    }
}