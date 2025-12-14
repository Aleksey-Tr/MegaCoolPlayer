using System;
using System.IO;
using System.Linq;
using LibVLCSharp.Shared;

namespace Player.Services
{
    public enum MediaType
    {
        Video,
        Audio,
        Image
    }

    public class MediaPlayerService
    {
        private readonly LibVLC _libVlc;
        private readonly MediaPlayer _mediaPlayer;
        private Media? _currentMedia;
        private MediaType _currentMediaType;
        private bool _isMuted = false;
        private int _savedVolume = 50;

        public MediaPlayer MediaPlayer => _mediaPlayer;
        public MediaType CurrentMediaType => _currentMediaType;
        public bool IsMuted => _isMuted;

        public event EventHandler? MediaEnded;
        public event EventHandler<MediaType>? MediaTypeChanged;

        public MediaPlayerService(LibVLC libVlc)
        {
            _libVlc = libVlc;
            _mediaPlayer = new MediaPlayer(libVlc);
            _mediaPlayer.Volume = _savedVolume;
            _mediaPlayer.EndReached += OnMediaEnded;
        }

        public void LoadMedia(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым", nameof(filePath));

            _currentMedia?.Dispose();
            _currentMedia = new Media(_libVlc, filePath, FromType.FromPath);

            var extension = Path.GetExtension(filePath).ToLower();
            _currentMediaType = DetermineMediaType(extension);
            
            MediaTypeChanged?.Invoke(this, _currentMediaType);
        }

        public void Play()
        {
            if (_currentMedia != null)
            {
                _mediaPlayer.Play(_currentMedia);
            }
        }

        public void Pause()
        {
            if (_mediaPlayer.IsPlaying)
            {
                _mediaPlayer.Pause();
            }
            else
            {
                _mediaPlayer.Play();
            }
        }

        public void Stop()
        {
            _mediaPlayer.Stop();
        }

        public void SeekForward(int seconds)
        {
            if (_mediaPlayer.IsSeekable && _mediaPlayer.Length > 0)
            {
                var currentPosition = _mediaPlayer.Time;
                var newTime = currentPosition + (seconds * 1000);
                var maxTime = _mediaPlayer.Length;
                _mediaPlayer.Time = Math.Min(newTime, maxTime);
            }
        }

        public void SeekBackward(int seconds)
        {
            if (_mediaPlayer.IsSeekable && _mediaPlayer.Length > 0)
            {
                var currentPosition = _mediaPlayer.Time;
                var newTime = Math.Max(0, currentPosition - (seconds * 1000));
                _mediaPlayer.Time = newTime;
            }
        }

        public void SetVolume(int volume)
        {
            _savedVolume = Math.Max(0, Math.Min(100, volume));
            if (!_isMuted)
            {
                _mediaPlayer.Volume = _savedVolume;
            }
        }

        public void ToggleMute()
        {
            _isMuted = !_isMuted;
            _mediaPlayer.Volume = _isMuted ? 0 : _savedVolume;
        }

        public void SetPlaybackRate(float rate)
        {
            _mediaPlayer.SetRate(rate);
        }

        public void SetPosition(float position)
        {
            if (_mediaPlayer.IsSeekable)
            {
                _mediaPlayer.Position = position;
            }
        }

        public void Restart()
        {
            if (_currentMedia != null)
            {
                Stop();
                Play();
            }
        }

        private MediaType DetermineMediaType(string extension)
        {
            var videoExtensions = new[] { ".mp4", ".avi", ".mkv", ".mov", ".wmv", ".flv", ".webm", ".m4v" };
            var audioExtensions = new[] { ".mp3", ".wav", ".ogg", ".flac", ".aac", ".wma", ".m4a" };
            var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp", ".tiff" };

            if (videoExtensions.Contains(extension))
                return MediaType.Video;
            if (audioExtensions.Contains(extension))
                return MediaType.Audio;
            if (imageExtensions.Contains(extension))
                return MediaType.Image;

            return MediaType.Video; // По умолчанию
        }

        private void OnMediaEnded(object? sender, EventArgs e)
        {
            MediaEnded?.Invoke(this, EventArgs.Empty);
        }

        public void Dispose()
        {
            _currentMedia?.Dispose();
            _mediaPlayer.Dispose();
        }
    }
}

