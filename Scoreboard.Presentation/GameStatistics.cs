using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Scoreboard;

namespace Scoreboard.Presentation
{
    public static class GameStatistics
    {
        public static string VersesTeamName(string team1, string team2)
        {
            return team1 + " - " + team2;
        }

        public static string CalculateTopGoalScorers(IEnumerable<Game> games)
        {
            Dictionary<GamePlayer, int> players = new Dictionary<GamePlayer, int>();
            Dictionary<GameTeam, int> teams = new Dictionary<GameTeam, int>();

            foreach (Game game in games)
            {
                GamePlayer lastPlayer = null;
                GameTeam lastTeam = null;
                foreach (GameEvent gameEvent in game.GameEvents)
                {
                    if (gameEvent.EventType == "Goal")
                    {
                        if (!String.IsNullOrWhiteSpace(gameEvent.Player))
                        {
                            GamePlayer player = GamePlayer.AddOrGetGamePlayer(players, null, gameEvent.Team, gameEvent.Player);
                            GamePlayer.AddPoints(players, player, 1);
                            lastPlayer = player;
                        }
                        GameTeam team = GameTeam.AddOrGetGameTeam(teams, null, gameEvent.Team);
                        GameTeam.AddPoints(teams, team, 1);
                        lastTeam = team;
                    }
                    else if (gameEvent.EventType == "No Goal")
                    {
                        if (lastPlayer != null)
                        {
                            GamePlayer.AddPoints(players, lastPlayer, -1);
                        }

                        if (lastTeam != null)
                        {
                            GameTeam.AddPoints(teams, lastTeam, -1);
                        }
                    }
                }
            }

            var sortedPlayers = from player in players
                                orderby player.Value descending
                                    , player.Key.Pool ascending
                                    , player.Key.Team ascending
                                    , player.Key.Player ascending
                                select player;

            var sortedTeams = from team in teams
                              orderby team.Value descending
                                  , team.Key.Team ascending
                              select team;

            StringBuilder statistics = new StringBuilder();
            statistics.AppendLine("Top Goal Scorers");
            statistics.AppendLine();

            if (!sortedPlayers.Any())
            {
                statistics.AppendLine("No goals have been recorded against players.");
            }
            else
            {
                statistics.AppendLine("Top Players");
                statistics.AppendLine();
                statistics.Append("Team");
                statistics.Append("\tPlayer");
                statistics.Append("\tGoals");
                statistics.AppendLine();

                foreach (var player in sortedPlayers)
                {
                    statistics.Append(player.Key.Team);
                    statistics.Append("\t" + player.Key.Player);
                    statistics.Append("\t" + player.Value);
                    statistics.AppendLine();
                }

                statistics.AppendLine();
                statistics.AppendLine("Top Teams");
                statistics.AppendLine();
                statistics.Append("Team");
                statistics.Append("\tGoals");
                statistics.AppendLine();

                foreach (var team in sortedTeams)
                {
                    statistics.Append(team.Key.Team);
                    statistics.Append("\t" + team.Value);
                    statistics.AppendLine();
                }
            }

            return statistics.ToString();
        }

