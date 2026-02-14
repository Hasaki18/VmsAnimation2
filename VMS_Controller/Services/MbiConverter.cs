using System.Drawing;
using System.Drawing.Imaging;

namespace VMS_Controller.Services
{
    /// <summary>
    /// BMP to MBI format converter for 24-bit RGB LED modules
    /// MBI format: 32-byte header + RGB pixel data in LED module order (8×16 pixels per module)
    /// </summary>
    public class MbiConverter
    {
        private const string MBI_SIGNATURE = "SIGNA";

        /// <summary>
        /// Convert BMP image to MBI format (24-bit RGB with LED module encoding)
        /// </summary>
        /// <param name="bitmap">Source bitmap</param>
        /// <param name="imageRows">Target image rows (must be multiple of 8)</param>
        /// <param name="imageCols">Target image columns (must be multiple of 16)</param>
        /// <returns>MBI format byte array with header + pixel data</returns>
        public static byte[] BitmapToMbi(Bitmap bitmap, int imageRows, int imageCols)
        {
            // Validate dimensions
            if (imageRows % 8 != 0 || imageCols % 16 != 0)
                throw new ArgumentException("Image dimensions must be multiples of 8 (rows) and 16 (cols)");

            // Resize bitmap to match target dimensions
            using var resized = new Bitmap(imageCols, imageRows);
            using (var g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(bitmap, 0, 0, imageCols, imageRows);
            }

            // Calculate sizes
            int rowModules = imageRows / 8;
            int colModules = imageCols / 16;
            int mbiSize = 32 + (3 * imageRows * imageCols); // header + RGB data
            byte[] mbiData = new byte[mbiSize];

            // Write 32-byte header
            WriteHeader(mbiData, imageRows, imageCols);

            // Write pixel data in LED module order
            int offset = 32;
            for (int colMod = 0; colMod < colModules; colMod++)
            {
                for (int rowMod = 0; rowMod < rowModules; rowMod++)
                {
                    offset = WriteModule(mbiData, offset, resized, rowMod, colMod);
                }
            }

            return mbiData;
        }

        /// <summary>
        /// Convert MBI format back to Bitmap for display
        /// </summary>
        /// <param name="mbiData">MBI format data</param>
        /// <returns>Bitmap image</returns>
        public static Bitmap MbiToBitmap(byte[] mbiData)
        {
            // Read header
            if (mbiData.Length < 32)
                throw new ArgumentException("Invalid MBI data: too short");

            // Verify signature
            string signature = System.Text.Encoding.ASCII.GetString(mbiData, 0, 5);
            if (signature != MBI_SIGNATURE)
                throw new ArgumentException($"Invalid MBI signature: expected '{MBI_SIGNATURE}', got '{signature}'");

            // Read dimensions from header
            int imageRows = (mbiData[18] << 8) | mbiData[19];
            int imageCols = (mbiData[20] << 8) | mbiData[21];

            // Validate data size
            int expectedSize = 32 + (3 * imageRows * imageCols);
            if (mbiData.Length < expectedSize)
                throw new ArgumentException($"Invalid MBI data size: expected {expectedSize}, got {mbiData.Length}");

            // Create bitmap
            var bitmap = new Bitmap(imageCols, imageRows);
            int rowModules = imageRows / 8;
            int colModules = imageCols / 16;

            // Read pixel data in LED module order
            int offset = 32;
            for (int colMod = 0; colMod < colModules; colMod++)
            {
                for (int rowMod = 0; rowMod < rowModules; rowMod++)
                {
                    offset = ReadModule(mbiData, offset, bitmap, rowMod, colMod);
                }
            }

            return bitmap;
        }

        /// <summary>
        /// Write 32-byte MBI header
        /// </summary>
        private static void WriteHeader(byte[] mbiData, int imageRows, int imageCols)
        {
            // Byte 0-4: "SIGNA"
            byte[] signature = System.Text.Encoding.ASCII.GetBytes(MBI_SIGNATURE);
            Array.Copy(signature, 0, mbiData, 0, 5);

            // Byte 5-15: 0x20 (Space) × 11
            for (int i = 5; i < 16; i++)
                mbiData[i] = 0x20;

            // Byte 16-17: 0x00
            mbiData[16] = 0x00;
            mbiData[17] = 0x00;

            // Byte 18-19: Image rows (MSB, LSB)
            mbiData[18] = (byte)(imageRows >> 8);
            mbiData[19] = (byte)(imageRows & 0xFF);

            // Byte 20-21: Image columns (MSB, LSB)
            mbiData[20] = (byte)(imageCols >> 8);
            mbiData[21] = (byte)(imageCols & 0xFF);

            // Byte 22-31: 0x00
            for (int i = 22; i < 32; i++)
                mbiData[i] = 0x00;
        }

        /// <summary>
        /// Write one LED module (8×16 pixels = 384 bytes) to MBI data
        /// </summary>
        private static int WriteModule(byte[] mbiData, int offset, Bitmap bitmap, int rowMod, int colMod)
        {
            int globalRowStart = rowMod * 8;
            int globalColStart = colMod * 16;

            // Lower half (module rows 5-8 = global rows +4 to +7)
            offset = WriteHalf(mbiData, offset, bitmap, globalRowStart + 4, globalColStart, isUpperHalf: false);

            // Upper half (module rows 1-4 = global rows +0 to +3)
            offset = WriteHalf(mbiData, offset, bitmap, globalRowStart, globalColStart, isUpperHalf: true);

            return offset;
        }

