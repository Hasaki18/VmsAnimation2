using System.Drawing;
using VMS_Controller.Models;
using VMS_Controller.Services;
using VmsImageConverter = VMS_Controller.Services.ImageConverter;

namespace VMS_Controller
{
    public partial class MainForm : Form
    {
        private ModbusService modbusService;
        private AnimationBuilder animationBuilder;
        private List<ImageRecord> imageRecords = new List<ImageRecord>();
        private Dictionary<string, byte[]> animationImages = new Dictionary<string, byte[]>(); // Key: "FileNo_RecordNo", Value: MBI data
        private List<MemoryImageInfo> memoryImages = new List<MemoryImageInfo>(); // For FEATURE 3

        public MainForm()
        {
            InitializeComponent();
            modbusService = new ModbusService();
            modbusService.LogMessage += (s, msg) => LogMessage(msg);
            animationBuilder = new AnimationBuilder();
        }

        private void LogMessage(string message)
        {
            if (InvokeRequired)
            {
                Invoke(() => LogMessage(message));
                return;
            }

            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
            txtLog.ScrollToCaret();
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            // Now that the form has its final size, set proper SplitterDistance values
            try
            {
                // Image Upload tab: 60% for left panel (image list)
                if (splitImageUpload != null && splitImageUpload.Width > 100)
                {
                    splitImageUpload.SplitterDistance = splitImageUpload.Width * 60 / 100;
                }

                // Animation tab: 250px for left panel (image thumbnails)
                if (splitAnimationMain != null && splitAnimationMain.Width > 250)
                {
                    splitAnimationMain.SplitterDistance = 250;
                }

                // Animation tab secondary: 50% split between center and right panels
                if (splitAnimationSecondary != null && splitAnimationSecondary.Width > 100)
                {
                    splitAnimationSecondary.SplitterDistance = splitAnimationSecondary.Width / 2;
                }

                // Memory tab: 70% for left panel (memory list)
                if (splitMemory != null && splitMemory.Width > 100)
                {
                    splitMemory.SplitterDistance = splitMemory.Width * 70 / 100;
                }
            }
            catch (InvalidOperationException)
            {
                // Silently handle edge cases where SplitterDistance might still be invalid
                // This can happen if the form size is extremely small or unusual
            }
        }

        #region Connection Events

