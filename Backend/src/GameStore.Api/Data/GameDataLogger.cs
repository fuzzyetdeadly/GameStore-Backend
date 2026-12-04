namespace GameStore.Api.Data;

// Primary constructor used with DI. Args can be used anywhere in class
public class GameDataLogger(GameStoreData data, ILogger<GameDataLogger> logger)
{
    public void PrintGames()
    {
        foreach(var game in data.GetGames())
        {
            logger.LogInformation("Game: Id = {Id}, Name = {Name}", game.Id, game.Name);
        }
    }
}
