using System.Collections.Generic;

namespace Scoreboard.Tourney
{
    public sealed class TourneySelectItem
    {
        public TourneySelectItem(string id, string name)
        {
            Id = id;
            Name = name;
        }

        public string Id { get; }

        public string Name { get; }
    }

    public interface ITourneyUi
    {
        void ShowProcessing(string message);

        void HideProcessing();

        void ShowMessage(string message);

        string Select(string title, IReadOnlyList<TourneySelectItem> items, bool showGameDefaults);
    }
}
