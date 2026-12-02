using System;
using System.Windows;
using Scoreboard.Web;

namespace Scoreboard
{
    public class WpfScoreboardServerUi : IScoreboardServerUi
    {
        public void Invoke(Action action)
        {
            Application.Current.Dispatcher.Invoke(action);
        }

        public bool ConfirmGrantPermission()
        {
            return MessageBox.Show("The Scoreboard Server needs permisson to run. Please enter your administrator password to grant permission.", "Scoreboard Server", MessageBoxButton.OKCancel) == MessageBoxResult.OK;
        }

        public void ShowError(string message)
        {
            MessageBox.Show(message);
        }
    }
}
