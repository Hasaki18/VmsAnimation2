using System.Drawing;
using VMS_Controller.Models;
using VMS_Controller.Services;

namespace VMS_Controller
{
    /// <summary>
    /// Animation preview form - simulates animation playback
    /// </summary>
    public partial class AnimationPreviewForm : Form
    {
        private List<AnimationStep> steps;
        private Dictionary<string, byte[]> imageCache; // Key: "FileNo_RecordNo", Value: MBI data
        private int currentStepIndex;
        private bool isPlaying;
        private bool isPaused;
        private int flashRemainingCount; // Flash counter: FlashCount * 2 (on + off)

        public AnimationPreviewForm(List<AnimationStep> animationSteps, Dictionary<string, byte[]> images)
        {
            InitializeComponent();
            steps = new List<AnimationStep>(animationSteps);
            imageCache = images;
            currentStepIndex = 0;
            isPlaying = false;
            isPaused = false;
            flashRemainingCount = 0;

            UpdateStepInfo();
        }

        private void BtnPlay_Click(object? sender, EventArgs e)
        {
            if (steps.Count == 0)
            {
                MessageBox.Show("Animasyon adımı yok!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isPaused)
            {
                // Resume from pause
                isPaused = false;
                isPlaying = true;
                btnPlay.Enabled = false;
                btnPause.Enabled = true;
                btnStop.Enabled = true;
                lblStatus.Text = "Oynatılıyor...";
            }
            else
            {
                // Start from beginning
                currentStepIndex = 0;
                isPlaying = true;
                isPaused = false;
                btnPlay.Enabled = false;
                btnPause.Enabled = true;
                btnStop.Enabled = true;
                lblStatus.Text = "Oynatılıyor...";
                ExecuteNextStep();
            }
        }

        private void BtnPause_Click(object? sender, EventArgs e)
        {
            if (isPlaying)
            {
                isPaused = true;
                isPlaying = false;
                animationTimer.Stop();
                btnPlay.Enabled = true;
                btnPause.Enabled = false;
                lblStatus.Text = "Duraklatıldı";
            }
        }

        private void BtnStop_Click(object? sender, EventArgs e)
        {
            StopAnimation();
        }

        private void StopAnimation()
        {
            isPlaying = false;
            isPaused = false;
            animationTimer.Stop();
            currentStepIndex = 0;
            flashRemainingCount = 0;
            btnPlay.Enabled = true;
            btnPause.Enabled = false;
            btnStop.Enabled = false;
            lblStatus.Text = "Durduruldu";
            picDisplay.Image = null;
            picDisplay.BackColor = Color.Black;
            picDisplay.Visible = true; // Reset visibility after flash
            UpdateStepInfo();
        }

        private void ExecuteNextStep()
        {
            if (!isPlaying || currentStepIndex >= steps.Count)
            {
                if (isPlaying)
                {
                    // Animation completed
                    StopAnimation();
                    lblStatus.Text = "Animasyon tamamlandı";
                }
                return;
            }

            var step = steps[currentStepIndex];
            UpdateStepInfo();

            switch (step.StepType)
            {
                case VmsConstants.STEP_TYPE_SHOW_IMAGE:
                    ExecuteShowImage(step);
                    break;

                case VmsConstants.STEP_TYPE_DELAY:
                    ExecuteDelay(step);
                    break;

                case VmsConstants.STEP_TYPE_FLASH:
                    ExecuteFlash(step);
                    break;

                case VmsConstants.STEP_TYPE_CLEAR_SCREEN:
                    ExecuteClearScreen();
                    break;

                case VmsConstants.STEP_TYPE_GOTO:
                    ExecuteGoto(step);
                    break;

                default:
                    // Unknown step, skip to next
                    currentStepIndex++;
                    ExecuteNextStep();
                    break;
            }
        }

        private void ExecuteShowImage(AnimationStep step)
        {
            string key = $"{step.FileNo}_{step.RecordNo}";
            
            if (imageCache.TryGetValue(key, out byte[]? mbiData))
            {
                try
                {
                    var bitmap = MbiConverter.MbiToBitmap(mbiData);
                    picDisplay.Image?.Dispose();
                    picDisplay.Image = bitmap;
                    lblStatus.Text = $"Resim gösteriliyor: File={step.FileNo}, Rec={step.RecordNo}";
                }
                catch (Exception ex)
                {
                    lblStatus.Text = $"Resim yükleme hatası: {ex.Message}";
                }
            }
            else
            {
                lblStatus.Text = $"Resim bulunamadı: File={step.FileNo}, Rec={step.RecordNo}";
            }

            currentStepIndex++;
            ExecuteNextStep();
        }

        private void ExecuteDelay(AnimationStep step)
        {
            lblStatus.Text = $"Bekleniyor: {step.DelayMs} ms";
            
            // Validate delay value fits in int range for Timer.Interval
            if (step.DelayMs > int.MaxValue)
            {
                lblStatus.Text = $"Hata: Bekleme süresi çok büyük ({step.DelayMs} ms). Maksimum: {int.MaxValue} ms";
                currentStepIndex++;
                ExecuteNextStep();
                return;
            }
            
            animationTimer.Interval = (int)step.DelayMs;
            animationTimer.Start();
        }

        private void ExecuteFlash(AnimationStep step)
        {
            // Initialize flash counter on first call for this step
            if (flashRemainingCount == 0)
            {
                flashRemainingCount = step.FlashCount * 2; // Each flash = on + off
                lblStatus.Text = $"Flash: {step.FlashCount} kere yapılacak";
            }

            // Toggle display visibility
            picDisplay.Visible = !picDisplay.Visible;
            flashRemainingCount--;

            if (flashRemainingCount > 0)
            {
                // Continue flashing - set timer for next toggle (250ms interval)
                lblStatus.Text = $"Flash: {(flashRemainingCount + 1) / 2} kaldı";
                animationTimer.Interval = 250;
                animationTimer.Start();
            }
            else
            {
                // Flash completed - ensure display is visible and move to next step
                picDisplay.Visible = true;
                flashRemainingCount = 0;
                currentStepIndex++;
                lblStatus.Text = "Flash tamamlandı";
                ExecuteNextStep();
            }
        }

        private void ExecuteClearScreen()
        {
            picDisplay.Image?.Dispose();
            picDisplay.Image = null;
            picDisplay.BackColor = Color.Black;
            lblStatus.Text = "Ekran temizlendi";
            currentStepIndex++;
            ExecuteNextStep();
        }

        private void ExecuteGoto(AnimationStep step)
        {
            if (step.GotoIndex < steps.Count)
            {
                currentStepIndex = step.GotoIndex;
                lblStatus.Text = $"Animasyon adımına atlandı: {step.GotoIndex}";
                ExecuteNextStep();
            }
            else
            {
                lblStatus.Text = $"Geçersiz goto indeksi: {step.GotoIndex}";
                currentStepIndex++;
                ExecuteNextStep();
            }
        }

        private void AnimationTimer_Tick(object? sender, EventArgs e)
        {
            animationTimer.Stop();

            if (!isPlaying)
                return;

            var step = steps[currentStepIndex];

            if (step.StepType == VmsConstants.STEP_TYPE_DELAY)
            {
                currentStepIndex++;
                ExecuteNextStep();
            }
            else if (step.StepType == VmsConstants.STEP_TYPE_FLASH)
            {
                ExecuteFlash(step);
            }
        }

        private void UpdateStepInfo()
        {
            lblStepInfo.Text = $"Adım: {currentStepIndex + 1} / {steps.Count}";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            StopAnimation();
            base.OnFormClosing(e);
        }
    }
}
