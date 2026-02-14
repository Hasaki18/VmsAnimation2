using VMS_Controller.Models;
using VmsImageConverter = VMS_Controller.Services.ImageConverter;

namespace VMS_Controller.Services
{
    /// <summary>
    /// Animation builder and serializer
    /// </summary>
    public class AnimationBuilder
    {
        private List<AnimationStep> steps = new List<AnimationStep>();

        public IReadOnlyList<AnimationStep> Steps => steps.AsReadOnly();

        /// <summary>
        /// Add an animation step
        /// </summary>
        public void AddStep(AnimationStep step)
        {
            if (steps.Count >= VmsConstants.MAX_ANIMATION_STEPS)
                throw new InvalidOperationException($"Maximum {VmsConstants.MAX_ANIMATION_STEPS} steps allowed");

            steps.Add(step);
        }

        /// <summary>
        /// Remove a step at the specified index
        /// </summary>
        public void RemoveStep(int index)
        {
            if (index >= 0 && index < steps.Count)
                steps.RemoveAt(index);
        }

        /// <summary>
        /// Move a step up in the list
        /// </summary>
        public void MoveStepUp(int index)
        {
            if (index > 0 && index < steps.Count)
            {
                var temp = steps[index];
                steps[index] = steps[index - 1];
                steps[index - 1] = temp;
            }
        }

        /// <summary>
        /// Move a step down in the list
        /// </summary>
        public void MoveStepDown(int index)
        {
            if (index >= 0 && index < steps.Count - 1)
            {
                var temp = steps[index];
                steps[index] = steps[index + 1];
                steps[index + 1] = temp;
            }
        }

        /// <summary>
        /// Clear all steps
        /// </summary>
        public void Clear()
        {
            steps.Clear();
        }

        /// <summary>
        /// Serialize all steps to byte array
        /// </summary>
        public byte[] Serialize()
        {
            byte[] data = new byte[steps.Count * VmsConstants.ANIMATION_STEP_SIZE];
            
            for (int i = 0; i < steps.Count; i++)
            {
                byte[] stepBytes = steps[i].ToBytes();
                Array.Copy(stepBytes, 0, data, i * VmsConstants.ANIMATION_STEP_SIZE, VmsConstants.ANIMATION_STEP_SIZE);
            }

            return data;
        }

        /// <summary>
        /// Deserialize byte array to animation steps
        /// </summary>
        public void Deserialize(byte[] data)
        {
            steps.Clear();

            int stepCount = data.Length / VmsConstants.ANIMATION_STEP_SIZE;
            for (int i = 0; i < stepCount; i++)
            {
                byte[] stepBytes = new byte[VmsConstants.ANIMATION_STEP_SIZE];
                Array.Copy(data, i * VmsConstants.ANIMATION_STEP_SIZE, stepBytes, 0, VmsConstants.ANIMATION_STEP_SIZE);
                
                // Stop at first 0x00 StepType (indicates end of animation / padding)
                if (stepBytes[0] == 0x00)
                    break;
                
                var step = AnimationStep.FromBytes(stepBytes);
                steps.Add(step);
            }
        }

        /// <summary>
        /// Convert animation data to 16-bit records for Modbus
        /// </summary>
        public ushort[] ToRecords()
        {
            byte[] data = Serialize();
            return VmsImageConverter.BytesToRecords(data);
        }

        /// <summary>
        /// Load animation from 16-bit records
        /// </summary>
        public void FromRecords(ushort[] records, int byteCount)
        {
            byte[] data = VmsImageConverter.RecordsToBytes(records, byteCount);
            Deserialize(data);
        }

        /// <summary>
        /// Save animation project to .vmsanim file in binary format
        /// Binary format: animation steps only (8 bytes per step)
        /// File is always exactly 4096 bytes (padded with 0x00)
        /// </summary>
        /// <param name="filePath">Path to save the file</param>
        /// <param name="panelRows">Panel rows (kept for API compatibility, not written to file)</param>
        /// <param name="panelCols">Panel columns (kept for API compatibility, not written to file)</param>
        public void SaveToFile(string filePath, int panelRows, int panelCols)
        {
            // File is always exactly 4096 bytes
            byte[] fileData = new byte[VmsConstants.MAX_ANIMATION_SIZE];

            // Write animation steps (8 bytes each) starting at offset 0
            for (int i = 0; i < steps.Count; i++)
            {
                byte[] stepBytes = steps[i].ToBytes();
                Array.Copy(stepBytes, 0, fileData, i * VmsConstants.ANIMATION_STEP_SIZE, VmsConstants.ANIMATION_STEP_SIZE);
            }

            // Remaining bytes are already 0x00 (default initialization)
            // This pads the file to exactly 4096 bytes

            // Write to file
            File.WriteAllBytes(filePath, fileData);
        }

        /// <summary>
        /// Load animation project from .vmsanim file in binary format
        /// Binary format: animation steps only (8 bytes per step), no header
        /// File is always exactly 4096 bytes
        /// Steps are read until a step with StepType == 0x00 is found (indicates end of animation)
        /// Panel dimensions use sensible defaults (32 rows, 96 cols)
        /// </summary>
        public AnimationProject LoadFromFile(string filePath)
        {
            try
            {
                byte[] fileData = File.ReadAllBytes(filePath);

                // Validate file size (must be exactly 4096 bytes)
                if (fileData.Length != VmsConstants.MAX_ANIMATION_SIZE)
                    throw new InvalidOperationException($"Invalid animation file: expected {VmsConstants.MAX_ANIMATION_SIZE} bytes, got {fileData.Length} bytes");

                // Create project with sensible defaults
                var project = new AnimationProject
                {
                    PanelRows = 32,  // Default panel rows
                    PanelCols = 96,  // Default panel columns
                    Version = 1
                };

                // Read animation steps until we find a step with StepType == 0x00 (end of animation)
                steps.Clear();
                for (int i = 0; i < VmsConstants.MAX_ANIMATION_STEPS; i++)
                {
                    byte[] stepBytes = new byte[VmsConstants.ANIMATION_STEP_SIZE];
                    Array.Copy(fileData, i * VmsConstants.ANIMATION_STEP_SIZE, stepBytes, 0, VmsConstants.ANIMATION_STEP_SIZE);

                    // Check if StepType is 0x00 (end of animation)
                    if (stepBytes[0] == 0x00)
                        break;

                    var step = AnimationStep.FromBytes(stepBytes);
                    steps.Add(step);

                    // Also add to project for consistency
                    project.Steps.Add(AnimationStepData.FromAnimationStep(step));
                }

                return project;
            }
            catch (FileNotFoundException ex)
            {
                throw new FileNotFoundException($"Animation file not found: {filePath}", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new UnauthorizedAccessException($"Access denied to file: {filePath}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Invalid animation file format: {ex.Message}", ex);
            }
        }
    }
}
