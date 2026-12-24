namespace TheInvisibleIntruder.Core
{
    /// <summary>
    /// Audio boundary for the whole game. The vertical slice currently uses a silent implementation;
    /// original score cues and ambience can be routed through this interface without touching screen code.
    /// </summary>
    public interface IAudioService
    {
        void PlayMusic(string cue);
        void PlaySfx(string cue);
        void StopMusic();
    }

    public sealed class SilentAudioService : IAudioService
    {
        public string LastMusicCue { get; private set; }

        public void PlayMusic(string cue)
        {
            LastMusicCue = cue;
        }

        public void PlaySfx(string cue)
        {
        }

        public void StopMusic()
        {
            LastMusicCue = "";
        }
    }
}
