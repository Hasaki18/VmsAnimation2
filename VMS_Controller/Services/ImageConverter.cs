using System.Drawing;
using System.Drawing.Imaging;
using VMS_Controller.Models;

namespace VMS_Controller.Services
{
    /// <summary>
    /// BMP to VMS monochrome format converter
    /// </summary>
    public class ImageConverter
    {
        /// <summary>
        /// Convert BMP image to monochrome VMS format
        /// </summary>
        /// <param name="bitmap">Source bitmap</param>
        /// <param name="targetRows">Target panel rows</param>
        /// <param name="targetCols">Target panel columns</param>
        /// <returns>Byte array in VMS format (MSB first, left to right, top to bottom)</returns>
        public static byte[] BitmapToVmsFormat(Bitmap bitmap, int targetRows, int targetCols)
        {
            // Resize bitmap to match panel dimensions
            using var resized = new Bitmap(targetCols, targetRows);
            using (var g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(bitmap, 0, 0, targetCols, targetRows);
            }

            // Convert to monochrome
            int bytesPerRow = (targetCols + 7) / 8;
            int totalBytes = bytesPerRow * targetRows;
            byte[] vmsData = new byte[totalBytes];

            for (int row = 0; row < targetRows; row++)
            {
                for (int col = 0; col < targetCols; col++)
                {
                    Color pixel = resized.GetPixel(col, row);
                    int brightness = (int)(pixel.R * 0.299 + pixel.G * 0.587 + pixel.B * 0.114);
                    
                    // If brightness > threshold, LED is ON (bit = 1)
                    if (brightness > VmsConstants.BRIGHTNESS_THRESHOLD)
                    {
                        int byteIndex = row * bytesPerRow + (col / 8);
                        int bitIndex = 7 - (col % 8); // MSB first
                        vmsData[byteIndex] |= (byte)(1 << bitIndex);
                    }
                }
            }

            return vmsData;
        }

        /// <summary>
        /// Convert VMS format to bitmap for display
        /// </summary>
        /// <param name="vmsData">VMS format data</param>
        /// <param name="rows">Panel rows</param>
        /// <param name="cols">Panel columns</param>
        /// <returns>Bitmap with yellow LEDs on black background</returns>
        public static Bitmap VmsFormatToBitmap(byte[] vmsData, int rows, int cols)
        {
            var bitmap = new Bitmap(cols, rows);
            int bytesPerRow = (cols + 7) / 8;

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    int byteIndex = row * bytesPerRow + (col / 8);
                    if (byteIndex >= vmsData.Length)
                        continue;

                    int bitIndex = 7 - (col % 8); // MSB first
                    bool ledOn = (vmsData[byteIndex] & (1 << bitIndex)) != 0;

                    Color color = ledOn ? Color.Yellow : Color.Black;
                    bitmap.SetPixel(col, row, color);
                }
            }

            return bitmap;
        }

        /// <summary>
        /// Convert VMS byte data to 16-bit words (records) for Modbus
        /// </summary>
        public static ushort[] BytesToRecords(byte[] data)
        {
            int recordCount = (data.Length + 1) / 2;
            ushort[] records = new ushort[recordCount];

            for (int i = 0; i < recordCount; i++)
            {
                int byteIndex = i * 2;
                byte high = data[byteIndex];
                byte low = (byteIndex + 1 < data.Length) ? data[byteIndex + 1] : (byte)0;
                records[i] = (ushort)((high << 8) | low);
            }

            return records;
        }

        /// <summary>
        /// Convert 16-bit words (records) to VMS byte data
        /// </summary>
        // Services/ImageConverter.cs

        public static byte[] RecordsToBytes(ushort[] records, int byteCount)
        {
            byte[] data = new byte[byteCount];
            for (int i = 0; i < records.Length; i++)
            {
                if (i * 2 >= byteCount) break;

                // Modbus Big-Endian: High Byte önce, Low Byte sonra
                data[i * 2] = (byte)(records[i] >> 8);     // High

                if (i * 2 + 1 < byteCount)
                    data[i * 2 + 1] = (byte)(records[i] & 0xFF); // Low
            }
            return data;
        }
    }
}
