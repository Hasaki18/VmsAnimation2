namespace VMS_Controller
{
    partial class MainForm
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
            
            // Main Form
            this.Text = "VMS Controller - Modbus TCP";
            this.Size = new System.Drawing.Size(1200, 800);
            this.MinimumSize = new System.Drawing.Size(1024, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Connection Panel
            this.grpConnection = new GroupBox();
            this.grpConnection.Text = "Bağlantı";
            this.grpConnection.Dock = DockStyle.Top;
            this.grpConnection.Height = 60;

            this.lblIp = new Label();
            this.lblIp.Text = "IP Adresi:";
            this.lblIp.Location = new System.Drawing.Point(10, 25);
            this.lblIp.AutoSize = true;

            this.txtIp = new TextBox();
            this.txtIp.Location = new System.Drawing.Point(80, 22);
            this.txtIp.Size = new System.Drawing.Size(120, 23);
            this.txtIp.Text = "192.168.1.100";

            this.lblPort = new Label();
            this.lblPort.Text = "Port:";
            this.lblPort.Location = new System.Drawing.Point(220, 25);
            this.lblPort.AutoSize = true;

            this.txtPort = new TextBox();
            this.txtPort.Location = new System.Drawing.Point(260, 22);
            this.txtPort.Size = new System.Drawing.Size(60, 23);
            this.txtPort.Text = "502";

            this.btnConnect = new Button();
            this.btnConnect.Text = "Bağlan";
            this.btnConnect.Location = new System.Drawing.Point(340, 20);
            this.btnConnect.Size = new System.Drawing.Size(80, 27);
            this.btnConnect.Click += BtnConnect_Click;

            this.btnDisconnect = new Button();
            this.btnDisconnect.Text = "Bağlantıyı Kes";
            this.btnDisconnect.Location = new System.Drawing.Point(430, 20);
            this.btnDisconnect.Size = new System.Drawing.Size(100, 27);
            this.btnDisconnect.Enabled = false;
            this.btnDisconnect.Click += BtnDisconnect_Click;

            this.lblStatus = new Label();
            this.lblStatus.Text = "● Bağlı Değil";
            this.lblStatus.Location = new System.Drawing.Point(550, 25);
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.Red;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10, System.Drawing.FontStyle.Bold);

            this.grpConnection.Controls.AddRange(new Control[] {
                this.lblIp, this.txtIp, this.lblPort, this.txtPort,
                this.btnConnect, this.btnDisconnect, this.lblStatus
            });

            // Tab Control
            this.tabControl = new TabControl();
            this.tabControl.Dock = DockStyle.Fill;

            // Tab 1: Device Settings
            this.tabDeviceSettings = new TabPage("Cihaz Ayarları");
            InitializeDeviceSettingsTab();

            // Tab 2: Image Upload/Read
            this.tabImageUpload = new TabPage("Resim Yükleme/Okuma");
            InitializeImageUploadTab();

            // Tab 3: Animation Designer
            this.tabAnimation = new TabPage("Animasyon Tasarımı");
            InitializeAnimationTab();

            // Tab 4: Memory Management
            this.tabMemory = new TabPage("Hafıza Yönetimi");
            InitializeMemoryTab();

            this.tabControl.TabPages.AddRange(new TabPage[] {
                this.tabDeviceSettings, this.tabImageUpload, this.tabAnimation, this.tabMemory
            });

            // Log Panel
            this.grpLog = new GroupBox();
            this.grpLog.Text = "İşlem Kayıtları";
            this.grpLog.Dock = DockStyle.Bottom;
            this.grpLog.Height = 120;

            this.txtLog = new RichTextBox();
            this.txtLog.Dock = DockStyle.Fill;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9);
            this.txtLog.ReadOnly = true;
            this.txtLog.BackColor = System.Drawing.Color.Black;
            this.txtLog.ForeColor = System.Drawing.Color.Lime;

            this.grpLog.Controls.Add(this.txtLog);

            // Add controls to form in correct order for docking
            // Controls added LATER get docking priority (appear on top in docking hierarchy)
            // So: Add Fill FIRST, then Bottom, then Top
            // This ensures Top/Bottom claim their space, and Fill gets the remainder
            this.Controls.Add(this.tabControl);      // Dock=Fill
            this.Controls.Add(this.grpLog);          // Dock=Bottom
            this.Controls.Add(this.grpConnection);   // Dock=Top

            // Wire up Load event to set SplitterDistance after form is sized
            this.Load += MainForm_Load;
        }

        private void InitializeDeviceSettingsTab()
        {
            // Ethernet Settings Group
            var grpEthernet = new GroupBox();
            grpEthernet.Text = "Ethernet Ayarları";
            grpEthernet.Location = new System.Drawing.Point(10, 10);
            grpEthernet.Size = new System.Drawing.Size(350, 150);

            var lblDeviceIp = new Label();
            lblDeviceIp.Text = "Cihaz IP:";
            lblDeviceIp.Location = new System.Drawing.Point(10, 30);
            lblDeviceIp.AutoSize = true;

            this.txtDeviceIp = new TextBox();
            this.txtDeviceIp.Location = new System.Drawing.Point(100, 27);
            this.txtDeviceIp.Size = new System.Drawing.Size(120, 23);

            var lblDevicePort = new Label();
            lblDevicePort.Text = "TCP Port:";
            lblDevicePort.Location = new System.Drawing.Point(10, 60);
            lblDevicePort.AutoSize = true;

            this.numDevicePort = new NumericUpDown();
            this.numDevicePort.Location = new System.Drawing.Point(100, 57);
            this.numDevicePort.Size = new System.Drawing.Size(80, 23);
            this.numDevicePort.Minimum = 1;
            this.numDevicePort.Maximum = 65535;
            this.numDevicePort.Value = 502;

            this.btnReadEthernet = new Button();
            this.btnReadEthernet.Text = "Oku";
            this.btnReadEthernet.Location = new System.Drawing.Point(100, 100);
            this.btnReadEthernet.Size = new System.Drawing.Size(80, 30);
            this.btnReadEthernet.Click += BtnReadEthernet_Click;

            this.btnWriteEthernet = new Button();
            this.btnWriteEthernet.Text = "Yaz";
            this.btnWriteEthernet.Location = new System.Drawing.Point(190, 100);
            this.btnWriteEthernet.Size = new System.Drawing.Size(80, 30);
            this.btnWriteEthernet.Click += BtnWriteEthernet_Click;

            grpEthernet.Controls.AddRange(new Control[] {
                lblDeviceIp, this.txtDeviceIp, lblDevicePort, this.numDevicePort,
                this.btnReadEthernet, this.btnWriteEthernet
            });

            // Panel Dimensions Group
            var grpDimensions = new GroupBox();
            grpDimensions.Text = "Pano Ebatları";
            grpDimensions.Location = new System.Drawing.Point(370, 10);
            grpDimensions.Size = new System.Drawing.Size(350, 150);

            var lblRows = new Label();
            lblRows.Text = "Satır (8-128):";
            lblRows.Location = new System.Drawing.Point(10, 30);
            lblRows.AutoSize = true;

            this.numRows = new NumericUpDown();
            this.numRows.Location = new System.Drawing.Point(120, 27);
            this.numRows.Size = new System.Drawing.Size(80, 23);
            this.numRows.Minimum = 8;
            this.numRows.Maximum = 128;
            this.numRows.Value = 32;

            var lblCols = new Label();
            lblCols.Text = "Sütun (16-512):";
            lblCols.Location = new System.Drawing.Point(10, 60);
            lblCols.AutoSize = true;

            this.numCols = new NumericUpDown();
            this.numCols.Location = new System.Drawing.Point(120, 57);
            this.numCols.Size = new System.Drawing.Size(80, 23);
            this.numCols.Minimum = 16;
            this.numCols.Maximum = 512;
            this.numCols.Value = 96;

            this.btnReadDimensions = new Button();
            this.btnReadDimensions.Text = "Oku";
            this.btnReadDimensions.Location = new System.Drawing.Point(120, 100);
            this.btnReadDimensions.Size = new System.Drawing.Size(80, 30);
            this.btnReadDimensions.Click += BtnReadDimensions_Click;

            this.btnWriteDimensions = new Button();
            this.btnWriteDimensions.Text = "Yaz";
            this.btnWriteDimensions.Location = new System.Drawing.Point(210, 100);
            this.btnWriteDimensions.Size = new System.Drawing.Size(80, 30);
            this.btnWriteDimensions.Click += BtnWriteDimensions_Click;

            grpDimensions.Controls.AddRange(new Control[] {
                lblRows, this.numRows, lblCols, this.numCols,
                this.btnReadDimensions, this.btnWriteDimensions
            });

            // Work Mode Group
            var grpWorkMode = new GroupBox();
            grpWorkMode.Text = "Çalışma Modu";
            grpWorkMode.Location = new System.Drawing.Point(730, 10);
            grpWorkMode.Size = new System.Drawing.Size(350, 150);

            this.rbOffline = new RadioButton();
            this.rbOffline.Text = "Offline";
            this.rbOffline.Location = new System.Drawing.Point(20, 30);
            this.rbOffline.AutoSize = true;
            this.rbOffline.Checked = true;

            this.rbOnline = new RadioButton();
            this.rbOnline.Text = "Online";
            this.rbOnline.Location = new System.Drawing.Point(20, 55);
            this.rbOnline.AutoSize = true;

            this.btnReadWorkMode = new Button();
            this.btnReadWorkMode.Text = "Oku";
            this.btnReadWorkMode.Location = new System.Drawing.Point(120, 100);
            this.btnReadWorkMode.Size = new System.Drawing.Size(80, 30);
            this.btnReadWorkMode.Click += BtnReadWorkMode_Click;

            this.btnWriteWorkMode = new Button();
            this.btnWriteWorkMode.Text = "Yaz";
            this.btnWriteWorkMode.Location = new System.Drawing.Point(210, 100);
            this.btnWriteWorkMode.Size = new System.Drawing.Size(80, 30);
            this.btnWriteWorkMode.Click += BtnWriteWorkMode_Click;

            grpWorkMode.Controls.AddRange(new Control[] {
                this.rbOffline, this.rbOnline, this.btnReadWorkMode, this.btnWriteWorkMode
            });

            this.tabDeviceSettings.Controls.AddRange(new Control[] {
                grpEthernet, grpDimensions, grpWorkMode
            });
        }

        private void InitializeImageUploadTab()
        {
            // Use SplitContainer for left (list) and right (preview) panels
            this.splitImageUpload = new SplitContainer();
            this.splitImageUpload.Dock = DockStyle.Fill;
            this.splitImageUpload.Orientation = Orientation.Vertical;
            this.splitImageUpload.IsSplitterFixed = false;
            // Note: Panel1MinSize will be set to small values here; SplitterDistance will be set in Load event

            // Left panel - Image list and controls
            var pnlLeft = new Panel();
            pnlLeft.Dock = DockStyle.Fill;

            // Single Image Upload Group (NEW for BUG 2)
            var grpSingleImage = new GroupBox();
            grpSingleImage.Text = "Tekli Resim Yükle";
            grpSingleImage.Location = new System.Drawing.Point(10, 10);
            grpSingleImage.Size = new System.Drawing.Size(580, 170);
            grpSingleImage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.btnSingleSelectImage = new Button();
            this.btnSingleSelectImage.Text = "Resim Seç...";
            this.btnSingleSelectImage.Location = new System.Drawing.Point(10, 25);
            this.btnSingleSelectImage.Size = new System.Drawing.Size(120, 30);
            this.btnSingleSelectImage.Click += BtnSingleSelectImage_Click;

            this.picSinglePreview = new PictureBox();
            this.picSinglePreview.Location = new System.Drawing.Point(140, 25);
            this.picSinglePreview.Size = new System.Drawing.Size(100, 100);
            this.picSinglePreview.BorderStyle = BorderStyle.FixedSingle;
            this.picSinglePreview.SizeMode = PictureBoxSizeMode.Zoom;
            this.picSinglePreview.BackColor = System.Drawing.Color.LightGray;

            this.btnSingleScanMemory = new Button();
            this.btnSingleScanMemory.Text = "Hafızayı Tara";
            this.btnSingleScanMemory.Location = new System.Drawing.Point(250, 25);
            this.btnSingleScanMemory.Size = new System.Drawing.Size(120, 30);
            this.btnSingleScanMemory.Click += BtnSingleScanMemory_Click;

            this.lblSingleImageInfo = new Label();
            this.lblSingleImageInfo.Text = "Son kayıtlı resim: -";
            this.lblSingleImageInfo.Location = new System.Drawing.Point(250, 65);
            this.lblSingleImageInfo.Size = new System.Drawing.Size(320, 20);
            this.lblSingleImageInfo.ForeColor = System.Drawing.Color.Blue;

            this.btnSingleUpload = new Button();
            this.btnSingleUpload.Text = "Yükle";
            this.btnSingleUpload.Location = new System.Drawing.Point(250, 95);
            this.btnSingleUpload.Size = new System.Drawing.Size(100, 30);
            this.btnSingleUpload.Enabled = false;
            this.btnSingleUpload.Click += BtnSingleUpload_Click;

            this.btnSaveSingleMbi = new Button();
            this.btnSaveSingleMbi.Text = "MBI Kaydet";
            this.btnSaveSingleMbi.Location = new System.Drawing.Point(360, 95);
            this.btnSaveSingleMbi.Size = new System.Drawing.Size(100, 30);
            this.btnSaveSingleMbi.Enabled = false;
            this.btnSaveSingleMbi.Click += BtnSaveSingleMbi_Click;

            this.lblSingleFileName = new Label();
            this.lblSingleFileName.Text = "Resim seçilmedi";
            this.lblSingleFileName.Location = new System.Drawing.Point(10, 65);
            this.lblSingleFileName.Size = new System.Drawing.Size(220, 60);
            this.lblSingleFileName.ForeColor = System.Drawing.Color.Gray;

            // File No and Record No controls
            this.lblSingleFileNo = new Label();
            this.lblSingleFileNo.Text = "File No:";
            this.lblSingleFileNo.Location = new System.Drawing.Point(250, 135);
            this.lblSingleFileNo.Size = new System.Drawing.Size(50, 20);
            this.lblSingleFileNo.TextAlign = ContentAlignment.MiddleRight;

            this.numSingleFileNo = new NumericUpDown();
            this.numSingleFileNo.Location = new System.Drawing.Point(305, 133);
            this.numSingleFileNo.Size = new System.Drawing.Size(80, 25);
            this.numSingleFileNo.Minimum = VMS_Controller.Models.VmsConstants.MIN_IMAGE_FILE_NO;
            this.numSingleFileNo.Maximum = VMS_Controller.Models.VmsConstants.MAX_IMAGE_FILE_NO;
            this.numSingleFileNo.Value = VMS_Controller.Models.VmsConstants.MIN_IMAGE_FILE_NO;

            this.lblSingleRecordNo = new Label();
            this.lblSingleRecordNo.Text = "Rec No:";
            this.lblSingleRecordNo.Location = new System.Drawing.Point(390, 135);
            this.lblSingleRecordNo.Size = new System.Drawing.Size(50, 20);
            this.lblSingleRecordNo.TextAlign = ContentAlignment.MiddleRight;

            this.numSingleRecordNo = new NumericUpDown();
            this.numSingleRecordNo.Location = new System.Drawing.Point(445, 133);
            this.numSingleRecordNo.Size = new System.Drawing.Size(80, 25);
            this.numSingleRecordNo.Minimum = VMS_Controller.Models.VmsConstants.MIN_RECORD_NO;
            this.numSingleRecordNo.Maximum = VMS_Controller.Models.VmsConstants.MAX_RECORD_NO;
            this.numSingleRecordNo.Value = VMS_Controller.Models.VmsConstants.MIN_RECORD_NO;

            grpSingleImage.Controls.AddRange(new Control[] {
                this.btnSingleSelectImage, this.picSinglePreview, this.btnSingleScanMemory,
                this.lblSingleImageInfo, this.btnSingleUpload, this.btnSaveSingleMbi,
                this.lblSingleFileName,
                this.lblSingleFileNo, this.numSingleFileNo,
                this.lblSingleRecordNo, this.numSingleRecordNo
            });

            // Multi-Image Selection controls group
            var grpSelection = new GroupBox();
            grpSelection.Text = "Çoklu Resim Seçimi";
            grpSelection.Location = new System.Drawing.Point(10, 190);
            grpSelection.Size = new System.Drawing.Size(580, 100);
            grpSelection.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.btnSelectBmp = new Button();
            this.btnSelectBmp.Text = "Çoklu Resim Seç...";
            this.btnSelectBmp.Location = new System.Drawing.Point(10, 25);
            this.btnSelectBmp.Size = new System.Drawing.Size(150, 30);
            this.btnSelectBmp.Click += BtnSelectBmp_Click;

            var lblStartFileNo = new Label();
            lblStartFileNo.Text = "Başlangıç File No:";
            lblStartFileNo.Location = new System.Drawing.Point(10, 65);
            lblStartFileNo.AutoSize = true;

            this.numStartFileNo = new NumericUpDown();
            this.numStartFileNo.Location = new System.Drawing.Point(130, 63);
            this.numStartFileNo.Size = new System.Drawing.Size(80, 23);
            this.numStartFileNo.Minimum = 16;
            this.numStartFileNo.Maximum = 4015;
            this.numStartFileNo.Value = 16;

            var lblFileGap = new Label();
            lblFileGap.Text = "File No Boşluk:";
            lblFileGap.Location = new System.Drawing.Point(350, 65);
            lblFileGap.AutoSize = true;

            this.numFileGap = new NumericUpDown();
            this.numFileGap.Location = new System.Drawing.Point(460, 63);
            this.numFileGap.Size = new System.Drawing.Size(60, 23);
            this.numFileGap.Minimum = 0;
            this.numFileGap.Maximum = 5;
            this.numFileGap.Value = 0;

            this.btnAutoAssign = new Button();
            this.btnAutoAssign.Text = "Otomatik Ata";
            this.btnAutoAssign.Location = new System.Drawing.Point(220, 60);
            this.btnAutoAssign.Size = new System.Drawing.Size(120, 30);
            this.btnAutoAssign.Click += BtnAutoAssign_Click;

            this.lblSelectedFile = new Label();
            this.lblSelectedFile.Text = "Henüz resim seçilmedi";
            this.lblSelectedFile.Location = new System.Drawing.Point(170, 30);
            this.lblSelectedFile.Size = new System.Drawing.Size(400, 20);
            this.lblSelectedFile.ForeColor = System.Drawing.Color.Gray;

            grpSelection.Controls.AddRange(new Control[] {
                this.btnSelectBmp, lblStartFileNo, this.numStartFileNo, lblFileGap, this.numFileGap, this.btnAutoAssign, this.lblSelectedFile
            });

            // Image list DataGridView
            this.dgvImages = new DataGridView();
            this.dgvImages.Location = new System.Drawing.Point(10, 300);
            this.dgvImages.Size = new System.Drawing.Size(580, 200);
            this.dgvImages.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvImages.AllowUserToAddRows = false;
            this.dgvImages.AllowUserToDeleteRows = false;
            this.dgvImages.ReadOnly = true;
            this.dgvImages.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvImages.MultiSelect = false;
            this.dgvImages.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvImages.SelectionChanged += DgvImages_SelectionChanged;

            // Add columns
            this.dgvImages.Columns.Add("colIndex", "#");
            this.dgvImages.Columns.Add("colFileName", "Dosya Adı");
            this.dgvImages.Columns.Add("colImageSize", "Boyut");
            this.dgvImages.Columns.Add("colMbiSize", "MBI Boyut");
            this.dgvImages.Columns.Add("colStartFileNo", "File No");
            this.dgvImages.Columns.Add("colStartRecNo", "Rec No");
            this.dgvImages.Columns.Add("colFileRange", "File Aralığı");
            this.dgvImages.Columns.Add("colStatus", "Durum");

            this.dgvImages.Columns[0].Width = 40;
            this.dgvImages.Columns[1].Width = 150;
            this.dgvImages.Columns[2].Width = 80;
            this.dgvImages.Columns[3].Width = 90;
            this.dgvImages.Columns[4].Width = 60;
            this.dgvImages.Columns[5].Width = 60;
            this.dgvImages.Columns[6].Width = 80;
            this.dgvImages.Columns[7].Width = 80;

            // Action buttons
            this.btnUploadAll = new Button();
            this.btnUploadAll.Text = "Tümünü Yükle";
            this.btnUploadAll.Location = new System.Drawing.Point(10, 510);
            this.btnUploadAll.Size = new System.Drawing.Size(120, 35);
            this.btnUploadAll.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnUploadAll.Click += BtnUploadAll_Click;

            this.btnUploadImage = new Button();
            this.btnUploadImage.Text = "Seçili Yükle";
            this.btnUploadImage.Location = new System.Drawing.Point(140, 510);
            this.btnUploadImage.Size = new System.Drawing.Size(120, 35);
            this.btnUploadImage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnUploadImage.Click += BtnUploadImage_Click;

            this.btnReadImage = new Button();
            this.btnReadImage.Text = "Resmi Oku";
            this.btnReadImage.Location = new System.Drawing.Point(270, 510);
            this.btnReadImage.Size = new System.Drawing.Size(120, 35);
            this.btnReadImage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnReadImage.Click += BtnReadImage_Click;

            this.btnRemoveImage = new Button();
            this.btnRemoveImage.Text = "Listeden Sil";
            this.btnRemoveImage.Location = new System.Drawing.Point(400, 510);
            this.btnRemoveImage.Size = new System.Drawing.Size(120, 35);
            this.btnRemoveImage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnRemoveImage.Click += BtnRemoveImage_Click;

            // Single image button (for FEATURE 1)
            this.btnSelectSingleBmp = new Button();
            this.btnSelectSingleBmp.Text = "Tekli Resim Gönder";
            this.btnSelectSingleBmp.Location = new System.Drawing.Point(10, 555);
            this.btnSelectSingleBmp.Size = new System.Drawing.Size(150, 30);
            this.btnSelectSingleBmp.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnSelectSingleBmp.Click += BtnSelectSingleBmp_Click;

            // MBI file operations buttons (for FEATURE 2)
            this.btnSaveMbi = new Button();
            this.btnSaveMbi.Text = "MBI Olarak Kaydet";
            this.btnSaveMbi.Location = new System.Drawing.Point(170, 555);
            this.btnSaveMbi.Size = new System.Drawing.Size(150, 30);
            this.btnSaveMbi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnSaveMbi.Click += BtnSaveMbi_Click;

            this.btnLoadMbi = new Button();
            this.btnLoadMbi.Text = "MBI Dosyası Aç";
            this.btnLoadMbi.Location = new System.Drawing.Point(330, 555);
            this.btnLoadMbi.Size = new System.Drawing.Size(150, 30);
            this.btnLoadMbi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnLoadMbi.Click += BtnLoadMbi_Click;

            // Progress controls
            this.progressBar = new ProgressBar();
            this.progressBar.Location = new System.Drawing.Point(10, 595);
            this.progressBar.Size = new System.Drawing.Size(510, 23);
            this.progressBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            this.lblProgress = new Label();
            this.lblProgress.Text = "";
            this.lblProgress.Location = new System.Drawing.Point(530, 598);
            this.lblProgress.Size = new System.Drawing.Size(60, 20);
            this.lblProgress.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            pnlLeft.Controls.AddRange(new Control[] {
                grpSingleImage, grpSelection, this.dgvImages,
                this.btnUploadAll, this.btnUploadImage, this.btnReadImage, this.btnRemoveImage,
                this.btnSelectSingleBmp, this.btnSaveMbi, this.btnLoadMbi,
                this.progressBar, this.lblProgress
            });

            // Right panel - Image preview
            var pnlRight = new Panel();
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.BackColor = System.Drawing.Color.Black;

            this.picPreview = new PictureBox();
            this.picPreview.Dock = DockStyle.Fill;
            this.picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            this.picPreview.BackColor = System.Drawing.Color.Black;

            pnlRight.Controls.Add(this.picPreview);

            // Add panels to split container
            this.splitImageUpload.Panel1.Controls.Add(pnlLeft);
            this.splitImageUpload.Panel2.Controls.Add(pnlRight);

            this.tabImageUpload.Controls.Add(this.splitImageUpload);
            
            // Use small MinSize values to avoid InvalidOperationException during initialization
            // Proper SplitterDistance will be set in MainForm_Load event
            this.splitImageUpload.Panel1MinSize = 50;
            this.splitImageUpload.Panel2MinSize = 50;
        }

        private void InitializeAnimationTab()
        {
            // Create nested SplitContainers for 3-panel layout
            // Main split: Left panel | (Center + Right panels)
            this.splitAnimationMain = new SplitContainer();
            this.splitAnimationMain.Dock = DockStyle.Fill;
            this.splitAnimationMain.Orientation = Orientation.Vertical;
            this.splitAnimationMain.IsSplitterFixed = false;
            // Note: Panel1MinSize will be set to small values; SplitterDistance will be set in Load event

            // Secondary split: Center panel | Right panel
            this.splitAnimationSecondary = new SplitContainer();
            this.splitAnimationSecondary.Dock = DockStyle.Fill;
            this.splitAnimationSecondary.Orientation = Orientation.Vertical;
            this.splitAnimationSecondary.IsSplitterFixed = false;
            // Note: Panel1MinSize will be set to small values; SplitterDistance will be set in Load event

            // Left panel - Image thumbnails list
            var pnlImageList = new Panel();
            pnlImageList.Dock = DockStyle.Fill;

            var lblImageList = new Label();
            lblImageList.Text = "Mevcut Resimler";
            lblImageList.Dock = DockStyle.Top;
            lblImageList.Height = 25;
            lblImageList.Font = new System.Drawing.Font("Microsoft Sans Serif", 10, System.Drawing.FontStyle.Bold);
            lblImageList.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblImageList.Padding = new Padding(5, 0, 0, 0);

            // Create a panel for the buttons at the bottom of the left panel
            var pnlLeftButtons = new Panel();
            pnlLeftButtons.Dock = DockStyle.Bottom;
            pnlLeftButtons.Height = 70;
            pnlLeftButtons.Padding = new Padding(5);

            this.btnLoadImagesFromMemory = new Button();
            this.btnLoadImagesFromMemory.Text = "Hafızadan Oku";
            this.btnLoadImagesFromMemory.Dock = DockStyle.Top;
            this.btnLoadImagesFromMemory.Height = 30;
            this.btnLoadImagesFromMemory.Click += BtnLoadImagesFromMemory_Click;

            this.btnLoadImagesFromList = new Button();
            this.btnLoadImagesFromList.Text = "Listeden Oku";
            this.btnLoadImagesFromList.Dock = DockStyle.Bottom;
            this.btnLoadImagesFromList.Height = 30;
            this.btnLoadImagesFromList.Click += BtnLoadImagesFromList_Click;

            pnlLeftButtons.Controls.AddRange(new Control[] { 
                this.btnLoadImagesFromList, this.btnLoadImagesFromMemory
            });

            this.flpImageThumbnails = new FlowLayoutPanel();
            this.flpImageThumbnails.Dock = DockStyle.Fill;
            this.flpImageThumbnails.AutoScroll = true;
            this.flpImageThumbnails.BorderStyle = BorderStyle.FixedSingle;
            this.flpImageThumbnails.Padding = new Padding(5);

            // Add controls in correct order for docking: Fill, Bottom, Top
            pnlImageList.Controls.AddRange(new Control[] {
                this.flpImageThumbnails, pnlLeftButtons, lblImageList
            });

            // Center panel - Animation steps DataGridView
            var pnlCenter = new Panel();
            pnlCenter.Dock = DockStyle.Fill;

            var lblSteps = new Label();
            lblSteps.Text = "Animasyon Adımları";
            lblSteps.Dock = DockStyle.Top;
            lblSteps.Height = 25;
            lblSteps.Font = new System.Drawing.Font("Microsoft Sans Serif", 10, System.Drawing.FontStyle.Bold);
            lblSteps.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // Create a panel for the buttons at the bottom of the center panel
            var pnlCenterButtons = new Panel();
            pnlCenterButtons.Dock = DockStyle.Bottom;
            pnlCenterButtons.Height = 80;
            pnlCenterButtons.Padding = new Padding(5);

            // Row 1: Step manipulation buttons
            this.btnRemoveStep = new Button();
            this.btnRemoveStep.Text = "Sil";
            this.btnRemoveStep.Location = new System.Drawing.Point(0, 5);
            this.btnRemoveStep.Size = new System.Drawing.Size(70, 30);
            this.btnRemoveStep.Click += BtnRemoveStep_Click;

            this.btnMoveUp = new Button();
            this.btnMoveUp.Text = "↑";
            this.btnMoveUp.Location = new System.Drawing.Point(80, 5);
            this.btnMoveUp.Size = new System.Drawing.Size(50, 30);
            this.btnMoveUp.Click += BtnMoveUp_Click;

            this.btnMoveDown = new Button();
            this.btnMoveDown.Text = "↓";
            this.btnMoveDown.Location = new System.Drawing.Point(140, 5);
            this.btnMoveDown.Size = new System.Drawing.Size(50, 30);
            this.btnMoveDown.Click += BtnMoveDown_Click;

            this.btnClearAnimation = new Button();
            this.btnClearAnimation.Text = "Temizle";
            this.btnClearAnimation.Location = new System.Drawing.Point(200, 5);
            this.btnClearAnimation.Size = new System.Drawing.Size(90, 30);
            this.btnClearAnimation.Click += BtnClearAnimation_Click;

            // Row 2: File operations buttons
            this.btnSaveAnimation = new Button();
            this.btnSaveAnimation.Text = "Kaydet (PC)";
            this.btnSaveAnimation.Location = new System.Drawing.Point(0, 40);
            this.btnSaveAnimation.Size = new System.Drawing.Size(190, 30);
            this.btnSaveAnimation.Click += BtnSaveAnimation_Click;

            this.btnLoadAnimation = new Button();
            this.btnLoadAnimation.Text = "Dosyadan Yükle";
            this.btnLoadAnimation.Location = new System.Drawing.Point(200, 40);
            this.btnLoadAnimation.Size = new System.Drawing.Size(190, 30);
            this.btnLoadAnimation.Click += BtnLoadAnimation_Click;

            pnlCenterButtons.Controls.AddRange(new Control[] {
                this.btnRemoveStep, this.btnMoveUp, this.btnMoveDown, 
                this.btnClearAnimation, this.btnSaveAnimation, this.btnLoadAnimation
            });

            this.dgvAnimation = new DataGridView();
            this.dgvAnimation.Dock = DockStyle.Fill;
            this.dgvAnimation.AllowUserToAddRows = false;
            this.dgvAnimation.ReadOnly = true;
            this.dgvAnimation.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.dgvAnimation.Columns.Add("Index", "İndeks");
            this.dgvAnimation.Columns.Add("Type", "Tip");
            this.dgvAnimation.Columns.Add("Parameters", "Parametreler");

            this.dgvAnimation.Columns[0].Width = 60;
            this.dgvAnimation.Columns[1].Width = 120;
            this.dgvAnimation.Columns[2].Width = 200;

            // Add controls in correct order for docking: Fill, Bottom, Top
            pnlCenter.Controls.AddRange(new Control[] {
                this.dgvAnimation, pnlCenterButtons, lblSteps
            });

            // Right panel - Step controls
            var pnlRight = new Panel();
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.AutoScroll = true;

            int yPos = 10;

            // Show Image step
            var grpShowImage = new GroupBox();
            grpShowImage.Text = "Resim Ekle (0x01)";
            grpShowImage.Location = new System.Drawing.Point(10, yPos);
            grpShowImage.Size = new System.Drawing.Size(430, 100);
            grpShowImage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            var lblImgFileNo = new Label { Text = "File No:", Location = new System.Drawing.Point(10, 25), AutoSize = true };
            this.numStepImageFileNo = new NumericUpDown { Location = new System.Drawing.Point(80, 22), Size = new System.Drawing.Size(80, 23), Minimum = 16, Maximum = 4015, Value = 16 };
            
            var lblImgRecNo = new Label { Text = "Rec No:", Location = new System.Drawing.Point(180, 25), AutoSize = true };
            // Record No increments by 2 as per VMS protocol specification
            this.numStepImageRecNo = new NumericUpDown { Location = new System.Drawing.Point(240, 22), Size = new System.Drawing.Size(80, 23), Minimum = 0, Maximum = 2047, Value = 0, Increment = 2 };

            this.btnAddShowImage = new Button { Text = "Ekle", Location = new System.Drawing.Point(330, 20), Size = new System.Drawing.Size(80, 27) };
            this.btnAddShowImage.Click += BtnAddShowImage_Click;

            grpShowImage.Controls.AddRange(new Control[] { lblImgFileNo, this.numStepImageFileNo, lblImgRecNo, this.numStepImageRecNo, this.btnAddShowImage });
            yPos += 110;

            // Delay step
            var grpDelay = new GroupBox();
            grpDelay.Text = "Bekleme Ekle (0x02)";
            grpDelay.Location = new System.Drawing.Point(10, yPos);
            grpDelay.Size = new System.Drawing.Size(430, 80);
            grpDelay.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            var lblDelayMs = new Label { Text = "Süre (ms):", Location = new System.Drawing.Point(10, 25), AutoSize = true };
            this.numStepDelayMs = new NumericUpDown { Location = new System.Drawing.Point(80, 22), Size = new System.Drawing.Size(100, 23), Minimum = 0, Maximum = 4294967295, Value = 1000 };

            this.btnAddDelay = new Button { Text = "Ekle", Location = new System.Drawing.Point(330, 20), Size = new System.Drawing.Size(80, 27) };
            this.btnAddDelay.Click += BtnAddDelay_Click;

            grpDelay.Controls.AddRange(new Control[] { lblDelayMs, this.numStepDelayMs, this.btnAddDelay });
            yPos += 90;

            // Flash step
            var grpFlash = new GroupBox();
            grpFlash.Text = "Flash Ekle (0x03)";
            grpFlash.Location = new System.Drawing.Point(10, yPos);
            grpFlash.Size = new System.Drawing.Size(430, 80);
            grpFlash.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            var lblFlashCount = new Label { Text = "Sayı:", Location = new System.Drawing.Point(10, 25), AutoSize = true };
            this.numStepFlashCount = new NumericUpDown { Location = new System.Drawing.Point(80, 22), Size = new System.Drawing.Size(80, 23), Minimum = 1, Maximum = 65535, Value = 5 };

            this.btnAddFlash = new Button { Text = "Ekle", Location = new System.Drawing.Point(330, 20), Size = new System.Drawing.Size(80, 27) };
            this.btnAddFlash.Click += BtnAddFlash_Click;

            grpFlash.Controls.AddRange(new Control[] { lblFlashCount, this.numStepFlashCount, this.btnAddFlash });
            yPos += 90;

            // Clear screen step
            var grpClearScreen = new GroupBox();
            grpClearScreen.Text = "Ekranı Temizle (0x04)";
            grpClearScreen.Location = new System.Drawing.Point(10, yPos);
            grpClearScreen.Size = new System.Drawing.Size(430, 70);
            grpClearScreen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.btnAddClearScreen = new Button { Text = "Ekle", Location = new System.Drawing.Point(330, 20), Size = new System.Drawing.Size(80, 27) };
            this.btnAddClearScreen.Click += BtnAddClearScreen_Click;

            grpClearScreen.Controls.Add(this.btnAddClearScreen);
            yPos += 80;

            // Goto step
            var grpGoto = new GroupBox();
            grpGoto.Text = "Animasyona Git (0x05)";
            grpGoto.Location = new System.Drawing.Point(10, yPos);
            grpGoto.Size = new System.Drawing.Size(430, 80);
            grpGoto.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            var lblGotoIndex = new Label { Text = "İndeks:", Location = new System.Drawing.Point(10, 25), AutoSize = true };
            this.numStepGotoIndex = new NumericUpDown { Location = new System.Drawing.Point(80, 22), Size = new System.Drawing.Size(80, 23), Minimum = 0, Maximum = 511, Value = 0 };

            this.btnAddGoto = new Button { Text = "Ekle", Location = new System.Drawing.Point(330, 20), Size = new System.Drawing.Size(80, 27) };
            this.btnAddGoto.Click += BtnAddGoto_Click;

            grpGoto.Controls.AddRange(new Control[] { lblGotoIndex, this.numStepGotoIndex, this.btnAddGoto });
            yPos += 90;

            // Upload/Download/Preview buttons
            this.btnUploadAnimation = new Button();
            this.btnUploadAnimation.Text = "Cihaza Yükle";
            this.btnUploadAnimation.Location = new System.Drawing.Point(10, yPos);
            this.btnUploadAnimation.Size = new System.Drawing.Size(135, 35);
            this.btnUploadAnimation.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.btnUploadAnimation.Click += BtnUploadAnimation_Click;

            this.btnReadAnimation = new Button();
            this.btnReadAnimation.Text = "Cihazdan Oku";
            this.btnReadAnimation.Location = new System.Drawing.Point(155, yPos);
            this.btnReadAnimation.Size = new System.Drawing.Size(135, 35);
            this.btnReadAnimation.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.btnReadAnimation.Click += BtnReadAnimation_Click;

            this.btnPreviewAnimation = new Button();
            this.btnPreviewAnimation.Text = "Önizleme";
            this.btnPreviewAnimation.Location = new System.Drawing.Point(300, yPos);
            this.btnPreviewAnimation.Size = new System.Drawing.Size(130, 35);
            this.btnPreviewAnimation.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.btnPreviewAnimation.Click += BtnPreviewAnimation_Click;

            pnlRight.Controls.AddRange(new Control[] {
                grpShowImage, grpDelay, grpFlash, grpClearScreen, grpGoto,
                this.btnUploadAnimation, this.btnReadAnimation, this.btnPreviewAnimation
            });

            // Add panels to split containers
            this.splitAnimationMain.Panel1.Controls.Add(pnlImageList);
            this.splitAnimationSecondary.Panel1.Controls.Add(pnlCenter);
            this.splitAnimationSecondary.Panel2.Controls.Add(pnlRight);
            this.splitAnimationMain.Panel2.Controls.Add(this.splitAnimationSecondary);

            this.tabAnimation.Controls.Add(this.splitAnimationMain);
            
            // Use small MinSize values to avoid InvalidOperationException during initialization
            // Proper SplitterDistance will be set in MainForm_Load event
            this.splitAnimationMain.Panel1MinSize = 50;
            this.splitAnimationMain.Panel2MinSize = 50;
            
            this.splitAnimationSecondary.Panel1MinSize = 50;
            this.splitAnimationSecondary.Panel2MinSize = 50;
        }

        private void InitializeMemoryTab()
        {
            // Use SplitContainer for left (memory list) and right (preview)
            this.splitMemory = new SplitContainer();
            this.splitMemory.Dock = DockStyle.Fill;
            this.splitMemory.Orientation = Orientation.Vertical;
            this.splitMemory.IsSplitterFixed = false;
            // Note: Panel1MinSize will be set to small values; SplitterDistance will be set in Load event

            // Left panel - Memory contents
            var pnlLeft = new Panel();
            pnlLeft.Dock = DockStyle.Fill;

            // Toolbar at top
            var pnlToolbar = new Panel();
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Height = 120;

            this.btnScanMemory = new Button();
            this.btnScanMemory.Text = "Hafızayı Oku";
            this.btnScanMemory.Location = new System.Drawing.Point(10, 10);
            this.btnScanMemory.Size = new System.Drawing.Size(150, 35);
            this.btnScanMemory.Click += BtnScanMemory_Click;

            this.btnDeleteSelected = new Button();
            this.btnDeleteSelected.Text = "Seçileni Sil";
            this.btnDeleteSelected.Location = new System.Drawing.Point(170, 10);
            this.btnDeleteSelected.Size = new System.Drawing.Size(150, 35);
            this.btnDeleteSelected.Enabled = false;
            this.btnDeleteSelected.Click += BtnDeleteSelected_Click;

            this.lblMemoryStats = new Label();
            this.lblMemoryStats.Text = "Hafıza bilgisi yok. 'Hafızayı Oku' butonuna basın.";
            this.lblMemoryStats.Location = new System.Drawing.Point(10, 55);
            this.lblMemoryStats.Size = new System.Drawing.Size(680, 50);
            this.lblMemoryStats.Font = new System.Drawing.Font("Microsoft Sans Serif", 9);

            // Memory usage progress bar
            this.pgbMemoryUsage = new ProgressBar();
            this.pgbMemoryUsage.Location = new System.Drawing.Point(350, 15);
            this.pgbMemoryUsage.Size = new System.Drawing.Size(330, 25);
            this.pgbMemoryUsage.Minimum = 0;
            this.pgbMemoryUsage.Maximum = 4000; // Files 16-4015

            pnlToolbar.Controls.AddRange(new Control[] {
                this.btnScanMemory, this.btnDeleteSelected, this.lblMemoryStats, this.pgbMemoryUsage
            });

            // Memory list DataGridView
            this.dgvMemory = new DataGridView();
            this.dgvMemory.Dock = DockStyle.Fill;
            this.dgvMemory.AllowUserToAddRows = false;
            this.dgvMemory.AllowUserToDeleteRows = false;
            this.dgvMemory.ReadOnly = true;
            this.dgvMemory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMemory.MultiSelect = false;
            this.dgvMemory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMemory.SelectionChanged += DgvMemory_SelectionChanged;

            this.dgvMemory.Columns.Add("colFileRange", "File Aralığı");
            this.dgvMemory.Columns.Add("colImageSize", "Boyut (px)");
            this.dgvMemory.Columns.Add("colMbiSize", "MBI Boyut");
            this.dgvMemory.Columns.Add("colSectorCount", "Sektör Sayısı");

            this.dgvMemory.Columns[0].Width = 150;
            this.dgvMemory.Columns[1].Width = 120;
            this.dgvMemory.Columns[2].Width = 120;
            this.dgvMemory.Columns[3].Width = 120;

            pnlLeft.Controls.AddRange(new Control[] { pnlToolbar, this.dgvMemory });

            // Right panel - Image preview
            var pnlRight = new Panel();
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.BackColor = System.Drawing.Color.Black;

            var lblPreview = new Label();
            lblPreview.Text = "Önizleme";
            lblPreview.Dock = DockStyle.Top;
            lblPreview.Height = 25;
            lblPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblPreview.Font = new System.Drawing.Font("Microsoft Sans Serif", 10, System.Drawing.FontStyle.Bold);
            lblPreview.BackColor = System.Drawing.Color.LightGray;

            this.picMemoryPreview = new PictureBox();
            this.picMemoryPreview.Dock = DockStyle.Fill;
            this.picMemoryPreview.SizeMode = PictureBoxSizeMode.Zoom;
            this.picMemoryPreview.BackColor = System.Drawing.Color.Black;

            pnlRight.Controls.AddRange(new Control[] { lblPreview, this.picMemoryPreview });

            // Add panels to split container
            this.splitMemory.Panel1.Controls.Add(pnlLeft);
            this.splitMemory.Panel2.Controls.Add(pnlRight);

            this.tabMemory.Controls.Add(this.splitMemory);
            
            // Use small MinSize values to avoid InvalidOperationException during initialization
            // Proper SplitterDistance will be set in MainForm_Load event
            this.splitMemory.Panel1MinSize = 50;
            this.splitMemory.Panel2MinSize = 50;
        }

        #endregion

        // Form controls
        private GroupBox grpConnection = null!;
        private Label lblIp = null!;
        private TextBox txtIp = null!;
        private Label lblPort = null!;
        private TextBox txtPort = null!;
        private Button btnConnect = null!;
        private Button btnDisconnect = null!;
        private Label lblStatus = null!;

        private TabControl tabControl = null!;
        private TabPage tabDeviceSettings = null!;
        private TabPage tabImageUpload = null!;
        private TabPage tabAnimation = null!;
        private TabPage tabMemory = null!;

        private GroupBox grpLog = null!;
        private RichTextBox txtLog = null!;

        // Device Settings tab
        private TextBox txtDeviceIp = null!;
        private NumericUpDown numDevicePort = null!;
        private Button btnReadEthernet = null!;
        private Button btnWriteEthernet = null!;
        private NumericUpDown numRows = null!;
        private NumericUpDown numCols = null!;
        private Button btnReadDimensions = null!;
        private Button btnWriteDimensions = null!;
        private RadioButton rbOffline = null!;
        private RadioButton rbOnline = null!;
        private Button btnReadWorkMode = null!;
        private Button btnWriteWorkMode = null!;

        // Image Upload tab
        private Button btnSingleSelectImage = null!;
        private PictureBox picSinglePreview = null!;
        private Button btnSingleScanMemory = null!;
        private Label lblSingleImageInfo = null!;
        private Button btnSingleUpload = null!;
        private Button btnSaveSingleMbi = null!;
        private Label lblSingleFileName = null!;
        private NumericUpDown numSingleFileNo = null!;
        private NumericUpDown numSingleRecordNo = null!;
        private Label lblSingleFileNo = null!;
        private Label lblSingleRecordNo = null!;
        private Button btnSelectBmp = null!;
        private Label lblSelectedFile = null!;
        private NumericUpDown numStartFileNo = null!;
        private NumericUpDown numFileGap = null!;
        private Button btnAutoAssign = null!;
        private DataGridView dgvImages = null!;
        private Button btnUploadAll = null!;
        private Button btnUploadImage = null!;
        private Button btnReadImage = null!;
        private Button btnRemoveImage = null!;
        private Button btnSelectSingleBmp = null!;
        private Button btnSaveMbi = null!;
        private Button btnLoadMbi = null!;
        private ProgressBar progressBar = null!;
        private Label lblProgress = null!;
        private PictureBox picPreview = null!;

        // Animation tab
        private FlowLayoutPanel flpImageThumbnails = null!;
        private Button btnLoadImagesFromMemory = null!;
        private Button btnLoadImagesFromList = null!;
        private DataGridView dgvAnimation = null!;
        private Button btnRemoveStep = null!;
        private Button btnMoveUp = null!;
        private Button btnMoveDown = null!;
        private Button btnClearAnimation = null!;
        private Button btnSaveAnimation = null!;
        private Button btnLoadAnimation = null!;
        private NumericUpDown numStepImageFileNo = null!;
        private NumericUpDown numStepImageRecNo = null!;
        private Button btnAddShowImage = null!;
        private NumericUpDown numStepDelayMs = null!;
        private Button btnAddDelay = null!;
        private NumericUpDown numStepFlashCount = null!;
        private Button btnAddFlash = null!;
        private Button btnAddClearScreen = null!;
        private NumericUpDown numStepGotoIndex = null!;
        private Button btnAddGoto = null!;
        private Button btnUploadAnimation = null!;
        private Button btnReadAnimation = null!;
        private Button btnPreviewAnimation = null!;

        // Memory tab
        private Button btnScanMemory = null!;
        private Button btnDeleteSelected = null!;
        private Label lblMemoryStats = null!;
        private ProgressBar pgbMemoryUsage = null!;
        private DataGridView dgvMemory = null!;
        private PictureBox picMemoryPreview = null!;

        // SplitContainer controls (for setting proper SplitterDistance in Load event)
        private SplitContainer splitImageUpload = null!;
        private SplitContainer splitAnimationMain = null!;
        private SplitContainer splitAnimationSecondary = null!;
        private SplitContainer splitMemory = null!;
    }
}
