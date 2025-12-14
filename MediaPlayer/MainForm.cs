using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using LibVLCSharp.Shared;
using Player.Services;

namespace Player
{
    public partial class MainForm : Form
    {
        private readonly LibVLC _libVlc;
        private readonly MediaPlayerService _mediaPlayerService;
        private readonly MediaPlaylistManager _playlistManager;
        private readonly ThemeManager _themeManager;

        private bool _isSeeking = false;
        private bool _isSlideShowActive = false;

        public MainForm()
        {
            InitializeComponent();
            Core.Initialize();

            _libVlc = new LibVLC();
            _mediaPlayerService = new MediaPlayerService(_libVlc);
            _playlistManager = new MediaPlaylistManager();
            _themeManager = new ThemeManager();

            videoPlayer.MediaPlayer = _mediaPlayerService.MediaPlayer;

            InitializeEvents();
            InitializeTimers();
            InitializeUI();
            // Применяем тему напрямую в конструкторе, так как форма еще не показана
            var colors = _themeManager.GetCurrentThemeColors();
            ApplyThemeColors(colors);
        }

        private void InitializeEvents()
        {
            _mediaPlayerService.MediaEnded += OnMediaEnded;
            _mediaPlayerService.MediaTypeChanged += OnMediaTypeChanged;
            _themeManager.ThemeChanged += ApplyTheme;
        }

        private void InitializeTimers()
        {
            timeTimer.Interval = 100;
            uiTimer.Interval = 3000;
            slideShowTimer.Interval = 3000;
            speedComboBox.SelectedIndex = 0;
        }

        private void InitializeUI()
        {
            volumeLabel.Text = $"{volumeBar.Value}%";
            UpdateMuteButton();
            pauseBtn.Text = "▶";
            seekBar.Enabled = false;
        }

