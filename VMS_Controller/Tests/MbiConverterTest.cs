using System.Drawing;
using VMS_Controller.Services;

namespace VMS_Controller.Tests
{
    /// <summary>
    /// Simple manual test for MBI format conversion
    /// Creates a test pattern and verifies round-trip conversion
    /// </summary>
    public class MbiConverterTest
    {
        public static void TestRoundTrip()
        {
            Console.WriteLine("=== MBI Converter Round-Trip Test ===\n");

            // Test with smallest valid size (8x16)
            TestSize(8, 16);
            
            // Test with typical sizes
            TestSize(16, 32);
            TestSize(32, 64);
            TestSize(64, 128);

            Console.WriteLine("\n=== All Tests Passed ===");
        }

        private static void TestSize(int rows, int cols)
        {
            Console.WriteLine($"Testing {rows}×{cols} panel...");

            // Create test bitmap with gradient pattern
            using var bitmap = CreateTestBitmap(rows, cols);
            
            // Convert to MBI
            byte[] mbiData = MbiConverter.BitmapToMbi(bitmap, rows, cols);
            
            // Verify size
            int expectedSize = 32 + (3 * rows * cols);
            if (mbiData.Length != expectedSize)
            {
                throw new Exception($"Size mismatch: expected {expectedSize}, got {mbiData.Length}");
            }
            Console.WriteLine($"  ✓ MBI size: {mbiData.Length} bytes");

            // Verify header
            string signature = System.Text.Encoding.ASCII.GetString(mbiData, 0, 5);
            if (signature != "SIGNA")
            {
                throw new Exception($"Invalid signature: {signature}");
            }
            Console.WriteLine($"  ✓ Signature: {signature}");

            int headerRows = (mbiData[18] << 8) | mbiData[19];
            int headerCols = (mbiData[20] << 8) | mbiData[21];
            if (headerRows != rows || headerCols != cols)
            {
                throw new Exception($"Header dimension mismatch: {headerRows}×{headerCols}");
            }
            Console.WriteLine($"  ✓ Header dimensions: {headerRows}×{headerCols}");

            // Convert back to bitmap
            using var resultBitmap = MbiConverter.MbiToBitmap(mbiData);
            
            // Verify dimensions
            if (resultBitmap.Width != cols || resultBitmap.Height != rows)
            {
                throw new Exception($"Bitmap dimension mismatch: {resultBitmap.Width}×{resultBitmap.Height}");
            }
            Console.WriteLine($"  ✓ Bitmap dimensions: {resultBitmap.Width}×{resultBitmap.Height}");

            // Verify pixel data (sample a few pixels)
            int errors = 0;
            for (int r = 0; r < rows; r += Math.Max(1, rows / 4))
            {
                for (int c = 0; c < cols; c += Math.Max(1, cols / 4))
                {
                    Color original = bitmap.GetPixel(c, r);
                    Color result = resultBitmap.GetPixel(c, r);
                    
                    if (original.R != result.R || original.G != result.G || original.B != result.B)
                    {
                        errors++;
                        if (errors <= 3)
                        {
                            Console.WriteLine($"  ✗ Pixel mismatch at ({c},{r}): " +
                                $"expected RGB({original.R},{original.G},{original.B}), " +
                                $"got RGB({result.R},{result.G},{result.B})");
                        }
                    }
                }
            }

            if (errors > 0)
            {
                throw new Exception($"Found {errors} pixel mismatches");
            }
            
            Console.WriteLine($"  ✓ Pixel data verified\n");
        }

        private static Bitmap CreateTestBitmap(int rows, int cols)
        {
            var bitmap = new Bitmap(cols, rows);
            
            // Create a gradient + pattern
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    // Red gradient horizontally
                    byte red = (byte)((c * 255) / Math.Max(1, cols - 1));
                    
                    // Green gradient vertically
                    byte green = (byte)((r * 255) / Math.Max(1, rows - 1));
                    
                    // Blue checkerboard pattern
                    byte blue = ((r / 4 + c / 4) % 2 == 0) ? (byte)255 : (byte)0;
                    
                    bitmap.SetPixel(c, r, Color.FromArgb(red, green, blue));
                }
            }
            
            return bitmap;
        }

        public static void TestFileOperations()
        {
            Console.WriteLine("\n=== MBI File Save/Load Test ===\n");

            string testFile = "/tmp/test_image.mbi";
            int rows = 16;
            int cols = 32;

            // Create test bitmap
            using var bitmap = CreateTestBitmap(rows, cols);
            
            // Convert to MBI
            byte[] originalMbi = MbiConverter.BitmapToMbi(bitmap, rows, cols);
            
            // Save to file
            MbiConverter.SaveToFile(originalMbi, testFile);
            Console.WriteLine($"  ✓ Saved to {testFile}");

            // Load from file
            byte[] loadedMbi = MbiConverter.LoadFromFile(testFile);
            Console.WriteLine($"  ✓ Loaded from {testFile}");

            // Verify size
            if (loadedMbi.Length != originalMbi.Length)
            {
                throw new Exception($"File size mismatch: expected {originalMbi.Length}, got {loadedMbi.Length}");
            }
            Console.WriteLine($"  ✓ Size matches: {loadedMbi.Length} bytes");

            // Verify content
            for (int i = 0; i < originalMbi.Length; i++)
            {
                if (originalMbi[i] != loadedMbi[i])
                {
                    throw new Exception($"Data mismatch at byte {i}");
                }
            }
            Console.WriteLine($"  ✓ Data matches\n");

            // Convert loaded MBI back to bitmap
            using var resultBitmap = MbiConverter.MbiToBitmap(loadedMbi);
            Console.WriteLine($"  ✓ Successfully converted back to bitmap");

            // Clean up
            if (File.Exists(testFile))
            {
                File.Delete(testFile);
                Console.WriteLine($"  ✓ Cleaned up test file");
            }
        }
    }
}
