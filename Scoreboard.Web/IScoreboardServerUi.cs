using System;

namespace Scoreboard.Web
{
    public interface IScoreboardServerUi
    {
        void Invoke(Action action);

        bool ConfirmGrantPermission();

        void ShowError(string message);
    }
}
