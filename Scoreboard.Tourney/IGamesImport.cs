namespace Scoreboard.Tourney
{
    public interface IGamesImport
    {
        GameList Games { get; }

        void AddGames(GameList games);
    }
}
