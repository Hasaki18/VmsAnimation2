namespace VMS_Controller.Models
{
    /// <summary>
    /// Represents a single animation step (8 bytes)
    /// </summary>
    public class AnimationStep
    {
        public byte StepType { get; set; }
        public ushort FileNo { get; set; }      // For STEP_TYPE_SHOW_IMAGE
        public ushort RecordNo { get; set; }    // For STEP_TYPE_SHOW_IMAGE
        public uint DelayMs { get; set; }       // For STEP_TYPE_DELAY
        public ushort FlashCount { get; set; }  // For STEP_TYPE_FLASH
        public ushort GotoIndex { get; set; }   // For STEP_TYPE_GOTO

        /// <summary>
        /// Serialize the animation step to 8 bytes
        /// </summary>
        public byte[] ToBytes()
        {
            byte[] data = new byte[8];
            data[0] = StepType;

            switch (StepType)
            {
                case VmsConstants.STEP_TYPE_SHOW_IMAGE:
                    // [0x01] [FileNo MSB] [FileNo LSB] [RecordNo MSB] [RecordNo LSB] [0x00] [0x00] [0x00]
                    data[1] = (byte)(FileNo >> 8);
                    data[2] = (byte)(FileNo & 0xFF);
                    data[3] = (byte)(RecordNo >> 8);
                    data[4] = (byte)(RecordNo & 0xFF);
                    break;

                case VmsConstants.STEP_TYPE_DELAY:
                    // [0x02] [Tdelay MSB] [Tdelay] [Tdelay] [Tdelay LSB] [0x00] [0x00] [0x00]
                    data[1] = (byte)((DelayMs >> 24) & 0xFF);
                    data[2] = (byte)((DelayMs >> 16) & 0xFF);
                    data[3] = (byte)((DelayMs >> 8) & 0xFF);
                    data[4] = (byte)(DelayMs & 0xFF);
                    break;

                case VmsConstants.STEP_TYPE_FLASH:
                    // [0x03] [FlashSayısı MSB] [FlashSayısı LSB] [0x00] [0x00] [0x00] [0x00] [0x00]
                    data[1] = (byte)(FlashCount >> 8);
                    data[2] = (byte)(FlashCount & 0xFF);
                    break;

                case VmsConstants.STEP_TYPE_CLEAR_SCREEN:
                    // [0x04] [0x00] [0x00] [0x00] [0x00] [0x00] [0x00] [0x00]
                    // All zeros except type byte
                    break;

                case VmsConstants.STEP_TYPE_GOTO:
                    // [0x05] [İndeks MSB] [İndeks LSB] [0x00] [0x00] [0x00] [0x00] [0x00]
                    data[1] = (byte)(GotoIndex >> 8);
                    data[2] = (byte)(GotoIndex & 0xFF);
                    break;
            }

            return data;
        }

        /// <summary>
        /// Deserialize 8 bytes to an animation step
        /// </summary>
        public static AnimationStep FromBytes(byte[] data)
        {
            if (data.Length != 8)
                throw new ArgumentException("Animation step must be 8 bytes");

            var step = new AnimationStep
            {
                StepType = data[0]
            };

            switch (step.StepType)
            {
                case VmsConstants.STEP_TYPE_SHOW_IMAGE:
                    step.FileNo = (ushort)((data[1] << 8) | data[2]);
                    step.RecordNo = (ushort)((data[3] << 8) | data[4]);
                    break;

                case VmsConstants.STEP_TYPE_DELAY:
                    step.DelayMs = (uint)((data[1] << 24) | (data[2] << 16) | (data[3] << 8) | data[4]);
                    break;

                case VmsConstants.STEP_TYPE_FLASH:
                    step.FlashCount = (ushort)((data[1] << 8) | data[2]);
                    break;

                case VmsConstants.STEP_TYPE_CLEAR_SCREEN:
                    // No additional data
                    break;

                case VmsConstants.STEP_TYPE_GOTO:
                    step.GotoIndex = (ushort)((data[1] << 8) | data[2]);
                    break;
            }

            return step;
        }

        /// <summary>
        /// Get a human-readable string for the step type
        /// </summary>
        public string GetTypeName()
        {
            return StepType switch
            {
                VmsConstants.STEP_TYPE_SHOW_IMAGE => "Resim Ekle",
                VmsConstants.STEP_TYPE_DELAY => "Bekleme Ekle",
                VmsConstants.STEP_TYPE_FLASH => "Flash Ekle",
                VmsConstants.STEP_TYPE_CLEAR_SCREEN => "Ekranı Temizle",
                VmsConstants.STEP_TYPE_GOTO => "Animasyona Git",
                _ => "Bilinmeyen"
            };
        }

        /// <summary>
        /// Get a human-readable string for the step parameters
        /// </summary>
        public string GetParametersString()
        {
            return StepType switch
            {
                VmsConstants.STEP_TYPE_SHOW_IMAGE => $"File={FileNo}, Rec={RecordNo}",
                VmsConstants.STEP_TYPE_DELAY => $"{DelayMs} ms",
                VmsConstants.STEP_TYPE_FLASH => $"{FlashCount} kere",
                VmsConstants.STEP_TYPE_CLEAR_SCREEN => "-",
                VmsConstants.STEP_TYPE_GOTO => $"İndeks={GotoIndex}",
                _ => "?"
            };
        }

        /// <summary>
        /// Get hex representation of the step
        /// </summary>
        public string GetHexString()
        {
            var bytes = ToBytes();
            return BitConverter.ToString(bytes).Replace("-", " ");
        }
    }
}