        private async void BtnConnect_Click(object? sender, EventArgs e)
        {
            try
            {
                string ip = txtIp.Text.Trim();
                if (!int.TryParse(txtPort.Text, out int port))
                {
                    MessageBox.Show("Geçersiz port numarası!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                btnConnect.Enabled = false;
                LogMessage($"Bağlanıyor: {ip}:{port}...");

                bool connected = await modbusService.ConnectAsync(ip, port);

                if (connected)
                {
                    lblStatus.Text = "● Bağlı";
                    lblStatus.ForeColor = Color.Green;
                    btnConnect.Enabled = false;
                    btnDisconnect.Enabled = true;
                    LogMessage("Bağlantı başarılı!");
                }
                else
                {
                    lblStatus.Text = "● Bağlı Değil";
                    lblStatus.ForeColor = Color.Red;
                    btnConnect.Enabled = true;
                    MessageBox.Show("Bağlantı başarısız!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                LogMessage($"Bağlantı hatası: {ex.Message}");
                MessageBox.Show($"Bağlantı hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnConnect.Enabled = true;
            }
        }

        private void BtnDisconnect_Click(object? sender, EventArgs e)
        {
            modbusService.Disconnect();
            lblStatus.Text = "● Bağlı Değil";
            lblStatus.ForeColor = Color.Red;
            btnConnect.Enabled = true;
            btnDisconnect.Enabled = false;
        }

        #endregion

        #region Device Settings Events

        private async void BtnReadEthernet_Click(object? sender, EventArgs e)
        {
            try
            {
                LogMessage("Ethernet ayarları okunuyor...");

                // Read IP (REG 0x39, 0x3A)
                var ipRegs = await modbusService.ReadHoldingRegistersAsync(VmsConstants.REG_ETH_IP_0_1, 2);
                byte[] ip = new byte[4];
                ip[0] = (byte)(ipRegs[0] >> 8);
                ip[1] = (byte)(ipRegs[0] & 0xFF);
                ip[2] = (byte)(ipRegs[1] >> 8);
                ip[3] = (byte)(ipRegs[1] & 0xFF);

                txtDeviceIp.Text = $"{ip[0]}.{ip[1]}.{ip[2]}.{ip[3]}";

                // Read Port (REG 0x3F)
                var portRegs = await modbusService.ReadHoldingRegistersAsync(VmsConstants.REG_ETH_TCP_PORT, 1);
                ushort port = portRegs[0];
                numDevicePort.Value = port;

                LogMessage($"Ethernet ayarları okundu: IP={txtDeviceIp.Text}, Port={port}");
            }
            catch (Exception ex)
            {
                LogMessage($"Okuma hatası: {ex.Message}");
                MessageBox.Show($"Okuma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnWriteEthernet_Click(object? sender, EventArgs e)
        {
            try
            {
                LogMessage("Ethernet ayarları yazılıyor...");

                // Parse and validate IP
                var ipParts = txtDeviceIp.Text.Split('.');
                if (ipParts.Length != 4)
                {
                    MessageBox.Show("Geçersiz IP adresi formatı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                byte[] ip = ipParts.Select(byte.Parse).ToArray();

                // Write IP
                ushort reg39 = (ushort)((ip[0] << 8) | ip[1]);
                ushort reg3A = (ushort)((ip[2] << 8) | ip[3]);
                await modbusService.WriteSingleRegisterAsync(VmsConstants.REG_ETH_IP_0_1, reg39);
                await modbusService.WriteSingleRegisterAsync(VmsConstants.REG_ETH_IP_2_3, reg3A);

                // Write Port
                ushort port = (ushort)numDevicePort.Value;
                await modbusService.WriteSingleRegisterAsync(VmsConstants.REG_ETH_TCP_PORT, port);

                LogMessage($"Ethernet ayarları yazıldı: IP={txtDeviceIp.Text}, Port={port}");
                MessageBox.Show("Ethernet ayarları başarıyla yazıldı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogMessage($"Yazma hatası: {ex.Message}");
                MessageBox.Show($"Yazma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnReadDimensions_Click(object? sender, EventArgs e)
        {
            try
            {
                LogMessage("Pano ebatları okunuyor...");

                var regs = await modbusService.ReadHoldingRegistersAsync(VmsConstants.REG_PIXEL_ROWS, 2);
                
                ushort rows = regs[0];
                ushort cols = regs[1];

                numRows.Value = rows;
                numCols.Value = cols;

                LogMessage($"Pano ebatları okundu: {rows}x{cols}");
            }
            catch (Exception ex)
            {
                LogMessage($"Okuma hatası: {ex.Message}");
                MessageBox.Show($"Okuma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnWriteDimensions_Click(object? sender, EventArgs e)
        {
            try
            {
                LogMessage("Pano ebatları yazılıyor...");

                ushort rows = (ushort)numRows.Value;
                ushort cols = (ushort)numCols.Value;

                await modbusService.WriteSingleRegisterAsync(VmsConstants.REG_PIXEL_ROWS, rows);
                await modbusService.WriteSingleRegisterAsync(VmsConstants.REG_PIXEL_COLS, cols);

                LogMessage($"Pano ebatları yazıldı: {rows}x{cols}");
                MessageBox.Show("Pano ebatları başarıyla yazıldı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogMessage($"Yazma hatası: {ex.Message}");
                MessageBox.Show($"Yazma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnReadWorkMode_Click(object? sender, EventArgs e)
        {
            try
            {
                LogMessage("Çalışma modu okunuyor...");

                var regs = await modbusService.ReadHoldingRegistersAsync(VmsConstants.REG_WORK_MODE, 1);
                byte mode = (byte)(regs[0] >> 8);

                if (mode == 0)
                    rbOffline.Checked = true;
                else
                    rbOnline.Checked = true;

                LogMessage($"Çalışma modu okundu: {(mode == 0 ? "Offline" : "Online")}");
            }
            catch (Exception ex)
            {
                LogMessage($"Okuma hatası: {ex.Message}");
                MessageBox.Show($"Okuma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnWriteWorkMode_Click(object? sender, EventArgs e)
        {
            try
            {
                LogMessage("Çalışma modu yazılıyor...");

                byte mode = rbOnline.Checked ? (byte)1 : (byte)0;
                ushort regValue = (ushort)(mode << 8);

                await modbusService.WriteSingleRegisterAsync(VmsConstants.REG_WORK_MODE, regValue);

                LogMessage($"Çalışma modu yazıldı: {(mode == 0 ? "Offline" : "Online")}");
                MessageBox.Show("Çalışma modu başarıyla yazıldı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogMessage($"Yazma hatası: {ex.Message}");
                MessageBox.Show($"Yazma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Image Upload Events

        private void BtnSelectBmp_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.bmp;*.png;*.jpg;*.jpeg|All Files|*.*";
            ofd.Title = "Resim Dosyaları Seç (Çoklu Seçim)";
            ofd.Multiselect = true;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                foreach (string filePath in ofd.FileNames)
                {
                    // Check if already added
                    if (imageRecords.Any(r => r.FilePath == filePath))
                        continue;

                    var record = new ImageRecord
                    {
                        Index = imageRecords.Count,
                        FilePath = filePath
                    };

                    imageRecords.Add(record);
                }

                lblSelectedFile.Text = $"{imageRecords.Count} resim seçildi";
                LogMessage($"{ofd.FileNames.Length} resim eklendi. Toplam: {imageRecords.Count}");
                
                RefreshImageGrid();
            }
        }

        private void BtnAutoAssign_Click(object? sender, EventArgs e)
        {
            if (imageRecords.Count == 0)
            {
                MessageBox.Show("Lütfen önce resim seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int panelRows = (int)numRows.Value;
            int panelCols = (int)numCols.Value;

            // Validate panel dimensions
            if (panelRows % 8 != 0 || panelCols % 16 != 0)
            {
                MessageBox.Show("Pano boyutları satır için 8'in, sütun için 16'nın katı olmalıdır!", 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int startFileNo = (int)numStartFileNo.Value;
            int fileGap = (int)numFileGap.Value;
            int currentFileNo = startFileNo;
            int currentRecordNo = 0;

            foreach (var record in imageRecords)
            {
                // Set starting position
                record.StartFileNo = currentFileNo;
                record.StartRecordNo = currentRecordNo;

                // Calculate allocation
                record.CalculateAllocation(panelRows, panelCols);

                // Validate
                record.Status = VmsConstants.IMAGE_STATUS_OK;
                record.ErrorMessage = "";

                if (!record.ValidateFileRange())
                {
                    // Status already set in ValidateFileRange
                }

                // Calculate next image's starting position
                // Next image starts at the record after this image ends
                if (fileGap > 0)
                {
                    // If there's a file gap, start at the beginning of the file after the gap
                    currentFileNo = record.EndFileNo + 1 + fileGap;
                    currentRecordNo = 0;
                }
                else
                {
                    // No gap: next image starts right after current image ends
                    // The next record is at EndRecordNo + 1
                    int nextRecordNo = record.EndRecordNo + 1;
                    
                    // Check if we need to move to the next file
                    if (nextRecordNo >= VmsConstants.RECORDS_PER_FILE)
                    {
                        currentFileNo = record.EndFileNo + 1;
                        currentRecordNo = 0;
                    }
                    else
                    {
                        currentFileNo = record.EndFileNo;
                        currentRecordNo = nextRecordNo;
                    }
                }
            }

            // Check for collisions
            DetectCollisions();

            RefreshImageGrid();

            LogMessage($"Otomatik atama tamamlandı. Başlangıç File No: {startFileNo}, Boşluk: {fileGap}");
        }

        private void DetectCollisions()
        {
            for (int i = 0; i < imageRecords.Count; i++)
            {
                for (int j = i + 1; j < imageRecords.Count; j++)
                {
                    if (imageRecords[i].OverlapsWith(imageRecords[j]))
                    {
                        imageRecords[i].Status = VmsConstants.IMAGE_STATUS_COLLISION;
                        imageRecords[j].Status = VmsConstants.IMAGE_STATUS_COLLISION;
                    }
                }
            }
        }

        private void RefreshImageGrid()
        {
            dgvImages.Rows.Clear();

            foreach (var record in imageRecords)
            {
                int rowIndex = dgvImages.Rows.Add();
                var row = dgvImages.Rows[rowIndex];
                
                row.Cells[0].Value = record.Index;
                row.Cells[1].Value = record.FileName;
                row.Cells[2].Value = record.ImageSize;
                row.Cells[3].Value = record.MbiSize;
                row.Cells[4].Value = record.StartFileNo;
                row.Cells[5].Value = record.StartRecordNo;
                row.Cells[6].Value = record.FileRange;
                row.Cells[7].Value = record.Status;

                // Color code status
                if (record.Status == VmsConstants.IMAGE_STATUS_COLLISION || record.Status == VmsConstants.IMAGE_STATUS_ERROR)
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                }
            }
        }

        private void DgvImages_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvImages.SelectedRows.Count == 0)
                return;

            int index = dgvImages.SelectedRows[0].Index;
            if (index < 0 || index >= imageRecords.Count)
                return;

            var record = imageRecords[index];

            // Show preview
            try
            {
                using var bmp = new Bitmap(record.FilePath);
                picPreview.Image = new Bitmap(bmp);
            }
            catch (Exception ex)
            {
                LogMessage($"Önizleme hatası: {ex.Message}");
            }
        }

        #region Single Image Upload Events (BUG 2)

        private string? singleImagePath;
        private int lastUsedFileNo = -1;

        private void BtnSingleSelectImage_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.bmp;*.png;*.jpg;*.jpeg;*.mbi|All Files|*.*";
            ofd.Title = "Tekli Resim Seç";
            ofd.Multiselect = false;

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            singleImagePath = ofd.FileName;
            lblSingleFileName.Text = Path.GetFileName(singleImagePath);
            lblSingleFileName.ForeColor = System.Drawing.Color.Black;

            // Load and show preview
            try
            {
                using var bmp = new Bitmap(singleImagePath);
                picSinglePreview.Image = new Bitmap(bmp);
                btnSingleUpload.Enabled = true;
                btnSaveSingleMbi.Enabled = true;
                LogMessage($"Tekli resim seçildi: {Path.GetFileName(singleImagePath)}");
            }
            catch (Exception ex)
            {
                LogMessage($"Resim yükleme hatası: {ex.Message}");
                MessageBox.Show($"Resim yüklenemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnSingleScanMemory_Click(object? sender, EventArgs e)
        {
            if (!modbusService.IsConnected)
            {
                MessageBox.Show("Lütfen önce cihaza bağlanın!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                LogMessage("Hafıza taranıyor (File 16-4015)...");
                lastUsedFileNo = -1;
                
                for (int fileNo = VmsConstants.FILE_IMAGE_START; fileNo <= VmsConstants.FILE_IMAGE_END; fileNo++)
                {
                    try
                    {
                        // Read first 32 bytes (16 records) to check for SIGNA header
                        var headerData = await modbusService.ReadFileRecordAsync((ushort)fileNo, 0, 16);
                        var headerBytes = Services.ImageConverter.RecordsToBytes(headerData, 32);
                        
                        // Check for SIGNA header
                        if (headerBytes.Length >= 5 && 
                            headerBytes[0] == (byte)'S' && 
                            headerBytes[1] == (byte)'I' && 
                            headerBytes[2] == (byte)'G' && 
                            headerBytes[3] == (byte)'N' && 
                            headerBytes[4] == (byte)'A')
                        {
                            lastUsedFileNo = fileNo;
                        }
                    }
                    catch
                    {
                        // File read error, assume empty
                    }
                }

                if (lastUsedFileNo >= 0)
                {
                    // Calculate next available position
                    int nextFileNo = lastUsedFileNo + 1;
                    int nextRecordNo = VmsConstants.MIN_RECORD_NO;
                    
                    // Set the NumericUpDown controls to next available position
                    numSingleFileNo.Value = Math.Min(nextFileNo, VmsConstants.MAX_IMAGE_FILE_NO);
                    numSingleRecordNo.Value = nextRecordNo;
                    
                    lblSingleImageInfo.Text = $"Son kayıtlı resim: File {lastUsedFileNo}, Sonraki boş: File {nextFileNo}, Rec {nextRecordNo}";
                    lblSingleImageInfo.ForeColor = System.Drawing.Color.Green;
                    LogMessage($"Hafıza taraması tamamlandı. Son: File {lastUsedFileNo}, Sonraki: File {nextFileNo}, Rec {nextRecordNo}");
                }
                else
                {
                    // No images found, set to default
                    numSingleFileNo.Value = VmsConstants.MIN_IMAGE_FILE_NO;
                    numSingleRecordNo.Value = VmsConstants.MIN_RECORD_NO;
                    
                    lblSingleImageInfo.Text = "Hafıza boş (hiç resim yok) - Başlangıç: File 16, Rec 0";
                    lblSingleImageInfo.ForeColor = System.Drawing.Color.Blue;
                    LogMessage("Hafıza taraması tamamlandı. Hafıza boş. Başlangıç: File 16, Rec 0");
                }
            }
            catch (Exception ex)
            {
                LogMessage($"Hafıza tarama hatası: {ex.Message}");
                MessageBox.Show($"Hafıza taranırken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnSingleUpload_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(singleImagePath))
            {
                MessageBox.Show("Lütfen önce resim seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!modbusService.IsConnected)
            {
                MessageBox.Show("Lütfen önce cihaza bağlanın!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Read File No and Record No from NumericUpDown controls
                int targetFileNo = (int)numSingleFileNo.Value;
                int targetRecordNo = (int)numSingleRecordNo.Value;

                // Validate range
                if (targetFileNo < VmsConstants.MIN_IMAGE_FILE_NO || targetFileNo > VmsConstants.MAX_IMAGE_FILE_NO)
                {
                    MessageBox.Show($"File No geçersiz! Geçerli aralık: {VmsConstants.MIN_IMAGE_FILE_NO}-{VmsConstants.MAX_IMAGE_FILE_NO}", 
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (targetRecordNo < VmsConstants.MIN_RECORD_NO || targetRecordNo > VmsConstants.MAX_RECORD_NO)
                {
                    MessageBox.Show($"Record No geçersiz! Geçerli aralık: {VmsConstants.MIN_RECORD_NO}-{VmsConstants.MAX_RECORD_NO}", 
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Load image
                using var bmp = new Bitmap(singleImagePath);
                int panelRows = (int)numRows.Value;
                int panelCols = (int)numCols.Value;

                // Convert to MBI
                var mbiData = MbiConverter.BitmapToMbi(bmp, panelRows, panelCols);
                int imageSize = mbiData.Length;
                int fileCount = (int)Math.Ceiling((double)imageSize / VmsConstants.SECTOR_SIZE);

                // Calculate end file number
                int endFileNo = targetFileNo + fileCount - 1;

                if (endFileNo > VmsConstants.MAX_IMAGE_FILE_NO)
                {
                    MessageBox.Show($"Hafıza dolu! Resim için {fileCount} dosya gerekiyor ama yer yok.\n" +
                        $"Başlangıç: File {targetFileNo}, Bitiş: File {endFileNo} (Max: {VmsConstants.MAX_IMAGE_FILE_NO})", 
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var result = MessageBox.Show(
                    $"Bu resim File {targetFileNo}-{endFileNo}, Record {targetRecordNo}'e yüklenecek.\n" +
                    $"Resim boyutu: {panelRows}×{panelCols}\n" +
                    $"MBI boyutu: {imageSize} byte\n" +
                    $"Dosya sayısı: {fileCount}\n\n" +
                    $"Onaylıyor musunuz?",
                    "Onay",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                btnSingleUpload.Enabled = false;

                // Delete target files first
                LogMessage($"Hedef dosyalar siliniyor: File {targetFileNo}-{endFileNo}...");
                for (int fileNo = targetFileNo; fileNo <= endFileNo; fileNo++)
                {
                    await modbusService.EraseFileAsync((ushort)fileNo);
                    await Task.Delay(100);
                }

                // Upload MBI data
                LogMessage($"Resim yükleniyor: File {targetFileNo}-{endFileNo}, Record {targetRecordNo}...");
                var records = Services.ImageConverter.BytesToRecords(mbiData);
                await modbusService.WriteFileRecordAsync((ushort)targetFileNo, (ushort)targetRecordNo, records);

                LogMessage($"✓ Resim başarıyla File {targetFileNo}-{endFileNo}, Record {targetRecordNo}'e yüklendi!");
                MessageBox.Show($"Resim başarıyla yüklendi!\nFile: {targetFileNo}-{endFileNo}\nRecord: {targetRecordNo}", 
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Update last used file (for backward compatibility)
                lastUsedFileNo = endFileNo;
                lblSingleImageInfo.Text = $"Son yüklenen: File {targetFileNo}-{endFileNo}, Rec {targetRecordNo}";
                lblSingleImageInfo.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                LogMessage($"✗ Yükleme hatası: {ex.Message}");
                MessageBox.Show($"Resim yüklenirken hata oluştu:\n{ex.Message}", 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSingleUpload.Enabled = true;
            }
        }

        private void BtnSaveSingleMbi_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(singleImagePath))
            {
                MessageBox.Show("Lütfen önce resim seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Load bitmap
                using var bmp = new Bitmap(singleImagePath);
                int panelRows = (int)numRows.Value;
                int panelCols = (int)numCols.Value;

                // Convert to MBI
                var mbiData = MbiConverter.BitmapToMbi(bmp, panelRows, panelCols);

                // Save dialog
                using var sfd = new SaveFileDialog();
                sfd.Filter = "MBI Files|*.mbi|All Files|*.*";
                sfd.Title = "MBI Dosyası Olarak Kaydet";
                sfd.FileName = Path.GetFileNameWithoutExtension(singleImagePath) + ".mbi";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(sfd.FileName, mbiData);
                    LogMessage($"✓ MBI dosyası kaydedildi: {sfd.FileName}");
                    MessageBox.Show($"MBI dosyası başarıyla kaydedildi:\n{sfd.FileName}", 
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                LogMessage($"✗ MBI kaydetme hatası: {ex.Message}");
                MessageBox.Show($"MBI dosyası kaydedilirken hata oluştu:\n{ex.Message}", 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        private void BtnRemoveImage_Click(object? sender, EventArgs e)
        {
            if (dgvImages.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek resmi seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = dgvImages.SelectedRows[0].Index;
            if (index >= 0 && index < imageRecords.Count)
            {
                imageRecords.RemoveAt(index);
                
                // Reindex
                for (int i = 0; i < imageRecords.Count; i++)
                    imageRecords[i].Index = i;

                RefreshImageGrid();
                lblSelectedFile.Text = $"{imageRecords.Count} resim seçildi";
                LogMessage($"Resim listeden silindi. Kalan: {imageRecords.Count}");
            }
        }

        private async void BtnSelectSingleBmp_Click(object? sender, EventArgs e)
        {
            // FEATURE 1: Single image sending
            if (modbusService == null)
            {
                MessageBox.Show("Lütfen önce cihaza bağlanın!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.bmp;*.png;*.jpg;*.jpeg|All Files|*.*";
            ofd.Title = "Tekli Resim Seç";
            ofd.Multiselect = false;

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                LogMessage("Hafıza taranıyor...");
                // Scan memory to find used file ranges
                ushort nextAvailableFileNo = 16; // Start searching from file 16
                for (int fileNo = 16; fileNo <= 4015; fileNo++)
                {
                    try
                    {
                        // Read first 32 bytes to check for SIGNA header
                        var headerData = await modbusService.ReadFileRecordAsync((ushort)fileNo, 0, 16); // 16 records = 32 bytes
                        var headerBytes = Services.ImageConverter.RecordsToBytes(headerData, 32);
                        
                        // Check for SIGNA header
                        if (TryParseSignaHeader(headerBytes, out _, out _, out _))
                        {
                            nextAvailableFileNo = (ushort)(fileNo + 1);
                        }
                    }
                    catch
                    {
                        // File read error, skip
                    }
                }

                int targetFileNo = nextAvailableFileNo;
                if (targetFileNo > 4015)
                {
                    MessageBox.Show("Hafıza dolu! Yeni resim eklenemez.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var result = MessageBox.Show(
                    $"Bu resim File No {targetFileNo}'e yüklenecek. Onaylıyor musunuz?",
                    "Onay",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                // Load and convert image
                var bitmap = new Bitmap(ofd.FileName);
                int panelRows = (int)numRows.Value;
                int panelCols = (int)numCols.Value;

                var mbiData = MbiConverter.BitmapToMbi(bitmap, panelRows, panelCols);
                
                // Upload to device
                LogMessage($"Resim {targetFileNo} numaralı dosyaya yükleniyor...");
                await modbusService.WriteFileRecordAsync((ushort)targetFileNo, 0, Services.ImageConverter.BytesToRecords(mbiData));
                
                LogMessage($"✓ Resim başarıyla File {targetFileNo}'e yüklendi!");
                MessageBox.Show($"Resim başarıyla File {targetFileNo}'e yüklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogMessage($"✗ Hata: {ex.Message}");
                MessageBox.Show($"Resim yüklenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSaveMbi_Click(object? sender, EventArgs e)
        {
            // FEATURE 2: Save as MBI file
            if (dgvImages.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen MBI olarak kaydedilecek resmi seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = dgvImages.SelectedRows[0].Index;
            if (index < 0 || index >= imageRecords.Count)
                return;

            var record = imageRecords[index];
            
            try
            {
                // Load bitmap
                var bitmap = new Bitmap(record.FilePath);
                int panelRows = (int)numRows.Value;
                int panelCols = (int)numCols.Value;

                // Convert to MBI
                var mbiData = MbiConverter.BitmapToMbi(bitmap, panelRows, panelCols);

                // Save dialog
                using var sfd = new SaveFileDialog();
                sfd.Filter = "MBI Files|*.mbi|All Files|*.*";
                sfd.Title = "MBI Dosyası Olarak Kaydet";
                sfd.FileName = Path.GetFileNameWithoutExtension(record.FilePath) + ".mbi";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(sfd.FileName, mbiData);
                    LogMessage($"✓ MBI dosyası kaydedildi: {sfd.FileName}");
                    MessageBox.Show($"MBI dosyası başarıyla kaydedildi:\n{sfd.FileName}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                LogMessage($"✗ MBI kaydetme hatası: {ex.Message}");
                MessageBox.Show($"MBI dosyası kaydedilirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLoadMbi_Click(object? sender, EventArgs e)
        {
            // FEATURE 2: Load MBI file
            using var ofd = new OpenFileDialog();
            ofd.Filter = "MBI Files|*.mbi|All Files|*.*";
            ofd.Title = "MBI Dosyası Aç";
            ofd.Multiselect = false;

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                // Read MBI file
                var mbiData = File.ReadAllBytes(ofd.FileName);
                
                // Convert to bitmap for preview
                var bitmap = MbiConverter.MbiToBitmap(mbiData);
                
                // Show preview
                picPreview.Image?.Dispose();
                picPreview.Image = bitmap;
                
                LogMessage($"✓ MBI dosyası yüklendi: {ofd.FileName}");
                MessageBox.Show($"MBI dosyası başarıyla yüklendi ve önizleniyor.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogMessage($"✗ MBI yükleme hatası: {ex.Message}");
                MessageBox.Show($"MBI dosyası yüklenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnUploadAll_Click(object? sender, EventArgs e)
        {
            if (imageRecords.Count == 0)
            {
                MessageBox.Show("Lütfen önce resim seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check for errors or collisions
            if (imageRecords.Any(r => r.Status == VmsConstants.IMAGE_STATUS_ERROR || r.Status == VmsConstants.IMAGE_STATUS_COLLISION))
            {
                var result = MessageBox.Show(
                    "Listede hatalı veya çakışan resimler var. Devam etmek istiyor musunuz?\nSadece 'OK' durumundaki resimler yüklenecek.",
                    "Uyarı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;
            }

            var validRecords = imageRecords.Where(r => r.Status == VmsConstants.IMAGE_STATUS_OK).ToList();
            if (validRecords.Count == 0)
            {
                MessageBox.Show("Yüklenecek geçerli resim bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnUploadAll.Enabled = false;
            btnUploadImage.Enabled = false;

            try
            {
                LogMessage($"Toplam {validRecords.Count} resim yüklenecek...");
                
                for (int i = 0; i < validRecords.Count; i++)
                {
                    var record = validRecords[i];
                    int progress = (i * 100) / validRecords.Count;
                    progressBar.Value = progress;
                    lblProgress.Text = $"{i + 1}/{validRecords.Count}";

                    await UploadSingleImage(record);
                }

                progressBar.Value = 100;
                lblProgress.Text = "Tamamlandı!";
                LogMessage($"Tüm resimler başarıyla yüklendi!");
                MessageBox.Show($"{validRecords.Count} resim başarıyla yüklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogMessage($"Yükleme hatası: {ex.Message}");
                MessageBox.Show($"Yükleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnUploadAll.Enabled = true;
                btnUploadImage.Enabled = true;
            }
        }

        private async void BtnUploadImage_Click(object? sender, EventArgs e)
        {
            if (dgvImages.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen yüklenecek resmi seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = dgvImages.SelectedRows[0].Index;
            if (index < 0 || index >= imageRecords.Count)
                return;

            var record = imageRecords[index];

            if (record.Status != VmsConstants.IMAGE_STATUS_OK)
            {
                MessageBox.Show($"Bu resim yüklenemez. Durum: {record.Status}\n{record.ErrorMessage}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnUploadImage.Enabled = false;

            try
            {
                progressBar.Value = 0;
                lblProgress.Text = "Yükleniyor...";

                await UploadSingleImage(record);

                progressBar.Value = 100;
                lblProgress.Text = "Tamamlandı!";
                MessageBox.Show("Resim başarıyla yüklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogMessage($"Yükleme hatası: {ex.Message}");
                MessageBox.Show($"Yükleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblProgress.Text = "Hata!";
            }
            finally
            {
                btnUploadImage.Enabled = true;
            }
        }

        private async Task UploadSingleImage(ImageRecord record)
        {
            LogMessage($"Yükleniyor: {record.FileName} -> File {record.StartFileNo}, Rec {record.StartRecordNo}");

            // Load and convert to MBI format
            using var bmp = new Bitmap(record.FilePath);
            byte[] mbiData = MbiConverter.BitmapToMbi(bmp, record.ImageRows, record.ImageCols);
            ushort[] records = MbiConverter.BytesToRecords(mbiData);

            LogMessage($"MBI dönüştürüldü: {mbiData.Length} byte, {records.Length} kayıt");

            // Erase all files in the range
            for (int fileNo = record.StartFileNo; fileNo <= record.EndFileNo; fileNo++)
            {
                LogMessage($"Dosya siliniyor: {fileNo}");
                await modbusService.EraseFileAsync((ushort)fileNo);
                await Task.Delay(100);
            }

            // Write records
            await modbusService.WriteFileRecordAsync(
                (ushort)record.StartFileNo, 
                (ushort)record.StartRecordNo, 
                records);

            LogMessage($"Resim yüklendi: {record.FileName}");
        }

        private async void BtnReadImage_Click(object? sender, EventArgs e)
        {
            if (dgvImages.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen okunacak resmi seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = dgvImages.SelectedRows[0].Index;
            if (index < 0 || index >= imageRecords.Count)
                return;

            var record = imageRecords[index];

            btnReadImage.Enabled = false;

            try
            {
                progressBar.Value = 0;
                lblProgress.Text = "Okunuyor...";

                LogMessage($"Resim okunuyor: File={record.StartFileNo}, Record={record.StartRecordNo}");

                // Calculate required records
                int recordCount = (record.MbiSizeBytes + 1) / 2;
                LogMessage($"Okunacak kayıt sayısı: {recordCount}");

                progressBar.Value = 20;

                // Read records
                ushort[] records = await modbusService.ReadFileRecordAsync(
                    (ushort)record.StartFileNo, 
                    (ushort)record.StartRecordNo, 
                    (ushort)recordCount);
                
                progressBar.Value = 60;

                // Convert to bitmap
                byte[] mbiData = MbiConverter.RecordsToBytes(records, record.MbiSizeBytes);
                using var bitmap = MbiConverter.MbiToBitmap(mbiData);
                picPreview.Image = new Bitmap(bitmap);

                progressBar.Value = 100;
                lblProgress.Text = "Tamamlandı!";
                LogMessage($"Resim başarıyla okundu ve gösterildi!");
            }
            catch (Exception ex)
            {
                LogMessage($"Okuma hatası: {ex.Message}");
                MessageBox.Show($"Okuma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblProgress.Text = "Hata!";
            }
            finally
            {
                btnReadImage.Enabled = true;
            }
        }

        #endregion

        #region Animation Events

        private void RefreshAnimationGrid()
        {
            dgvAnimation.Rows.Clear();
            
            for (int i = 0; i < animationBuilder.Steps.Count; i++)
            {
                var step = animationBuilder.Steps[i];
                dgvAnimation.Rows.Add(
                    i,
                    step.GetTypeName(),
                    step.GetParametersString()
                );
            }
        }

        private void BtnAddShowImage_Click(object? sender, EventArgs e)
        {
            try
            {
                var step = new AnimationStep
                {
                    StepType = VmsConstants.STEP_TYPE_SHOW_IMAGE,
                    FileNo = (ushort)numStepImageFileNo.Value,
                    RecordNo = (ushort)numStepImageRecNo.Value
                };

                animationBuilder.AddStep(step);
                RefreshAnimationGrid();
                LogMessage($"Animasyon adımı eklendi: {step.GetTypeName()} - {step.GetParametersString()}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddDelay_Click(object? sender, EventArgs e)
        {
            try
            {
                var step = new AnimationStep
                {
                    StepType = VmsConstants.STEP_TYPE_DELAY,
                    DelayMs = (uint)numStepDelayMs.Value
                };

                animationBuilder.AddStep(step);
                RefreshAnimationGrid();
                LogMessage($"Animasyon adımı eklendi: {step.GetTypeName()} - {step.GetParametersString()}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddFlash_Click(object? sender, EventArgs e)
        {
            try
            {
                var step = new AnimationStep
                {
                    StepType = VmsConstants.STEP_TYPE_FLASH,
                    FlashCount = (ushort)numStepFlashCount.Value
                };

                animationBuilder.AddStep(step);
                RefreshAnimationGrid();
                LogMessage($"Animasyon adımı eklendi: {step.GetTypeName()} - {step.GetParametersString()}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddClearScreen_Click(object? sender, EventArgs e)
        {
            try
            {
                var step = new AnimationStep
                {
                    StepType = VmsConstants.STEP_TYPE_CLEAR_SCREEN
                };

                animationBuilder.AddStep(step);
                RefreshAnimationGrid();
                LogMessage($"Animasyon adımı eklendi: {step.GetTypeName()}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddGoto_Click(object? sender, EventArgs e)
        {
            try
            {
                var step = new AnimationStep
                {
                    StepType = VmsConstants.STEP_TYPE_GOTO,
                    GotoIndex = (ushort)numStepGotoIndex.Value
                };

                animationBuilder.AddStep(step);
                RefreshAnimationGrid();
                LogMessage($"Animasyon adımı eklendi: {step.GetTypeName()} - {step.GetParametersString()}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRemoveStep_Click(object? sender, EventArgs e)
        {
            if (dgvAnimation.SelectedRows.Count > 0)
            {
                int index = dgvAnimation.SelectedRows[0].Index;
                animationBuilder.RemoveStep(index);
                RefreshAnimationGrid();
                LogMessage($"Animasyon adımı silindi: İndeks {index}");
            }
        }

        private void BtnMoveUp_Click(object? sender, EventArgs e)
        {
            if (dgvAnimation.SelectedRows.Count > 0)
            {
                int index = dgvAnimation.SelectedRows[0].Index;
                animationBuilder.MoveStepUp(index);
                RefreshAnimationGrid();
                if (index > 0)
                    dgvAnimation.Rows[index - 1].Selected = true;
            }
        }

        private void BtnMoveDown_Click(object? sender, EventArgs e)
        {
            if (dgvAnimation.SelectedRows.Count > 0)
            {
                int index = dgvAnimation.SelectedRows[0].Index;
                animationBuilder.MoveStepDown(index);
                RefreshAnimationGrid();
                if (index < dgvAnimation.Rows.Count - 1)
                    dgvAnimation.Rows[index + 1].Selected = true;
            }
        }

        private void BtnClearAnimation_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show("Tüm animasyon adımları silinecek. Emin misiniz?", 
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                animationBuilder.Clear();
                RefreshAnimationGrid();
                LogMessage("Tüm animasyon adımları temizlendi");
            }
        }

        private async void BtnUploadAnimation_Click(object sender, EventArgs e)
        {
            if (!modbusService.IsConnected) return;

            try
            {
                LogMessage("Animasyon yükleniyor...");

                // 1. Dosya 3'ü sil (Zaten yapıyorsunuz ama emin olalım)
                await modbusService.EraseFileAsync(VmsConstants.FILE_ANIMATION);

                // 2. TAM 4096 BYTE VERİ HAZIRLA (Padding ile)
                // Sadece steps.Count kadar değil, dosyanın tamamını kapsayacak şekilde buffer oluşturulmalı.
                byte[] fullAnimationData = new byte[VmsConstants.MAX_ANIMATION_SIZE]; // 4096 byte (512 * 8)

                // Boş yerleri 0x00 ile doldur (C# dizileri zaten 0 başlatılır ama garanti olsun)
                Array.Clear(fullAnimationData, 0, fullAnimationData.Length);

                // Adımları buffer'a kopyala
                byte[] activeStepsData = animationBuilder.Serialize(); // Bu sadece dolu adımları döndürür
                Array.Copy(activeStepsData, 0, fullAnimationData, 0, activeStepsData.Length);

                // 3. Modbus Uyumlu Record Dizisine Çevir
                ushort[] records = VmsImageConverter.BytesToRecords(fullAnimationData);

                // 4. Hepsini yaz (File 3, Record 0'dan başlayarak)
                await modbusService.WriteFileRecordAsync(VmsConstants.FILE_ANIMATION, 0, records);

                LogMessage("Animasyon başarıyla yüklendi ve eski kayıtlar temizlendi.");
                MessageBox.Show("Animasyon yüklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogMessage($"Hata: {ex.Message}");
            }
        }

        private async void BtnReadAnimation_Click(object? sender, EventArgs e)
        {
            try
            {
                btnReadAnimation.Enabled = false;
                LogMessage("Animasyon okunuyor...");

                // Read max possible animation size
                int maxRecords = VmsConstants.MAX_ANIMATION_SIZE / 2;
                ushort[] records = await modbusService.ReadFileRecordAsync(VmsConstants.FILE_ANIMATION, 0, (ushort)maxRecords);

                // Deserialize
                animationBuilder.FromRecords(records, VmsConstants.MAX_ANIMATION_SIZE);
                RefreshAnimationGrid();

                LogMessage($"Animasyon okundu: {animationBuilder.Steps.Count} adım");
                MessageBox.Show($"Animasyon başarıyla okundu!\n{animationBuilder.Steps.Count} adım yüklendi.", 
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogMessage($"Okuma hatası: {ex.Message}");
                MessageBox.Show($"Okuma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnReadAnimation.Enabled = true;
            }
        }

        private void BtnSaveAnimation_Click(object? sender, EventArgs e)
        {
            try
            {
                if (animationBuilder.Steps.Count == 0)
                {
                    MessageBox.Show("Animasyon adımı yok!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var sfd = new SaveFileDialog();
                sfd.Filter = "VMS Animasyon|*.vmsanim|Tüm Dosyalar|*.*";
                sfd.Title = "Animasyonu Kaydet";
                sfd.DefaultExt = "vmsanim";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    int panelRows = (int)numRows.Value;
                    int panelCols = (int)numCols.Value;
                    animationBuilder.SaveToFile(sfd.FileName, panelRows, panelCols);
                    LogMessage($"Animasyon kaydedildi: {sfd.FileName}");
                    MessageBox.Show($"Animasyon başarıyla kaydedildi!\n{sfd.FileName}", 
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                LogMessage($"Kaydetme hatası: {ex.Message}");
                MessageBox.Show($"Kaydetme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLoadAnimation_Click(object? sender, EventArgs e)
        {
            try
            {
                using var ofd = new OpenFileDialog();
                ofd.Filter = "VMS Animasyon|*.vmsanim|Tüm Dosyalar|*.*";
                ofd.Title = "Animasyon Yükle";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    var project = animationBuilder.LoadFromFile(ofd.FileName);
                    
                    // Update panel dimensions if needed
                    if (project.PanelRows != numRows.Value || project.PanelCols != numCols.Value)
                    {
                        var result = MessageBox.Show(
                            $"Animasyon pano boyutu ({project.PanelRows}×{project.PanelCols}) mevcut boyuttan ({numRows.Value}×{numCols.Value}) farklı.\n" +
                            "Pano boyutunu animasyon dosyasındaki ile güncellemek ister misiniz?",
                            "Pano Boyutu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            numRows.Value = project.PanelRows;
                            numCols.Value = project.PanelCols;
                        }
                    }

                    RefreshAnimationGrid();
                    LogMessage($"Animasyon yüklendi: {ofd.FileName} ({animationBuilder.Steps.Count} adım)");
                    MessageBox.Show($"Animasyon başarıyla yüklendi!\n{animationBuilder.Steps.Count} adım yüklendi.", 
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                LogMessage($"Yükleme hatası: {ex.Message}");
                MessageBox.Show($"Yükleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnLoadImagesFromMemory_Click(object? sender, EventArgs e)
        {
            if (modbusService == null || !modbusService.IsConnected)
            {
                MessageBox.Show("Lütfen önce cihaza bağlanın!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLoadImagesFromMemory.Enabled = false;
            btnLoadImagesFromList.Enabled = false;

            Form? progressForm = null;
            try
            {
                // Clear existing images
                animationImages.Clear();
                flpImageThumbnails.Controls.Clear();

                LogMessage("Hafızadan resimler okunuyor...");
                
                int totalFiles = 4000; // Files 16-4015 (inclusive: 4015 - 16 + 1 = 4000)
                int iterationCount = 0;
                int foundImages = 0;
                int failedReads = 0;

                // Create a simple progress form
                progressForm = new Form();
                progressForm.Text = "Hafıza Taranıyor...";
                progressForm.Size = new System.Drawing.Size(400, 150);
                progressForm.StartPosition = FormStartPosition.CenterParent;
                progressForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                progressForm.MaximizeBox = false;
                progressForm.MinimizeBox = false;

                var lblStatus = new Label();
                lblStatus.Text = "Başlatılıyor...";
                lblStatus.Location = new System.Drawing.Point(20, 20);
                lblStatus.Size = new System.Drawing.Size(360, 20);
                lblStatus.AutoSize = false;

                var progressBar = new ProgressBar();
                progressBar.Location = new System.Drawing.Point(20, 50);
                progressBar.Size = new System.Drawing.Size(360, 23);
                progressBar.Maximum = totalFiles;
                progressBar.Value = 0;

                var btnCancel = new Button();
                btnCancel.Text = "İptal";
                btnCancel.Location = new System.Drawing.Point(150, 80);
                btnCancel.Size = new System.Drawing.Size(100, 30);
                bool cancelled = false;
                btnCancel.Click += (s, args) => { cancelled = true; progressForm.Close(); };

                progressForm.Controls.AddRange(new Control[] { lblStatus, progressBar, btnCancel });
                progressForm.Show();
                Application.DoEvents();

                for (int fileNo = 16; fileNo <= 4015; fileNo++)
                {
                    if (cancelled) break;

                    iterationCount++;
                    try
                    {
                        // Read first 32 bytes to check for SIGNA header
                        var headerData = await modbusService.ReadFileRecordAsync((ushort)fileNo, 0, 16); // 16 records = 32 bytes
                        var headerBytes = Services.ImageConverter.RecordsToBytes(headerData, 32);

                        // Check for SIGNA header and parse
                        if (TryParseSignaHeader(headerBytes, out int rows, out int cols, out int mbiSize))
                        {
                            // Read full MBI data
                            int recordsToRead = (mbiSize + 1) / 2; // Round up, 2 bytes per record
                            var mbiRecords = await modbusService.ReadFileRecordAsync((ushort)fileNo, 0, (ushort)recordsToRead);
                            var mbiData = Services.ImageConverter.RecordsToBytes(mbiRecords, mbiSize);

                            // Store MBI data in animationImages dictionary
                            string key = $"{fileNo}_0"; // RecordNo is always 0 for file-based storage
                            animationImages[key] = mbiData;

                            // Create thumbnail control
                            string displayName = $"File {fileNo} ({rows}×{cols})";
                            AddImageThumbnail(fileNo, 0, mbiData, displayName);

                            foundImages++;
                            LogMessage($"✓ Resim bulundu: File {fileNo} ({rows}×{cols}, {mbiSize} bytes)");

                            // Calculate sector count and skip occupied files
                            // Each image occupies sectorCount consecutive file numbers starting at fileNo
                            // We need to skip to the file after the last occupied file
                            int sectorCount = (mbiSize + 4095) / 4096; // Round up
                            // The for loop will increment fileNo by 1, so we need to add (sectorCount - 1) more
                            fileNo += sectorCount - 1;
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log file read errors for debugging
                        failedReads++;
                        // Only log every 100th failure to avoid spam
                        if (failedReads % 100 == 1)
                        {
                            LogMessage($"Dosya okuma hatası (File {fileNo}): {ex.Message}");
                        }
                    }

                    if (iterationCount % 50 == 0 || fileNo >= 4015)
                    {
                        progressBar.Value = Math.Min(iterationCount, totalFiles);
                        lblStatus.Text = $"Taranan: {iterationCount}/{totalFiles} dosya - Bulunan: {foundImages} resim";
                        Application.DoEvents();
                    }
                }

                if (foundImages > 0)
                {
                    LogMessage($"✓ Hafızadan {foundImages} resim başarıyla yüklendi! ({failedReads} okuma hatası)");
                    MessageBox.Show($"{foundImages} resim başarıyla yüklendi!", 
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    LogMessage($"Hafızada kayıtlı resim bulunamadı. ({failedReads} okuma hatası)");
                    MessageBox.Show("Hafızada kayıtlı resim bulunamadı.", 
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                LogMessage($"✗ Hafızadan resim okuma hatası: {ex.Message}");
                MessageBox.Show($"Hafızadan resim okuma hatası:\n{ex.Message}", 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Properly dispose the progress form
                progressForm?.Close();
                progressForm?.Dispose();
                
                btnLoadImagesFromMemory.Enabled = true;
                btnLoadImagesFromList.Enabled = true;
            }
        }

        private void BtnLoadImagesFromList_Click(object? sender, EventArgs e)
        {
            try
            {
                if (imageRecords.Count == 0)
                {
                    MessageBox.Show("Resim listesi boş! Önce Tab 2'de resim ekleyin.", 
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Clear existing images
                animationImages.Clear();
                flpImageThumbnails.Controls.Clear();

                int panelRows = (int)numRows.Value;
                int panelCols = (int)numCols.Value;

                foreach (var record in imageRecords)
                {
                    try
                    {
                        // Load image and convert to MBI
                        using var bitmap = new Bitmap(record.FilePath);
                        byte[] mbiData;
                        try
                        {
                            mbiData = MbiConverter.BitmapToMbi(bitmap, panelRows, panelCols);
                        }
                        catch (Exception convEx)
                        {
                            LogMessage($"MBI conversion error ({record.FileName}): {convEx.Message}");
                            continue;
                        }
                        
                        // Store MBI data
                        string key = $"{record.StartFileNo}_{record.StartRecordNo}";
                        animationImages[key] = mbiData;

                        // Create thumbnail control
                        AddImageThumbnail(record.StartFileNo, record.StartRecordNo, mbiData, record.FileName);
                    }
                    catch (Exception ex)
                    {
                        LogMessage($"Resim yükleme hatası ({record.FileName}): {ex.Message}");
                    }
                }

                LogMessage($"{animationImages.Count} resim yüklendi");
                MessageBox.Show($"{animationImages.Count} resim başarıyla yüklendi!", 
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogMessage($"Hata: {ex.Message}");
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddImageThumbnail(int fileNo, int recordNo, byte[] mbiData, string fileName)
        {
            // Create panel for thumbnail
            var pnlThumb = new Panel();
            pnlThumb.Size = new System.Drawing.Size(220, 100);
            pnlThumb.BorderStyle = BorderStyle.FixedSingle;
            pnlThumb.Margin = new Padding(5);
            pnlThumb.Cursor = Cursors.Hand;
            pnlThumb.Tag = null; // Will store bitmap for disposal

            // Create thumbnail image
            var picThumb = new PictureBox();
            picThumb.Location = new System.Drawing.Point(5, 5);
            picThumb.Size = new System.Drawing.Size(80, 60);
            picThumb.SizeMode = PictureBoxSizeMode.Zoom;
            picThumb.BorderStyle = BorderStyle.FixedSingle;
            
            try
            {
                var bitmap = MbiConverter.MbiToBitmap(mbiData);
                picThumb.Image = bitmap;
                pnlThumb.Tag = bitmap; // Store for later disposal
            }
            catch
            {
                // If conversion fails, show placeholder
                picThumb.BackColor = Color.Gray;
            }

            // Dispose bitmap when panel is removed
            pnlThumb.Disposed += (s, e) =>
            {
                if (pnlThumb.Tag is Bitmap bmp)
                {
                    bmp.Dispose();
                }
            };

            // Create info label
            var lblInfo = new Label();
            lblInfo.Location = new System.Drawing.Point(90, 5);
            lblInfo.Size = new System.Drawing.Size(125, 60);
            lblInfo.Text = $"{Path.GetFileName(fileName)}\n\nFile: {fileNo}\nRec: {recordNo}";
            lblInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7);

            // Create "Add to Animation" button
            var btnAdd = new Button();
            btnAdd.Text = "Resim Ekle";
            btnAdd.Location = new System.Drawing.Point(5, 70);
            btnAdd.Size = new System.Drawing.Size(210, 25);
            btnAdd.Click += (s, e) =>
            {
                try
                {
                    var step = new AnimationStep
                    {
                        StepType = VmsConstants.STEP_TYPE_SHOW_IMAGE,
                        FileNo = (ushort)fileNo,
                        RecordNo = (ushort)recordNo
                    };
                    animationBuilder.AddStep(step);
                    RefreshAnimationGrid();
                    LogMessage($"Animasyon adımı eklendi: File={fileNo}, Rec={recordNo}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            pnlThumb.Controls.AddRange(new Control[] { picThumb, lblInfo, btnAdd });
            flpImageThumbnails.Controls.Add(pnlThumb);
        }

        private void BtnPreviewAnimation_Click(object? sender, EventArgs e)
        {
            try
            {
                if (animationBuilder.Steps.Count == 0)
                {
                    MessageBox.Show("Animasyon adımı yok!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var previewForm = new AnimationPreviewForm(
                    animationBuilder.Steps.ToList(),
                    animationImages
                );
                previewForm.ShowDialog();
            }
            catch (Exception ex)
            {
                LogMessage($"Önizleme hatası: {ex.Message}");
                MessageBox.Show($"Önizleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Memory Management Events

        // Helper method to parse SIGNA header from MBI data
        // MainForm.cs içinde:

        private static bool TryParseSignaHeader(byte[] headerBytes, out int rows, out int cols, out int mbiSize)
        {
            rows = 0; cols = 0; mbiSize = 0;
            if (headerBytes == null || headerBytes.Length < 32) return false;

            // "SIGNA" kontrolü
            if (headerBytes[0] != 0x53 || headerBytes[1] != 0x49 || headerBytes[2] != 0x47 ||
                headerBytes[3] != 0x4E || headerBytes[4] != 0x41) return false;

            rows = (headerBytes[18] << 8) | headerBytes[19];
            cols = (headerBytes[20] << 8) | headerBytes[21];

            // Mantıksız boyutları engelle
            if (rows <= 0 || rows > 512 || cols <= 0 || cols > 1024) return false;

            mbiSize = 32 + (3 * rows * cols);
            return true;
        }

        private async void BtnScanMemory_Click(object? sender, EventArgs e)
        {
            if (modbusService == null || !modbusService.IsConnected)
            {
                MessageBox.Show("Lütfen önce cihaza bağlanın!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnScanMemory.Enabled = false;
            btnDeleteSelected.Enabled = false;
            memoryImages.Clear();
            dgvMemory.Rows.Clear();

            try
            {
                LogMessage("--- DETAYLI HAFIZA TARAMASI BAŞLATILIYOR (File 16-4015) ---");
                lblMemoryStats.Text = "Taranıyor...";
                progressBar.Visible = true;
                progressBar.Value = 0;

                int totalFiles = 4000;
                int usedFiles = 0;
                int sequentialErrors = 0; // Üst üste hata sayacı

                for (int fileNo = 16; fileNo <= 4015; fileNo++)
                {
                    // İlerleme çubuğu ve durumu güncelle
                    if ((fileNo - 16) % 10 == 0)
                    {
                        int progress = Math.Min((fileNo - 16), totalFiles);
                        progressBar.Value = (progress * 100) / totalFiles;
                        lblMemoryStats.Text = $"Taranıyor: File {fileNo}...";
                        Application.DoEvents(); // Arayüzün donmasını engelle
                    }

                    try
                    {
                        // Cihazı rahatlatmak için kısa bekleme (ÇOK ÖNEMLİ)
                        await Task.Delay(50);

                        // 1. Dosyanın sadece başlığını (32 byte) oku
                        var headerData = await modbusService.ReadFileRecordAsync((ushort)fileNo, 0, 16);
                        var headerBytes = Services.ImageConverter.RecordsToBytes(headerData, 32);

                        // DEBUG: Okunan veriyi loga bas (Sadece dolu veya şüpheli olanları)
                        // Eğer veri tamamen 00 veya FF değilse logla
                        bool isEmpty = headerBytes.All(b => b == 0) || headerBytes.All(b => b == 0xFF);
                        if (!isEmpty)
                        {
                            string hex = BitConverter.ToString(headerBytes, 0, 5); // İlk 5 byte (SIGNA mı?)
                            LogMessage($"KONTROL: File {fileNo} -> Başlık: {hex}...");
                        }

                        // 2. "SIGNA" başlık kontrolü
                        if (TryParseSignaHeader(headerBytes, out int rows, out int cols, out int mbiSize))
                        {
                            // Bulunan resmin bilgilerini hesapla
                            int sectorCount = (mbiSize + 4095) / 4096;
                            int endFileNo = fileNo + sectorCount - 1;

                            LogMessage($"✅ BULUNDU: File {fileNo}-{endFileNo} | Boyut: {rows}x{cols} | MBI: {mbiSize} byte");

                            // Listeye ekle
                            var memInfo = new MemoryImageInfo
                            {
                                StartFileNo = fileNo,
                                EndFileNo = endFileNo,
                                Rows = rows,
                                Cols = cols,
                                MbiSize = mbiSize,
                                SectorCount = sectorCount
                            };

                            // Önizleme için veriyi arka planda okumayalım (çok vakit alır), 
                            // kullanıcı tıklayınca okuruz. Şimdilik MbiData boş kalsın.
                            memInfo.MbiData = null;

                            memoryImages.Add(memInfo);
                            usedFiles += sectorCount;

                            dgvMemory.Rows.Add($"{fileNo} - {endFileNo}", $"{rows} × {cols}", $"{mbiSize:N0} bytes", sectorCount);

                            // 3. Bulunan resmin kapladığı alan kadar ileri atla
                            // Döngü sonunda fileNo++ çalışacağı için, burada endFileNo'ya eşitliyoruz.
                            fileNo = endFileNo;
                            sequentialErrors = 0; // Hata sayacını sıfırla
                        }
                        else
                        {
                            // Header uymuyorsa normal devam et
                            sequentialErrors = 0;
                        }
                    }
                    catch (Exception ex)
                    {
                        sequentialErrors++;
                        LogMessage($"⚠️ Hata (File {fileNo}): {ex.Message}");

                        // Eğer üst üste 5 dosyada hata alırsak bağlantıyı yenilemeyi deneyelim
                        if (sequentialErrors >= 5)
                        {
                            LogMessage("!!! Bağlantı kararsız, 2 saniye bekleniyor !!!");
                            await Task.Delay(2000);
                            sequentialErrors = 0;
                        }
                    }
                }

                progressBar.Value = 100;
                lblMemoryStats.Text = $"Tamamlandı. {memoryImages.Count} resim bulundu.";
                LogMessage($"--- TARAMA BİTTİ: Toplam {memoryImages.Count} resim bulundu ---");

                if (memoryImages.Count > 0) btnDeleteSelected.Enabled = true;
            }
            catch (Exception ex)
            {
                LogMessage($"KRİTİK HATA: {ex.Message}");
            }
            finally
            {
                btnScanMemory.Enabled = true;
            }
        }

        private void DgvMemory_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvMemory.SelectedRows.Count == 0 || memoryImages.Count == 0)
            {
                picMemoryPreview.Image = null;
                return;
            }

            int index = dgvMemory.SelectedRows[0].Index;
            if (index < 0 || index >= memoryImages.Count)
                return;

            try
            {
                var memInfo = memoryImages[index];
                var bitmap = MbiConverter.MbiToBitmap(memInfo.MbiData);
                
                picMemoryPreview.Image?.Dispose();
                picMemoryPreview.Image = bitmap;
            }
            catch (Exception ex)
            {
                LogMessage($"✗ Önizleme hatası: {ex.Message}");
            }
        }

        private async void BtnDeleteSelected_Click(object? sender, EventArgs e)
        {
            if (dgvMemory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek resmi seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = dgvMemory.SelectedRows[0].Index;
            if (index < 0 || index >= memoryImages.Count)
                return;

            var memInfo = memoryImages[index];

            var result = MessageBox.Show(
                $"Bu resim silinecek:\n\nFile: {memInfo.StartFileNo} - {memInfo.EndFileNo}\nBoyut: {memInfo.Rows}×{memInfo.Cols}\n\nEmin misiniz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                LogMessage($"Resim siliniyor: File {memInfo.StartFileNo}-{memInfo.EndFileNo}...");

                // Erase all files in the range
                for (int fileNo = memInfo.StartFileNo; fileNo <= memInfo.EndFileNo; fileNo++)
                {
                    await modbusService.EraseFileAsync((ushort)fileNo);
                }

                LogMessage($"✓ Resim başarıyla silindi!");
                MessageBox.Show("Resim başarıyla silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh memory scan
                BtnScanMemory_Click(sender, e);
            }
            catch (Exception ex)
            {
                LogMessage($"✗ Silme hatası: {ex.Message}");
                MessageBox.Show($"Silme hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            modbusService.Dispose();
            base.OnFormClosing(e);
        }
    }

    // Helper class for memory image information
    public class MemoryImageInfo
    {
        public int StartFileNo { get; set; }
        public int EndFileNo { get; set; }
        public int Rows { get; set; }
        public int Cols { get; set; }
        public int MbiSize { get; set; }
        public int SectorCount { get; set; }
        public byte[] MbiData { get; set; } = Array.Empty<byte>();
    }
}
