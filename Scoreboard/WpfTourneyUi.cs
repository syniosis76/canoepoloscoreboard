using System.Collections.Generic;
using System.Windows;
using Scoreboard.Tourney;

namespace Scoreboard
{
    public class WpfTourneyUi : ITourneyUi
    {
        private readonly Score _score;

        public WpfTourneyUi(Score score)
        {
            _score = score;
        }

        private static Window Owner => Application.Current?.MainWindow;

        public void ShowProcessing(string message)
        {
            ProcessingWindow.ShowProcessing(Owner, message);
        }

        public void HideProcessing()
        {
            ProcessingWindow.HideProcessing();
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }

        public string Select(string title, IReadOnlyList<TourneySelectItem> items, bool showGameDefaults)
        {
            SelectListWindow window = new SelectListWindow
            {
                Owner = Owner,
                Title = title,
                Score = showGameDefaults ? _score : null,
                ShowGameDefaults = showGameDefaults
            };

            foreach (TourneySelectItem item in items)
            {
                window.Items.Add(new SelectItem(item.Id, item.Name));
            }

            return window.ShowDialog() == true ? window.SelectedId : null;
        }
    }
}
