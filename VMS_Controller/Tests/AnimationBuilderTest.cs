using VMS_Controller.Models;
using VMS_Controller.Services;

namespace VMS_Controller.Tests
{
    /// <summary>
    /// Tests for AnimationBuilder file format
    /// </summary>
    public class AnimationBuilderTest
    {
        public static void TestSaveLoadRoundTrip()
        {
            Console.WriteLine("=== AnimationBuilder Save/Load Round-Trip Test ===\n");

            // Create test animation with different step types
            var builder = new AnimationBuilder();
            
            // Add various step types
            builder.AddStep(new AnimationStep 
            { 
                StepType = VmsConstants.STEP_TYPE_SHOW_IMAGE,
                FileNo = 16,
                RecordNo = 0
            });
            
            builder.AddStep(new AnimationStep 
            { 
                StepType = VmsConstants.STEP_TYPE_DELAY,
                DelayMs = 1000
            });
            
            builder.AddStep(new AnimationStep 
            { 
                StepType = VmsConstants.STEP_TYPE_SHOW_IMAGE,
                FileNo = 17,
                RecordNo = 512
            });
            
            builder.AddStep(new AnimationStep 
            { 
                StepType = VmsConstants.STEP_TYPE_FLASH,
                FlashCount = 5
            });
            
            builder.AddStep(new AnimationStep 
            { 
                StepType = VmsConstants.STEP_TYPE_CLEAR_SCREEN
            });
            
            builder.AddStep(new AnimationStep 
            { 
                StepType = VmsConstants.STEP_TYPE_GOTO,
                GotoIndex = 0
            });
            
            // Save to file
            string testFile = Path.Combine(Path.GetTempPath(), "test_animation.vmsanim");
            builder.SaveToFile(testFile, 32, 96);
            Console.WriteLine($"✓ Saved animation to {testFile}");

            // Verify file size is exactly 4096 bytes
            var fileInfo = new FileInfo(testFile);
            if (fileInfo.Length != VmsConstants.MAX_ANIMATION_SIZE)
            {
                throw new Exception($"File size mismatch: expected {VmsConstants.MAX_ANIMATION_SIZE} bytes, got {fileInfo.Length} bytes");
            }
            Console.WriteLine($"✓ File size is correct: {fileInfo.Length} bytes");

            // Verify file content
            byte[] fileData = File.ReadAllBytes(testFile);
            
            // First step should start at offset 0
            if (fileData[0] != VmsConstants.STEP_TYPE_SHOW_IMAGE)
            {
                throw new Exception("First step type mismatch");
            }
            Console.WriteLine($"✓ First step starts at offset 0");

            // Verify padding (after 6 steps = 48 bytes, remaining should be 0x00)
            int dataSize = 6 * VmsConstants.ANIMATION_STEP_SIZE;
            for (int i = dataSize; i < VmsConstants.MAX_ANIMATION_SIZE; i++)
            {
                if (fileData[i] != 0x00)
                {
                    throw new Exception($"Padding byte at offset {i} is not 0x00");
                }
            }
            Console.WriteLine($"✓ File is padded with 0x00 to {VmsConstants.MAX_ANIMATION_SIZE} bytes");

            // Load from file
            var builder2 = new AnimationBuilder();
            var project = builder2.LoadFromFile(testFile);
            Console.WriteLine($"✓ Loaded animation from {testFile}");

            // Verify step count
            if (builder2.Steps.Count != 6)
            {
                throw new Exception($"Step count mismatch: expected 6, got {builder2.Steps.Count}");
            }
            Console.WriteLine($"✓ Step count is correct: {builder2.Steps.Count}");

            // Verify first step
            var firstStep = builder2.Steps[0];
            if (firstStep.StepType != VmsConstants.STEP_TYPE_SHOW_IMAGE ||
                firstStep.FileNo != 16 ||
                firstStep.RecordNo != 0)
            {
                throw new Exception("First step data mismatch");
            }
            Console.WriteLine($"✓ First step data is correct");

            // Verify second step
            var secondStep = builder2.Steps[1];
            if (secondStep.StepType != VmsConstants.STEP_TYPE_DELAY ||
                secondStep.DelayMs != 1000)
            {
                throw new Exception("Second step data mismatch");
            }
            Console.WriteLine($"✓ Second step data is correct");

            // Verify last step
            var lastStep = builder2.Steps[5];
            if (lastStep.StepType != VmsConstants.STEP_TYPE_GOTO ||
                lastStep.GotoIndex != 0)
            {
                throw new Exception("Last step data mismatch");
            }
            Console.WriteLine($"✓ Last step data is correct");

            // Clean up
            if (File.Exists(testFile))
            {
                File.Delete(testFile);
                Console.WriteLine($"✓ Cleaned up test file");
            }

            Console.WriteLine("\n=== Test Passed ===\n");
        }

