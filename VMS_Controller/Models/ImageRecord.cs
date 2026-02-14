namespace VMS_Controller.Models
{
    /// <summary>
    /// Represents a single image record with file allocation information
    /// </summary>
    public class ImageRecord
    {
        /// <summary>
        /// Index in the list (0-based)
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// Full path to the source image file
        /// </summary>
        public string FilePath { get; set; } = string.Empty;

        /// <summary>
        /// File name only (for display)
        /// </summary>
        public string FileName => Path.GetFileName(FilePath);

        /// <summary>
        /// Image dimensions in pixels
        /// </summary>
        public int ImageRows { get; set; }
        public int ImageCols { get; set; }

        /// <summary>
        /// MBI file size in bytes (header + pixel data)
        /// </summary>
        public int MbiSizeBytes { get; set; }

        /// <summary>
        /// Starting File Number (16-4015)
        /// </summary>
        public int StartFileNo { get; set; }

        /// <summary>
        /// Starting Record Number (0-2047)
        /// </summary>
        public int StartRecordNo { get; set; }

        /// <summary>
        /// Ending File Number (calculated)
        /// </summary>
        public int EndFileNo { get; set; }

        /// <summary>
        /// Ending Record Number (calculated)
        /// </summary>
        public int EndRecordNo { get; set; }

        /// <summary>
        /// Status: OK, Collision, Error
        /// </summary>
        public string Status { get; set; } = VmsConstants.IMAGE_STATUS_OK;

        /// <summary>
        /// Error message if any
        /// </summary>
        public string ErrorMessage { get; set; } = string.Empty;

        /// <summary>
        /// Stored MBI data (for thumbnails and preview)
        /// </summary>
        public byte[]? MbiData { get; set; }

        /// <summary>
        /// Image dimension as string for display (rows × columns format)
        /// </summary>
        public string ImageSize => $"{ImageRows}×{ImageCols}";

        /// <summary>
        /// MBI size formatted for display
        /// </summary>
        public string MbiSize => $"{MbiSizeBytes:N0} bytes";

        /// <summary>
        /// File range as string for display
        /// </summary>
        public string FileRange => StartFileNo == EndFileNo 
            ? $"{StartFileNo}" 
            : $"{StartFileNo}-{EndFileNo}";

        /// <summary>
        /// Calculate file allocation for this image
        /// </summary>
        public void CalculateAllocation(int panelRows, int panelCols)
        {
            // Set image dimensions to panel dimensions
            ImageRows = panelRows;
            ImageCols = panelCols;

            // Calculate MBI size: 32 bytes header + 3 bytes per pixel (RGB)
            MbiSizeBytes = 32 + (3 * panelRows * panelCols);

            // Calculate ending position
            long totalOffset = ((long)StartFileNo * 4096) + ((long)StartRecordNo * 2) + MbiSizeBytes - 1;
            EndFileNo = (int)(totalOffset / 4096);
            EndRecordNo = (int)((totalOffset % 4096) / 2);
        }

        /// <summary>
        /// Check if this image overlaps with another image's file range
        /// </summary>
        public bool OverlapsWith(ImageRecord other)
        {
            // Check if file ranges overlap
            return !(EndFileNo < other.StartFileNo || StartFileNo > other.EndFileNo);
        }

        /// <summary>
        /// Validate file number is in valid range
        /// </summary>
        public bool ValidateFileRange()
        {
            if (StartFileNo < VmsConstants.MIN_IMAGE_FILE_NO || StartFileNo > VmsConstants.MAX_IMAGE_FILE_NO)
            {
                Status = VmsConstants.IMAGE_STATUS_ERROR;
                ErrorMessage = $"Start File No must be {VmsConstants.MIN_IMAGE_FILE_NO}-{VmsConstants.MAX_IMAGE_FILE_NO}";
                return false;
            }

            if (EndFileNo > VmsConstants.MAX_IMAGE_FILE_NO)
            {
                Status = VmsConstants.IMAGE_STATUS_ERROR;
                ErrorMessage = $"End File No ({EndFileNo}) exceeds maximum ({VmsConstants.MAX_IMAGE_FILE_NO})";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Calculate how many files this image occupies
        /// </summary>
        /// <returns>Number of files needed to store the image</returns>
        public int GetFileCount()
        {
            // MbiSizeBytes = (3 * rows * cols) + 32 bytes (calculated in CalculateAllocation)
            // filesUsed = ceil(MbiSizeBytes / 4096)
            return (int)Math.Ceiling(MbiSizeBytes / 4096.0);
        }
    }
}