        /// <summary>
        /// Write half of an LED module (192 bytes: 4 rows × 16 cols × 3 colors)
        /// </summary>
        private static int WriteHalf(byte[] mbiData, int offset, Bitmap bitmap, int globalRowStart, int globalColStart, bool isUpperHalf)
        {
            // 4 column groups (0-3, 4-7, 8-11, 12-15)
            for (int colGroup = 0; colGroup < 4; colGroup++)
            {
                // R, G, B channels
                for (int colorChannel = 0; colorChannel < 3; colorChannel++)
                {
                    // 4 columns in this group
                    for (int localCol = 0; localCol < 4; localCol++)
                    {
                        // 4 rows in reverse order
                        // Lower half (globalRowStart=4): write 7,6,5,4
                        // Upper half (globalRowStart=0): write 3,2,1,0
                        for (int rowOffset = 3; rowOffset >= 0; rowOffset--)
                        {
                            int globalRow = globalRowStart + rowOffset;
                            int globalCol = globalColStart + colGroup * 4 + localCol;

                            Color pixel = bitmap.GetPixel(globalCol, globalRow);
                            byte value = colorChannel switch
                            {
                                0 => pixel.R,
                                1 => pixel.G,
                                2 => pixel.B,
                                _ => 0
                            };

                            mbiData[offset++] = value;
                        }
                    }
                }
            }

            return offset;
        }

        /// <summary>
        /// Read one LED module (8×16 pixels = 384 bytes) from MBI data
        /// </summary>
        private static int ReadModule(byte[] mbiData, int offset, Bitmap bitmap, int rowMod, int colMod)
        {
            int globalRowStart = rowMod * 8;
            int globalColStart = colMod * 16;

            // Lower half (module rows 5-8 = global rows +4 to +7)
            offset = ReadHalf(mbiData, offset, bitmap, globalRowStart + 4, globalColStart, isUpperHalf: false);

            // Upper half (module rows 1-4 = global rows +0 to +3)
            offset = ReadHalf(mbiData, offset, bitmap, globalRowStart, globalColStart, isUpperHalf: true);

            return offset;
        }

        /// <summary>
        /// Read half of an LED module (192 bytes) from MBI data
        /// </summary>
        private static int ReadHalf(byte[] mbiData, int offset, Bitmap bitmap, int globalRowStart, int globalColStart, bool isUpperHalf)
        {
            // Store RGB values temporarily [colInGroup][rowOffset][channel]
            byte[,,] colorData = new byte[4, 4, 3];

            // 4 column groups
            for (int colGroup = 0; colGroup < 4; colGroup++)
            {
                // R, G, B channels
                for (int colorChannel = 0; colorChannel < 3; colorChannel++)
                {
                    // 4 columns in this group
                    for (int localCol = 0; localCol < 4; localCol++)
                    {
                        // 4 rows in reverse order
                        for (int rowOffset = 3; rowOffset >= 0; rowOffset--)
                        {
                            colorData[localCol, rowOffset, colorChannel] = mbiData[offset++];
                        }
                    }
                }

                // Now set pixels for this column group
                for (int localCol = 0; localCol < 4; localCol++)
                {
                    for (int rowOffset = 0; rowOffset < 4; rowOffset++)
                    {
                        int globalRow = globalRowStart + rowOffset;
                        int globalCol = globalColStart + colGroup * 4 + localCol;

                        Color color = Color.FromArgb(
                            colorData[localCol, rowOffset, 0], // R
                            colorData[localCol, rowOffset, 1], // G
                            colorData[localCol, rowOffset, 2]  // B
                        );
                        bitmap.SetPixel(globalCol, globalRow, color);
                    }
                }
            }

            return offset;
        }

        /// <summary>
        /// Save MBI data to .mbi file
        /// </summary>
        public static void SaveToFile(byte[] mbiData, string filePath)
        {
            File.WriteAllBytes(filePath, mbiData);
        }

        /// <summary>
        /// Load MBI data from .mbi file
        /// </summary>
        public static byte[] LoadFromFile(string filePath)
        {
            return File.ReadAllBytes(filePath);
        }

        /// <summary>
        /// Convert MBI byte data to 16-bit words (records) for Modbus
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
        /// Convert 16-bit words (records) to MBI byte data
        /// </summary>
        public static byte[] RecordsToBytes(ushort[] records, int byteCount)
        {
            byte[] data = new byte[byteCount];

            for (int i = 0; i < records.Length && i * 2 < byteCount; i++)
            {
                data[i * 2] = (byte)(records[i] >> 8);
                if (i * 2 + 1 < byteCount)
                    data[i * 2 + 1] = (byte)(records[i] & 0xFF);
            }

            return data;
        }

        /// <summary>
        /// Calculate MBI file size for given dimensions
        /// </summary>
        public static int CalculateMbiSize(int rows, int cols)
        {
            return 32 + (3 * rows * cols);
        }
    }
}
