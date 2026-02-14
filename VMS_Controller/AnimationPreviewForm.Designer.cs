namespace VMS_Controller
{
    partial class AnimationPreviewForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            
            // Form
            this.Text = "Animasyon Önizleme";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Picture Box for display
            this.picDisplay = new PictureBox();
            this.picDisplay.Location = new System.Drawing.Point(10, 10);
            this.picDisplay.Size = new System.Drawing.Size(760, 400);
            this.picDisplay.BorderStyle = BorderStyle.FixedSingle;
            this.picDisplay.SizeMode = PictureBoxSizeMode.Zoom;
            this.picDisplay.BackColor = System.Drawing.Color.Black;

            // Control panel
            var pnlControls = new Panel();
            pnlControls.Location = new System.Drawing.Point(10, 420);
            pnlControls.Size = new System.Drawing.Size(760, 120);
            pnlControls.BorderStyle = BorderStyle.FixedSingle;

            // Status label
            this.lblStatus = new Label();
            this.lblStatus.Text = "Hazır";
            this.lblStatus.Location = new System.Drawing.Point(10, 10);
            this.lblStatus.Size = new System.Drawing.Size(740, 20);
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10, System.Drawing.FontStyle.Bold);

            // Step info
            this.lblStepInfo = new Label();
            this.lblStepInfo.Text = "Adım: 0 / 0";
            this.lblStepInfo.Location = new System.Drawing.Point(10, 35);
            this.lblStepInfo.Size = new System.Drawing.Size(740, 20);
            this.lblStepInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Play button
            this.btnPlay = new Button();
            this.btnPlay.Text = "▶ Oynat";
            this.btnPlay.Location = new System.Drawing.Point(250, 65);
            this.btnPlay.Size = new System.Drawing.Size(80, 35);
            this.btnPlay.Click += BtnPlay_Click;

            // Pause button
            this.btnPause = new Button();
            this.btnPause.Text = "⏸ Duraklat";
            this.btnPause.Location = new System.Drawing.Point(340, 65);
            this.btnPause.Size = new System.Drawing.Size(90, 35);
            this.btnPause.Enabled = false;
            this.btnPause.Click += BtnPause_Click;

            // Stop button
            this.btnStop = new Button();
            this.btnStop.Text = "⏹ Durdur";
            this.btnStop.Location = new System.Drawing.Point(440, 65);
            this.btnStop.Size = new System.Drawing.Size(80, 35);
            this.btnStop.Enabled = false;
            this.btnStop.Click += BtnStop_Click;

            // Timer for animation
            this.animationTimer = new System.Windows.Forms.Timer(this.components);
            this.animationTimer.Tick += AnimationTimer_Tick;

            pnlControls.Controls.AddRange(new Control[] {
                this.lblStatus, this.lblStepInfo, this.btnPlay, this.btnPause, this.btnStop
            });

            this.Controls.AddRange(new Control[] {
                this.picDisplay, pnlControls
            });
        }

        #endregion

        private PictureBox picDisplay;
        private Label lblStatus;
        private Label lblStepInfo;
        private Button btnPlay;
        private Button btnPause;
        private Button btnStop;
        private System.Windows.Forms.Timer animationTimer;
    }
}
