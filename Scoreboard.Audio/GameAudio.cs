using System;
using System.IO;
using System.Media;

namespace Scoreboard.Audio
{
    public class GameAudio : IAudio
    {
        private readonly SoundPlayer _beep;
        private readonly SoundPlayer _beepEnd;
        private readonly SoundPlayer _shotClockEnd;

        public GameAudio()
        {
            string soundDirectory = Path.Combine(AppContext.BaseDirectory, "sounds");
            _beep = new SoundPlayer(Path.Combine(soundDirectory, "beep.wav"));
            _beep.LoadAsync();
            _beepEnd = new SoundPlayer(Path.Combine(soundDirectory, "beep_end.wav"));
            _beepEnd.LoadAsync();
            _shotClockEnd = new SoundPlayer(Path.Combine(soundDirectory, "shot_clock_end.wav"));
            _shotClockEnd.LoadAsync();
        }

        public void Beep(bool longBeep)
        {
            if (longBeep)
            {
                _beepEnd.Play();
            }
            else
            {
                _beep.Play();
            }
        }

        public void PlayShotClockEnd()
        {
            _shotClockEnd.Play();
        }
    }
}