        public static string CalculateStatistics(IEnumerable<Game> games, int winPoints, int drawPoints, int lossPoints)
        {
            Dictionary<GameTeam, int> played = new Dictionary<GameTeam, int>();
            Dictionary<GameTeam, int> points = new Dictionary<GameTeam, int>();
            Dictionary<GameTeam, int> wins = new Dictionary<GameTeam, int>();
            Dictionary<GameTeam, int> losses = new Dictionary<GameTeam, int>();
            Dictionary<GameTeam, int> draws = new Dictionary<GameTeam, int>();
            Dictionary<GameTeam, int> goalsFor = new Dictionary<GameTeam, int>();
            Dictionary<GameTeam, int> goalsAgainst = new Dictionary<GameTeam, int>();
            Dictionary<GameTeam, int> versesPoints = new Dictionary<GameTeam, int>();
            Dictionary<GameTeam, int> versesGoalDifference = new Dictionary<GameTeam, int>();

            foreach (Game game in games)
            {
                if (game.Result != GameResult.None)
                {
                    GameTeam team1 = GameTeam.AddOrGetGameTeam(played, game.Pool, game.Team1);
                    GameTeam team2 = GameTeam.AddOrGetGameTeam(played, game.Pool, game.Team2);
                    GameTeam versesTeam1 = GameTeam.AddOrGetGameTeam(played, game.Pool, VersesTeamName(game.Team1, game.Team2));
                    GameTeam versesTeam2 = GameTeam.AddOrGetGameTeam(played, game.Pool, VersesTeamName(game.Team2, game.Team1));

                    GameTeam.AddPoints(played, team1, 1);
                    GameTeam.AddPoints(played, team2, 1);

                    GameTeam.AddPoints(goalsFor, team1, game.Team1Score);
                    GameTeam.AddPoints(goalsAgainst, team1, game.Team2Score);
                    GameTeam.AddPoints(versesGoalDifference, versesTeam1, game.Team1Score - game.Team2Score);

                    GameTeam.AddPoints(goalsFor, team2, game.Team2Score);
                    GameTeam.AddPoints(goalsAgainst, team2, game.Team1Score);
                    GameTeam.AddPoints(versesGoalDifference, versesTeam2, game.Team2Score - game.Team1Score);

                    if (game.Result == GameResult.Team1)
                    {
                        GameTeam.AddPoints(points, team1, winPoints);
                        GameTeam.AddPoints(versesPoints, versesTeam1, winPoints);
                        GameTeam.AddPoints(wins, team1, 1);

                        GameTeam.AddPoints(points, team2, lossPoints);
                        GameTeam.AddPoints(versesPoints, versesTeam2, lossPoints);
                        GameTeam.AddPoints(losses, team2, 1);
                    }
                    else if (game.Result == GameResult.Team2)
                    {
                        GameTeam.AddPoints(points, team1, lossPoints);
                        GameTeam.AddPoints(versesPoints, versesTeam1, lossPoints);
                        GameTeam.AddPoints(losses, team1, 1);

                        GameTeam.AddPoints(points, team2, winPoints);
                        GameTeam.AddPoints(versesPoints, versesTeam2, winPoints);
                        GameTeam.AddPoints(wins, team2, 1);
                    }
                    else
                    {
                        GameTeam.AddPoints(points, team1, drawPoints);
                        GameTeam.AddPoints(versesPoints, versesTeam1, drawPoints);
                        GameTeam.AddPoints(draws, team1, 1);

                        GameTeam.AddPoints(points, team2, drawPoints);
                        GameTeam.AddPoints(versesPoints, versesTeam2, drawPoints);
                        GameTeam.AddPoints(draws, team2, 1);
                    }

                    GameTeam.AddPoints(wins, team1, 0);
                    GameTeam.AddPoints(losses, team1, 0);
                    GameTeam.AddPoints(draws, team1, 0);

                    GameTeam.AddPoints(wins, team2, 0);
                    GameTeam.AddPoints(losses, team2, 0);
                    GameTeam.AddPoints(draws, team2, 0);
                }
            }

            var sortedPoints = from teamPoints in points
                               orderby teamPoints.Key.Pool ascending
                                   , teamPoints.Value descending
                                   , goalsFor[teamPoints.Key] - goalsAgainst[teamPoints.Key] descending
                                   , goalsFor[teamPoints.Key] descending
                               select teamPoints;

            StringBuilder statistics = new StringBuilder();
            if (!sortedPoints.Any())
            {
                statistics.AppendLine("No games have completed.");
            }
            else
            {
                string pool = string.Empty;
                foreach (var teamPoints in sortedPoints)
                {
                    if (!String.Equals(teamPoints.Key.Pool, pool))
                    {
                        pool = teamPoints.Key.Pool;
                        if (statistics.Length > 0)
                        {
                            statistics.AppendLine("");
                        }
                        statistics.AppendLine("<b>Pool: " + pool);
                        statistics.AppendLine();
                        statistics.Append("<b>Team\tP\tGD\tGF\tPL");
                        foreach (var versesTeam in sortedPoints)
                        {
                            if (String.Equals(versesTeam.Key.Pool, pool))
                            {
                                statistics.Append("\t" + versesTeam.Key.Team);
                            }
                        }
                        statistics.AppendLine();
                    }

                    statistics.Append(teamPoints.Key.Team);
                    statistics.Append("\t" + teamPoints.Value);
                    statistics.Append("\t" + (goalsFor[teamPoints.Key] - goalsAgainst[teamPoints.Key]));
                    statistics.Append("\t" + goalsFor[teamPoints.Key]);
                    statistics.Append("\t" + played[teamPoints.Key]);

                    foreach (var versesTeam in sortedPoints)
                    {
                        if (String.Equals(versesTeam.Key.Pool, pool))
                        {
                            string versesTeamName = VersesTeamName(teamPoints.Key.Team, versesTeam.Key.Team);
                            int? versesPointsValue = GameTeam.FindPoints(versesPoints, pool, versesTeamName);
                            int? versesGoalDifferencValue = GameTeam.FindPoints(versesGoalDifference, pool, versesTeamName);

                            statistics.Append('\t');
                            if (versesPointsValue.HasValue)
                            {
                                statistics.Append(versesPointsValue.Value + " / " + versesGoalDifferencValue.Value);
                            }
                        }
                    }
                    statistics.AppendLine();
                }

                statistics.AppendLine();
                statistics.AppendLine("<b>Key");
                statistics.AppendLine("P: Competition Points");
                statistics.AppendLine("GD: Goal Difference");
                statistics.AppendLine("GF: Goals For");
                statistics.AppendLine("PL: Games Played");
                statistics.Append("Verses Team: Points / Goal Difference");
            }

            return statistics.ToString();
        }