        private void OpenFileMenuItem_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Все поддерживаемые|*.mp4;*.avi;*.mkv;*.mov;*.wmv;*.flv;*.webm;*.m4v;*.mp3;*.wav;*.ogg;*.flac;*.aac;*.wma;*.m4a;*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp;*.tiff|Видео|*.mp4;*.avi;*.mkv;*.mov;*.wmv;*.flv;*.webm;*.m4v|Аудио|*.mp3;*.wav;*.ogg;*.flac;*.aac;*.wma;*.m4a|Фото|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp;*.tiff|Все файлы|*.*";
                dialog.Multiselect = true;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    LoadFiles(dialog.FileNames);
                }
            }
        }

        private void LoadFiles(string[] filePaths)
        {
            _playlistManager.SetFiles(filePaths);
            
            if (_playlistManager.Count > 0)
            {
                LoadCurrentFile();
            }
        }

        private void LoadCurrentFile()
        {
            try
            {
                var file = _playlistManager.GetCurrent();
                if (file != null && File.Exists(file))
                {
                    _mediaPlayerService.LoadMedia(file);
                    
                    UpdateControlsForMediaType();
                    ShowControls();
                    
                    if (_mediaPlayerService.CurrentMediaType == Player.Services.MediaType.Image)
                    {
                        _isSlideShowActive = false;
                        slideShowTimer.Stop();
                        pauseBtn.Text = "▶";
                        _mediaPlayerService.Play();
                    }
                    else
                    {
                        _isSlideShowActive = false;
                        slideShowTimer.Stop();
                        _mediaPlayerService.Play();
                        timeTimer.Start();
                        UpdatePauseButton();
                    }
                }
            }
            catch (Exception ex)
            {
                // Логируем ошибку или показываем сообщение пользователю
                MessageBox.Show($"Ошибка загрузки файла: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateControlsForMediaType()
        {
            bool isImage = _mediaPlayerService.CurrentMediaType == Player.Services.MediaType.Image;
            seekBar.Enabled = !isImage;
            seekForwardBtn.Enabled = !isImage;
            seekBackwardBtn.Enabled = !isImage;
            speedComboBox.Enabled = !isImage;
        }

        private void PauseBtn_Click(object sender, EventArgs e)
        {
            if (_mediaPlayerService.CurrentMediaType == Player.Services.MediaType.Image)
            {
                // Для изображений - запуск/пауза слайдшоу
                if (_isSlideShowActive)
                {
                    slideShowTimer.Stop();
                    _isSlideShowActive = false;
                    pauseBtn.Text = "▶";
                }
                else
                {
                    slideShowTimer.Start();
                    _isSlideShowActive = true;
                    pauseBtn.Text = "⏸";
                }
            }
            else
            {
                // Для видео/аудио - проверяем, закончилось ли
                if (_mediaPlayerService.MediaPlayer.Position >= 1.0f)
                {
                    _mediaPlayerService.Restart();
                    pauseBtn.Text = "⏸";
                    timeTimer.Start();
                }
                else
                {
                    _mediaPlayerService.Pause();
                    UpdatePauseButton();
                    if (_mediaPlayerService.MediaPlayer.IsPlaying)
                    {
                        timeTimer.Start();
                    }
                    else
                    {
                        timeTimer.Stop();
                    }
                }
            }
            ShowControls();
        }

        private void UpdatePauseButton()
        {
            pauseBtn.Text = _mediaPlayerService.MediaPlayer.IsPlaying ? "⏸" : "▶";
        }

        private void SeekForwardBtn_Click(object sender, EventArgs e)
        {
            _mediaPlayerService.SeekForward(10);
            ShowControls();
        }

        private void SeekBackwardBtn_Click(object sender, EventArgs e)
        {
            _mediaPlayerService.SeekBackward(10);
            ShowControls();
        }

        private void NextFileBtn_Click(object sender, EventArgs e)
        {
            var nextFile = _playlistManager.GetNext();
            if (nextFile != null)
            {
                LoadCurrentFile();
            }
            ShowControls();
        }

        private void PreviousFileBtn_Click(object sender, EventArgs e)
        {
            // Если есть предыдущий файл - перейти к нему, иначе - перезапустить текущий
            if (_playlistManager.HasPrevious)
            {
                var previousFile = _playlistManager.GetPrevious();
                if (previousFile != null)
                {
                    LoadCurrentFile();
                }
            }
            else
            {
                // Перезапустить текущий файл
                _mediaPlayerService.Restart();
                if (_mediaPlayerService.CurrentMediaType != Player.Services.MediaType.Image)
                {
                    timeTimer.Start();
                }
                UpdatePauseButton();
            }
            ShowControls();
        }

        private void NextFrameBtn_Click(object sender, EventArgs e)
        {
            // Для фото - следующее, для видео - не реализовано
            if (_mediaPlayerService.CurrentMediaType == Player.Services.MediaType.Image)
            {
                NextFileBtn_Click(sender, e);
            }
        }

        private void PreviousFrameBtn_Click(object sender, EventArgs e)
        {
            // Для фото - предыдущее, для видео - не реализовано
            if (_mediaPlayerService.CurrentMediaType == Player.Services.MediaType.Image)
            {
                PreviousFileBtn_Click(sender, e);
            }
        }

        private void SpeedComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            float[] rates = { 1.0f, 1.5f, 2.0f };
            if (speedComboBox.SelectedIndex >= 0 && speedComboBox.SelectedIndex < rates.Length)
            {
                _mediaPlayerService.SetPlaybackRate(rates[speedComboBox.SelectedIndex]);
            }
        }

        private void VolumeBar_Scroll(object sender, EventArgs e)
        {
            _mediaPlayerService.SetVolume(volumeBar.Value);
            volumeLabel.Text = $"{volumeBar.Value}%";
            UpdateMuteButton();
        }

        private void MuteBtn_Click(object sender, EventArgs e)
        {
            _mediaPlayerService.ToggleMute();
            UpdateMuteButton();
        }

        private void UpdateMuteButton()
        {
            muteBtn.Text = _mediaPlayerService.IsMuted ? "🔇" : "🔊";
        }

        private void SeekBar_Scroll(object sender, EventArgs e)
        {
            if (seekBar.Enabled && !_isSeeking)
            {
                // Обновляем позицию во время прокрутки, даже если не зажата кнопка мыши
                float position = (float)seekBar.Value / seekBar.Maximum;
                position = Math.Max(0f, Math.Min(1f, position));
                _mediaPlayerService.SetPosition(position);
            }
        }

        private void SeekBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (seekBar.Enabled)
            {
                _isSeeking = true;
                timeTimer.Stop();
            }
        }

        private void SeekBar_MouseUp(object sender, MouseEventArgs e)
        {
            if (_isSeeking && seekBar.Enabled)
            {
                _isSeeking = false;
                // Устанавливаем позицию при отпускании
                float position = (float)seekBar.Value / seekBar.Maximum;
                position = Math.Max(0f, Math.Min(1f, position));
                _mediaPlayerService.SetPosition(position);
                
                if (_mediaPlayerService.MediaPlayer.IsPlaying)
                {
                    timeTimer.Start();
                }
            }
        }

        private void TimeTimer_Tick(object sender, EventArgs e)
        {
            if (!_isSeeking && _mediaPlayerService.MediaPlayer.Length > 0 && seekBar.Enabled)
            {
                try
                {
                    long currentTime = _mediaPlayerService.MediaPlayer.Time;
                    long totalTime = _mediaPlayerService.MediaPlayer.Length;
                    float position = _mediaPlayerService.MediaPlayer.Position;

                    if (position >= 0 && position <= 1.0f)
                    {
                        int newValue = (int)(seekBar.Maximum * position);
                        newValue = Math.Max(0, Math.Min(seekBar.Maximum, newValue));
                        seekBar.Value = newValue;
                    }

                    timeLabel.Text = $"{FormatTime(currentTime)} / {FormatTime(totalTime)}";
                    UpdatePauseButton();
                }
                catch
                {
                    // Игнорируем ошибки при обновлении UI, если медиа не готово
                }
            }
        }

        private void SlideShowTimer_Tick(object sender, EventArgs e)
        {
            if (_isSlideShowActive && _playlistManager.Count > 0)
            {
                var nextFile = _playlistManager.GetNext();
                if (nextFile != null)
                {
                    LoadCurrentFile();
                }
                else if (_playlistManager.Count > 0)
                {
                    // Если дошли до конца, начинаем сначала
                    _playlistManager.SetCurrentFile(_playlistManager.Files[0]);
                    LoadCurrentFile();
                }
            }
        }

        private void UiTimer_Tick(object sender, EventArgs e)
        {
            HideControls();
        }

        private void MainForm_MouseMove(object sender, MouseEventArgs e)
        {
            ShowControls();
        }

        private void ShowControls()
        {
            controlsPanel.Visible = true;
            controlsBottomPanel.Visible = true;
            uiTimer.Stop();
            uiTimer.Start();
        }

        private void HideControls()
        {
            if (_mediaPlayerService.MediaPlayer.IsPlaying || _isSlideShowActive)
            {
                controlsPanel.Visible = false;
                controlsBottomPanel.Visible = false;
            }
        }

        private void ThemeMenuItem_Click(object sender, EventArgs e)
        {
            _themeManager.ToggleTheme();
        }

        private void ApplyTheme()
        {
            InvokeSafe(() =>
            {
                var colors = _themeManager.GetCurrentThemeColors();
                ApplyThemeColors(colors);
            });
        }

        private void ApplyThemeColors(ThemeColors colors)
        {
            BackColor = colors.Background;
            controlsPanel.BackColor = colors.PanelBackground;
            controlsBottomPanel.BackColor = colors.PanelBackground;
            
            ApplyButtonTheme(pauseBtn, colors);
            ApplyButtonTheme(seekForwardBtn, colors);
            ApplyButtonTheme(seekBackwardBtn, colors);
            ApplyButtonTheme(nextFileBtn, colors);
            ApplyButtonTheme(previousFileBtn, colors);
            ApplyButtonTheme(nextFrameBtn, colors);
            ApplyButtonTheme(previousFrameBtn, colors);
            ApplyButtonTheme(muteBtn, colors);
            
            timeLabel.ForeColor = colors.TextPrimary;
            volumeLabel.ForeColor = colors.TextSecondary;
            
            seekBar.BackColor = colors.TrackBarBackground;
            volumeBar.BackColor = colors.TrackBarBackground;
            
            menuStrip.BackColor = colors.PanelBackground;
            menuStrip.ForeColor = colors.TextPrimary;
            openFileMenuItem.ForeColor = colors.TextPrimary;
            themeMenuItem.ForeColor = colors.TextPrimary;
        }

        private void ApplyButtonTheme(Button button, ThemeColors colors)
        {
            button.BackColor = colors.ButtonBackground;
            button.ForeColor = colors.TextPrimary;
            button.FlatAppearance.MouseOverBackColor = colors.ButtonHoverBackground;
        }

        private void OnMediaEnded(object? sender, EventArgs e)
        {
            InvokeSafe(() =>
            {
                timeTimer.Stop();
                pauseBtn.Text = "▶";
                if (_mediaPlayerService.CurrentMediaType != Player.Services.MediaType.Image)
                {
                    // Автоматически не перезапускаем, ждем нажатия кнопки
                }
            });
        }

        private void OnMediaTypeChanged(object? sender, Player.Services.MediaType mediaType)
        {
            InvokeSafe(() =>
            {
                UpdateControlsForMediaType();
            });
        }

        private string FormatTime(long milliseconds)
        {
            if (milliseconds < 0) return "00:00";

            var totalSeconds = milliseconds / 1000;
            var hours = totalSeconds / 3600;
            var minutes = (totalSeconds % 3600) / 60;
            var seconds = totalSeconds % 60;

            if (hours > 0)
            {
                return $"{hours:D2}:{minutes:D2}:{seconds:D2}";
            }
            else
            {
                return $"{minutes:D2}:{seconds:D2}";
            }
        }

        private void InvokeSafe(Action action)
        {
            if (InvokeRequired)
            {
                Invoke(action);
            }
            else
            {
                action();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _mediaPlayerService?.Dispose();
                _libVlc?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
