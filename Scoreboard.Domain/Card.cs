using System.ComponentModel;

namespace Scoreboard
{
    public class Card : INotifyPropertyChanged
    {
        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChanged?.Invoke(this, e);
        }

        public void NotifyPropertyChanged(string name)
        {
            OnPropertyChanged(new PropertyChangedEventArgs(name));
        }

        #endregion

        private int _time;
        public int Time
        {
            get
            {
                return _time;
            }
            set
            {
                if (_time != value)
                {
                    _time = value;
                    NotifyPropertyChanged("Time");
                }
            }
        }

        public CardColor DisplayColor
        {
            get
            {
                if (GameEvent.EventType == "Green Card")
                {
                    return CardColor.Green;
                }
                else if (GameEvent.EventType == "Yellow Card")
                {
                    return CardColor.Yellow;
                }
                else if (GameEvent.EventType == "Red Card")
                {
                    return CardColor.Red;
                }
                else if (GameEvent.EventType == "Black Card")
                {
                    return CardColor.Black;
                }
                else
                {
                    return CardColor.None;
                }
            }
        }

        private GameEvent _gameEvent;
        public GameEvent GameEvent
        {
            get
            {
                return _gameEvent;
            }
        }

        public Card(int time, GameEvent gameEvent)
        {
            _time = time;
            _gameEvent = gameEvent;
        }
    }
}