        public static string ResultsText(IEnumerable<Game> games)
        {
            StringBuilder statistics = new StringBuilder();

            statistics.AppendLine("Time\tTeam 1\tScore\tTeam 2\tScore\tGroup");

            foreach (Game game in games)
            {
                statistics.Append(game.StartTime.HasValue ? game.StartTime.Value.ToString("HH:mm") : "--:--");
                statistics.Append('\t');
                statistics.Append(game.Team1);
                statistics.Append('\t');
                statistics.Append(game.Team1Score);
                statistics.Append('\t');
                statistics.Append(game.Team2);
                statistics.Append('\t');
                statistics.Append(game.Team2Score);
                statistics.Append('\t');
                statistics.Append(game.Pool);
                statistics.AppendLine();
            }

            return statistics.ToString();
        }

        public static string LogText(IEnumerable<Game> games)
        {
            StringBuilder statistics = new StringBuilder();

            statistics.AppendLine("Time\tEvent\tTeam\tPlayer\tNotes");
            foreach (Game game in games)
            {
                statistics.Append(game.StartTime.HasValue ? game.StartTime.Value.ToString("HH:mm") : "--:--");
                statistics.Append('\t');
                statistics.Append("Start Game");
                statistics.Append('\t');
                statistics.Append('\t');
                statistics.Append('\t');
                statistics.Append(game.Team1 + " vs " + game.Team2 + (!String.IsNullOrEmpty(game.Pool) ? " (" + game.Pool + ")" : String.Empty));
                statistics.AppendLine();
                foreach (GameEvent gameEvent in game.GameEvents)
                {
                    statistics.AppendLine(gameEvent.ToString());
                }
            }

            return statistics.ToString();
        }
    }
}
