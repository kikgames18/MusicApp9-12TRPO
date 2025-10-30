using NAudio.Wave;
using System;

namespace MusicApp.Services
{
    public class AudioPlayerService : IDisposable
    {
        private IWavePlayer? _wavePlayer;
        private AudioFileReader? _audioFileReader;
        private string _currentFilePath = string.Empty;

        public event EventHandler? PlaybackStopped;
        public event EventHandler<TimeSpan>? PositionChanged;

        public bool IsPlaying => _wavePlayer?.PlaybackState == PlaybackState.Playing;
        public bool IsPaused => _wavePlayer?.PlaybackState == PlaybackState.Paused;

        public TimeSpan CurrentTime
        {
            get => _audioFileReader?.CurrentTime ?? TimeSpan.Zero;
            set
            {
                if (_audioFileReader != null)
                    _audioFileReader.CurrentTime = value;
            }
        }

        public TimeSpan TotalTime => _audioFileReader?.TotalTime ?? TimeSpan.Zero;

        public float Volume
        {
            get => _audioFileReader?.Volume ?? 0.5f;
            set
            {
                if (_audioFileReader != null)
                    _audioFileReader.Volume = Math.Clamp(value, 0f, 1f);
            }
        }

        public void Load(string filePath)
        {
            Stop();

            try
            {
                _currentFilePath = filePath;
                _audioFileReader = new AudioFileReader(filePath);
                _wavePlayer = new WaveOutEvent();
                _wavePlayer.Init(_audioFileReader);
                _wavePlayer.PlaybackStopped += OnPlaybackStopped;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки аудио файла: {ex.Message}");
            }
        }

        public void Play()
        {
            _wavePlayer?.Play();
        }

        public void Pause()
        {
            _wavePlayer?.Pause();
        }

        public void Stop()
        {
            _wavePlayer?.Stop();
            _audioFileReader?.Dispose();
            _wavePlayer?.Dispose();
            _audioFileReader = null;
            _wavePlayer = null;
        }

        private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
        {
            PlaybackStopped?.Invoke(this, EventArgs.Empty);
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