        public static void TestEmptyAnimation()
        {
            Console.WriteLine("=== Empty Animation Test ===\n");

            var builder = new AnimationBuilder();
            
            // Save empty animation
            string testFile = Path.Combine(Path.GetTempPath(), "test_empty_animation.vmsanim");
            builder.SaveToFile(testFile, 32, 96);
            Console.WriteLine($"✓ Saved empty animation to {testFile}");

            // Verify file size
            var fileInfo = new FileInfo(testFile);
            if (fileInfo.Length != VmsConstants.MAX_ANIMATION_SIZE)
            {
                throw new Exception($"File size mismatch: expected {VmsConstants.MAX_ANIMATION_SIZE} bytes, got {fileInfo.Length} bytes");
            }
            Console.WriteLine($"✓ File size is correct: {fileInfo.Length} bytes");

            // Verify all bytes are 0x00
            byte[] fileData = File.ReadAllBytes(testFile);
            for (int i = 0; i < fileData.Length; i++)
            {
                if (fileData[i] != 0x00)
                {
                    throw new Exception($"Byte at offset {i} is not 0x00");
                }
            }
            Console.WriteLine($"✓ All bytes are 0x00");

            // Load from file
            var builder2 = new AnimationBuilder();
            var project = builder2.LoadFromFile(testFile);
            Console.WriteLine($"✓ Loaded empty animation from {testFile}");

            // Verify no steps
            if (builder2.Steps.Count != 0)
            {
                throw new Exception($"Step count should be 0, got {builder2.Steps.Count}");
            }
            Console.WriteLine($"✓ Step count is correct: 0");

            // Clean up
            if (File.Exists(testFile))
            {
                File.Delete(testFile);
                Console.WriteLine($"✓ Cleaned up test file");
            }

            Console.WriteLine("\n=== Test Passed ===\n");
        }

        public static void TestMaxSteps()
        {
            Console.WriteLine("=== Max Steps Test ===\n");

            var builder = new AnimationBuilder();
            
            // Add maximum number of steps (512)
            for (int i = 0; i < VmsConstants.MAX_ANIMATION_STEPS; i++)
            {
                builder.AddStep(new AnimationStep 
                { 
                    StepType = VmsConstants.STEP_TYPE_SHOW_IMAGE,
                    FileNo = (ushort)(16 + i),
                    RecordNo = 0
                });
            }
            Console.WriteLine($"✓ Added {VmsConstants.MAX_ANIMATION_STEPS} steps");

            // Save to file
            string testFile = Path.Combine(Path.GetTempPath(), "test_max_steps.vmsanim");
            builder.SaveToFile(testFile, 32, 96);
            Console.WriteLine($"✓ Saved animation with max steps to {testFile}");

            // Verify file size
            var fileInfo = new FileInfo(testFile);
            if (fileInfo.Length != VmsConstants.MAX_ANIMATION_SIZE)
            {
                throw new Exception($"File size mismatch: expected {VmsConstants.MAX_ANIMATION_SIZE} bytes, got {fileInfo.Length} bytes");
            }
            Console.WriteLine($"✓ File size is correct: {fileInfo.Length} bytes");

            // Load from file
            var builder2 = new AnimationBuilder();
            var project = builder2.LoadFromFile(testFile);
            Console.WriteLine($"✓ Loaded animation from {testFile}");

            // Verify step count
            if (builder2.Steps.Count != VmsConstants.MAX_ANIMATION_STEPS)
            {
                throw new Exception($"Step count mismatch: expected {VmsConstants.MAX_ANIMATION_STEPS}, got {builder2.Steps.Count}");
            }
            Console.WriteLine($"✓ Step count is correct: {VmsConstants.MAX_ANIMATION_STEPS}");

            // Verify a few steps
            if (builder2.Steps[0].FileNo != 16)
            {
                throw new Exception("First step FileNo mismatch");
            }
            if (builder2.Steps[511].FileNo != 527)
            {
                throw new Exception("Last step FileNo mismatch");
            }
            Console.WriteLine($"✓ Step data is correct");

            // Clean up
            if (File.Exists(testFile))
            {
                File.Delete(testFile);
                Console.WriteLine($"✓ Cleaned up test file");
            }

            Console.WriteLine("\n=== Test Passed ===\n");
        }

