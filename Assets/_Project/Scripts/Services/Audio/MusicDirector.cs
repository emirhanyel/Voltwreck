using Game.Core.Events;

namespace Game.Services.Audio
{
    /// <summary>Decides which track fits the state of the game, and when it should be quieter. Pure logic.</summary>
    public sealed class MusicDirector
    {
        private bool _isBossWave;

        /// <summary>The track to play now.</summary>
        public MusicTrack Track { get; private set; }

        /// <summary>Whether the music should be quieter: paused or picking an upgrade.</summary>
        public bool IsDucked { get; private set; }

        /// <summary>Reacts to a new game phase.</summary>
        public void SetPhase(GamePhase phase)
        {
            switch (phase)
            {
                case GamePhase.None: // the scene reloads: keep playing, but the next run starts at wave 1
                    _isBossWave = false;
                    return;

                case GamePhase.Menu:
                    _isBossWave = false;
                    Track = MusicTrack.Menu;
                    break;

                case GamePhase.Playing:
                    Track = RunTrack();
                    break;

                case GamePhase.GameOver: // silence, so the jingle is heard
                    Track = MusicTrack.None;
                    break;
            }

            IsDucked = phase == GamePhase.Paused || phase == GamePhase.UpgradeSelect;
        }

        /// <summary>
        /// Reacts to a new wave. Wave 1 can be reported just before the Playing phase, so outside a run it is
        /// only remembered.
        /// </summary>
        public void SetWave(WaveInfo wave)
        {
            _isBossWave = wave.IsBoss;
            if (Track == MusicTrack.Battle || Track == MusicTrack.Boss)
            {
                Track = RunTrack();
            }
        }

        private MusicTrack RunTrack()
        {
            return _isBossWave ? MusicTrack.Boss : MusicTrack.Battle;
        }
    }
}
