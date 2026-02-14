using VMS_Controller.Models;

namespace VMS_Controller.Services
{
    /// <summary>
    /// Helper for file record memory address calculations
    /// </summary>
    public static class FileRecordHelper
    {
        /// <summary>
        /// Calculate memory address from FileNo and RecordNo
        /// Address = (FileNo × 4096) + (RecordNo × 2)
        /// </summary>
        public static int CalculateAddress(int fileNo, int recordNo)
        {
            return (fileNo * VmsConstants.SECTOR_SIZE) + (recordNo * 2);
        }

        /// <summary>
        /// Calculate FileNo and RecordNo from memory address
        /// </summary>
        public static (int FileNo, int RecordNo) CalculateFileRecord(int address)
        {
            int fileNo = address / VmsConstants.SECTOR_SIZE;
            int recordNo = (address % VmsConstants.SECTOR_SIZE) / 2;
            return (fileNo, recordNo);
        }

        /// <summary>
        /// Validate that FileNo is in the allowed range for images
        /// </summary>
        public static bool IsValidImageFileNo(int fileNo)
        {
            return fileNo >= VmsConstants.FILE_IMAGE_START && fileNo <= VmsConstants.FILE_IMAGE_END;
        }

        /// <summary>
        /// Calculate the number of records needed for an image
        /// </summary>
        public static int CalculateImageRecordCount(int rows, int cols)
        {
            // Each pixel = 1 bit, 8 pixels = 1 byte
            int bytesPerRow = (cols + 7) / 8;
            int totalBytes = bytesPerRow * rows;
            // Each record = 2 bytes (16-bit word)
            int recordCount = (totalBytes + 1) / 2;
            return recordCount;
        }

        /// <summary>
        /// Split file/record operations across multiple files if needed
        /// </summary>
        public static List<(int FileNo, int StartRecord, int Count)> SplitAcrossFiles(
            int startFileNo, int startRecordNo, int totalRecords)
        {
            var result = new List<(int FileNo, int StartRecord, int Count)>();
            int currentFileNo = startFileNo;
            int currentRecordNo = startRecordNo;
            int remainingRecords = totalRecords;

            while (remainingRecords > 0)
            {
                int recordsInThisFile = Math.Min(
                    VmsConstants.RECORDS_PER_FILE - currentRecordNo,
                    remainingRecords);

                result.Add((currentFileNo, currentRecordNo, recordsInThisFile));

                remainingRecords -= recordsInThisFile;
                currentFileNo++;
                currentRecordNo = 0;
            }

            return result;
        }
    }
}