        public static void TestDeserializeStopsAtPadding()
        {
            Console.WriteLine("=== Deserialize Stops at Padding Test ===\n");

            // Create a 4096 byte array (like what FromRecords would pass)
            // with 3 valid steps followed by 0x00 padding
            byte[] testData = new byte[VmsConstants.MAX_ANIMATION_SIZE];
            
            // Add 3 valid steps
            var step1 = new AnimationStep 
            { 
                StepType = VmsConstants.STEP_TYPE_SHOW_IMAGE,
                FileNo = 16,
                RecordNo = 0
            };
            var step2 = new AnimationStep 
            { 
                StepType = VmsConstants.STEP_TYPE_DELAY,
                DelayMs = 1000
            };
            var step3 = new AnimationStep 
            { 
                StepType = VmsConstants.STEP_TYPE_CLEAR_SCREEN
            };
            
            Array.Copy(step1.ToBytes(), 0, testData, 0, VmsConstants.ANIMATION_STEP_SIZE);
            Array.Copy(step2.ToBytes(), 0, testData, VmsConstants.ANIMATION_STEP_SIZE, VmsConstants.ANIMATION_STEP_SIZE);
            Array.Copy(step3.ToBytes(), 0, testData, 2 * VmsConstants.ANIMATION_STEP_SIZE, VmsConstants.ANIMATION_STEP_SIZE);
            
            // The rest is already 0x00 (padding)
            Console.WriteLine($"✓ Created test data with 3 steps + padding");

            // Deserialize
            var builder = new AnimationBuilder();
            builder.Deserialize(testData);
            Console.WriteLine($"✓ Deserialized data");

            // Verify we got exactly 3 steps (not 512)
            if (builder.Steps.Count != 3)
            {
                throw new Exception($"Step count mismatch: expected 3, got {builder.Steps.Count}");
            }
            Console.WriteLine($"✓ Step count is correct: 3 (stopped at 0x00 padding)");

            // Verify the steps are correct
            if (builder.Steps[0].StepType != VmsConstants.STEP_TYPE_SHOW_IMAGE ||
                builder.Steps[0].FileNo != 16)
            {
                throw new Exception("First step data mismatch");
            }
            if (builder.Steps[1].StepType != VmsConstants.STEP_TYPE_DELAY ||
                builder.Steps[1].DelayMs != 1000)
            {
                throw new Exception("Second step data mismatch");
            }
            if (builder.Steps[2].StepType != VmsConstants.STEP_TYPE_CLEAR_SCREEN)
            {
                throw new Exception("Third step data mismatch");
            }
            Console.WriteLine($"✓ All step data is correct");

            Console.WriteLine("\n=== Test Passed ===\n");
        }

        public static void RunAllTests()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("  AnimationBuilder Format Tests");
            Console.WriteLine("========================================\n");

            TestSaveLoadRoundTrip();
            TestEmptyAnimation();
            TestMaxSteps();
            TestDeserializeStopsAtPadding();

            Console.WriteLine("========================================");
            Console.WriteLine("  All AnimationBuilder Tests Passed!");
            Console.WriteLine("========================================\n");
        }
    }
}
