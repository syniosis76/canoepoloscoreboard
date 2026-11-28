using System;
using System.IO;

namespace Scoreboard.Tests;

[CollectionDefinition("Score Tests")]
public class ScoreCollection : ICollectionFixture<SavedGamesBackup>
{
}

public sealed class SavedGamesBackup : IDisposable
{
    private readonly string _gamesFile;
    private readonly string _backupFile;
    private readonly bool _existed;

    public SavedGamesBackup()
    {
        _gamesFile = Path.Combine(Score.AppDataFolder, "currentgames.xml");
        _backupFile = _gamesFile + ".testbackup";
        _existed = File.Exists(_gamesFile);
        if (_existed)
        {
            File.Copy(_gamesFile, _backupFile, true);
        }
    }

    public void Dispose()
    {
        try
        {
            if (_existed)
            {
                if (File.Exists(_backupFile))
                {
                    File.Copy(_backupFile, _gamesFile, true);
                    File.Delete(_backupFile);
                }
            }
            else if (File.Exists(_gamesFile))
            {
                File.Delete(_gamesFile);
            }
        }
        catch
        {
            // Best effort restore; ignore failures.
        }
    }
}
