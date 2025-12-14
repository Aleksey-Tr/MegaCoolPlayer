namespace Player
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        //protected override void Dispose(bool disposing)
        //{
        //    if (disposing && (components != null))
        //    {
        //        components.Dispose();
        //    }
        //    base.Dispose(disposing);
        //}

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            videoPlayer = new LibVLCSharp.WinForms.VideoView();
            controlsPanel = new Panel();
            seekBar = new TrackBar();
            timeLabel = new Label();
            controlsBottomPanel = new Panel();
            previousFileBtn = new Button();
            previousFrameBtn = new Button();
            seekBackwardBtn = new Button();
            pauseBtn = new Button();
            seekForwardBtn = new Button();
            nextFrameBtn = new Button();
            nextFileBtn = new Button();
            speedComboBox = new ComboBox();
            volumePanel = new Panel();
            muteBtn = new Button();
            volumeBar = new TrackBar();
            volumeLabel = new Label();
            menuStrip = new MenuStrip();
            openFileMenuItem = new ToolStripMenuItem();
            themeMenuItem = new ToolStripMenuItem();
            timeTimer = new System.Windows.Forms.Timer(components);
            uiTimer = new System.Windows.Forms.Timer(components);
            slideShowTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)videoPlayer).BeginInit();
            controlsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)seekBar).BeginInit();
            controlsBottomPanel.SuspendLayout();
            volumePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)volumeBar).BeginInit();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // videoPlayer
            // 
            videoPlayer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            videoPlayer.BackColor = Color.Black;
            videoPlayer.Location = new Point(0, 28);
            videoPlayer.MediaPlayer = null;
            videoPlayer.Name = "videoPlayer";
            videoPlayer.Size = new Size(1000, 562);
            videoPlayer.TabIndex = 0;
            videoPlayer.Text = "videoPlayer";
            // 
            // controlsPanel
            // 
            controlsPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            controlsPanel.Controls.Add(seekBar);
            controlsPanel.Controls.Add(timeLabel);
            controlsPanel.Location = new Point(0, 520);
            controlsPanel.Name = "controlsPanel";
            controlsPanel.Size = new Size(1000, 40);
            controlsPanel.TabIndex = 1;
            // 
            // seekBar
            // 
            seekBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            seekBar.Location = new Point(10, 8);
            seekBar.Maximum = 10000;
            seekBar.Name = "seekBar";
            seekBar.Size = new Size(850, 56);
            seekBar.TabIndex = 0;
            seekBar.TickStyle = TickStyle.None;
            seekBar.Scroll += SeekBar_Scroll;
            seekBar.MouseDown += SeekBar_MouseDown;
            seekBar.MouseUp += SeekBar_MouseUp;
            // 
            // timeLabel
            // 
            timeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            timeLabel.AutoSize = true;
            timeLabel.Font = new Font("Segoe UI", 10F);
            timeLabel.Location = new Point(870, 12);
            timeLabel.Name = "timeLabel";
            timeLabel.Size = new Size(79, 23);
            timeLabel.TabIndex = 1;
            timeLabel.Text = "00:00 / 00:00";
            // 
            // controlsBottomPanel
            // 
            controlsBottomPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            controlsBottomPanel.Controls.Add(previousFileBtn);
            controlsBottomPanel.Controls.Add(previousFrameBtn);
            controlsBottomPanel.Controls.Add(seekBackwardBtn);
            controlsBottomPanel.Controls.Add(pauseBtn);
            controlsBottomPanel.Controls.Add(seekForwardBtn);
            controlsBottomPanel.Controls.Add(nextFrameBtn);
            controlsBottomPanel.Controls.Add(nextFileBtn);
            controlsBottomPanel.Controls.Add(speedComboBox);
            controlsBottomPanel.Controls.Add(volumePanel);
            controlsBottomPanel.Location = new Point(0, 560);
            controlsBottomPanel.Name = "controlsBottomPanel";
            controlsBottomPanel.Size = new Size(1000, 60);
            controlsBottomPanel.TabIndex = 2;
            // 
            // previousFileBtn
            // 
            previousFileBtn.FlatAppearance.BorderSize = 0;
            previousFileBtn.FlatAppearance.MouseOverBackColor = Color.Empty;
            previousFileBtn.FlatStyle = FlatStyle.Flat;
            previousFileBtn.Font = new Font("Segoe UI", 12F);
            previousFileBtn.Location = new Point(10, 10);
            previousFileBtn.Name = "previousFileBtn";
            previousFileBtn.Size = new Size(50, 40);
            previousFileBtn.TabIndex = 0;
            previousFileBtn.Text = "⏮";
            previousFileBtn.UseVisualStyleBackColor = true;
            previousFileBtn.Click += PreviousFileBtn_Click;
            // 
            // previousFrameBtn
            // 
            previousFrameBtn.FlatAppearance.BorderSize = 0;
            previousFrameBtn.FlatAppearance.MouseOverBackColor = Color.Empty;
            previousFrameBtn.FlatStyle = FlatStyle.Flat;
            previousFrameBtn.Font = new Font("Segoe UI", 12F);
            previousFrameBtn.Location = new Point(70, 10);
            previousFrameBtn.Name = "previousFrameBtn";
            previousFrameBtn.Size = new Size(50, 40);
            previousFrameBtn.TabIndex = 1;
            previousFrameBtn.Text = "⏪";
            previousFrameBtn.UseVisualStyleBackColor = true;
            previousFrameBtn.Click += PreviousFrameBtn_Click;
            // 
            // seekBackwardBtn
            // 
            seekBackwardBtn.FlatAppearance.BorderSize = 0;
            seekBackwardBtn.FlatAppearance.MouseOverBackColor = Color.Empty;
            seekBackwardBtn.FlatStyle = FlatStyle.Flat;
            seekBackwardBtn.Font = new Font("Segoe UI", 10F);
            seekBackwardBtn.Location = new Point(130, 10);
            seekBackwardBtn.Name = "seekBackwardBtn";
            seekBackwardBtn.Size = new Size(60, 40);
            seekBackwardBtn.TabIndex = 2;
            seekBackwardBtn.Text = "⏪ 10s";
            seekBackwardBtn.UseVisualStyleBackColor = true;
            seekBackwardBtn.Click += SeekBackwardBtn_Click;
            // 
            // pauseBtn
            // 
            pauseBtn.FlatAppearance.BorderSize = 0;
            pauseBtn.FlatAppearance.MouseOverBackColor = Color.Empty;
            pauseBtn.FlatStyle = FlatStyle.Flat;
            pauseBtn.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            pauseBtn.Location = new Point(200, 10);
            pauseBtn.Name = "pauseBtn";
            pauseBtn.Size = new Size(60, 40);
            pauseBtn.TabIndex = 3;
            pauseBtn.Text = "⏸";
            pauseBtn.UseVisualStyleBackColor = true;
            pauseBtn.Click += PauseBtn_Click;
            // 
            // seekForwardBtn
            // 
            seekForwardBtn.FlatAppearance.BorderSize = 0;
            seekForwardBtn.FlatAppearance.MouseOverBackColor = Color.Empty;
            seekForwardBtn.FlatStyle = FlatStyle.Flat;
            seekForwardBtn.Font = new Font("Segoe UI", 10F);
            seekForwardBtn.Location = new Point(270, 10);
            seekForwardBtn.Name = "seekForwardBtn";
            seekForwardBtn.Size = new Size(60, 40);
            seekForwardBtn.TabIndex = 4;
            seekForwardBtn.Text = "10s ⏩";
            seekForwardBtn.UseVisualStyleBackColor = true;
            seekForwardBtn.Click += SeekForwardBtn_Click;
            // 
            // nextFrameBtn
            // 
            nextFrameBtn.FlatAppearance.BorderSize = 0;
            nextFrameBtn.FlatAppearance.MouseOverBackColor = Color.Empty;
            nextFrameBtn.FlatStyle = FlatStyle.Flat;
            nextFrameBtn.Font = new Font("Segoe UI", 12F);
            nextFrameBtn.Location = new Point(340, 10);
            nextFrameBtn.Name = "nextFrameBtn";
            nextFrameBtn.Size = new Size(50, 40);
            nextFrameBtn.TabIndex = 5;
            nextFrameBtn.Text = "⏩";
            nextFrameBtn.UseVisualStyleBackColor = true;
            nextFrameBtn.Click += NextFrameBtn_Click;
            // 
            // nextFileBtn
            // 
            nextFileBtn.FlatAppearance.BorderSize = 0;
            nextFileBtn.FlatAppearance.MouseOverBackColor = Color.Empty;
            nextFileBtn.FlatStyle = FlatStyle.Flat;
            nextFileBtn.Font = new Font("Segoe UI", 12F);
            nextFileBtn.Location = new Point(400, 10);
            nextFileBtn.Name = "nextFileBtn";
            nextFileBtn.Size = new Size(50, 40);
            nextFileBtn.TabIndex = 6;
            nextFileBtn.Text = "⏭";
            nextFileBtn.UseVisualStyleBackColor = true;
            nextFileBtn.Click += NextFileBtn_Click;
            // 
            // speedComboBox
            // 
            speedComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            speedComboBox.FormattingEnabled = true;
            speedComboBox.Items.AddRange(new object[] { "1x", "1.5x", "2x" });
            speedComboBox.Location = new Point(460, 18);
            speedComboBox.Name = "speedComboBox";
            speedComboBox.Size = new Size(70, 28);
            speedComboBox.TabIndex = 7;
            speedComboBox.SelectedIndex = 0;
            speedComboBox.SelectedIndexChanged += SpeedComboBox_SelectedIndexChanged;
            // 
            // volumePanel
            // 
            volumePanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            volumePanel.Controls.Add(muteBtn);
            volumePanel.Controls.Add(volumeBar);
            volumePanel.Controls.Add(volumeLabel);
            volumePanel.Location = new Point(820, 5);
            volumePanel.Name = "volumePanel";
            volumePanel.Size = new Size(170, 50);
            volumePanel.TabIndex = 8;
            // 
            // muteBtn
            // 
            muteBtn.FlatAppearance.BorderSize = 0;
            muteBtn.FlatAppearance.MouseOverBackColor = Color.Empty;
            muteBtn.FlatStyle = FlatStyle.Flat;
            muteBtn.Font = new Font("Segoe UI", 14F);
            muteBtn.Location = new Point(5, 8);
            muteBtn.Name = "muteBtn";
            muteBtn.Size = new Size(40, 40);
            muteBtn.TabIndex = 0;
            muteBtn.Text = "🔊";
            muteBtn.UseVisualStyleBackColor = true;
            muteBtn.Click += MuteBtn_Click;
            // 
            // volumeBar
            // 
            volumeBar.Location = new Point(50, 15);
            volumeBar.Maximum = 100;
            volumeBar.Name = "volumeBar";
            volumeBar.Size = new Size(100, 56);
            volumeBar.TabIndex = 1;
            volumeBar.TickStyle = TickStyle.None;
            volumeBar.Value = 50;
            volumeBar.Scroll += VolumeBar_Scroll;
            // 
            // volumeLabel
            // 
            volumeLabel.AutoSize = true;
            volumeLabel.Font = new Font("Segoe UI", 9F);
            volumeLabel.Location = new Point(155, 22);
            volumeLabel.Name = "volumeLabel";
            volumeLabel.Size = new Size(33, 20);
            volumeLabel.TabIndex = 2;
            volumeLabel.Text = "50%";
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { openFileMenuItem, themeMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1000, 28);
            menuStrip.TabIndex = 3;
            menuStrip.Text = "menuStrip";
            // 
            // openFileMenuItem
            // 
            openFileMenuItem.Name = "openFileMenuItem";
            openFileMenuItem.Size = new Size(81, 24);
            openFileMenuItem.Text = "Открыть";
            openFileMenuItem.Click += OpenFileMenuItem_Click;
            // 
            // themeMenuItem
            // 
            themeMenuItem.Name = "themeMenuItem";
            themeMenuItem.Size = new Size(60, 24);
            themeMenuItem.Text = "Тема";
            themeMenuItem.Click += ThemeMenuItem_Click;
            // 
            // timeTimer
            // 
            timeTimer.Interval = 100;
            timeTimer.Tick += TimeTimer_Tick;
            // 
            // uiTimer
            // 
            uiTimer.Interval = 3000;
            uiTimer.Tick += UiTimer_Tick;
            // 
            // slideShowTimer
            // 
            slideShowTimer.Interval = 3000;
            slideShowTimer.Tick += SlideShowTimer_Tick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 620);
            Controls.Add(controlsBottomPanel);
            Controls.Add(controlsPanel);
            Controls.Add(videoPlayer);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "MainForm";
            Text = "Медиаплеер";
            MouseMove += MainForm_MouseMove;
            ((System.ComponentModel.ISupportInitialize)videoPlayer).EndInit();
            controlsPanel.ResumeLayout(false);
            controlsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)seekBar).EndInit();
            controlsBottomPanel.ResumeLayout(false);
            volumePanel.ResumeLayout(false);
            volumePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)volumeBar).EndInit();
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LibVLCSharp.WinForms.VideoView videoPlayer;
        private Panel controlsPanel;
        private Panel controlsBottomPanel;
        private TrackBar seekBar;
        private Label timeLabel;
        private Button previousFileBtn;
        private Button previousFrameBtn;
        private Button seekBackwardBtn;
        private Button pauseBtn;
        private Button seekForwardBtn;
        private Button nextFrameBtn;
        private Button nextFileBtn;
        private ComboBox speedComboBox;
        private Panel volumePanel;
        private Button muteBtn;
        private TrackBar volumeBar;
        private Label volumeLabel;
        private MenuStrip menuStrip;
        private ToolStripMenuItem openFileMenuItem;
        private ToolStripMenuItem themeMenuItem;
        private System.Windows.Forms.Timer timeTimer;
        private System.Windows.Forms.Timer uiTimer;
        private System.Windows.Forms.Timer slideShowTimer;
    }
}
