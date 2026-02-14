using System.Text.Json.Serialization;

namespace VMS_Controller.Models
{
    /// <summary>
    /// Represents an animation project that can be saved/loaded as .vmsanim file
    /// </summary>
    public class AnimationProject
    {
        /// <summary>
        /// Panel dimensions (rows)
        /// </summary>
        [JsonPropertyName("panelRows")]
        public int PanelRows { get; set; }

        /// <summary>
        /// Panel dimensions (columns)
        /// </summary>
        [JsonPropertyName("panelCols")]
        public int PanelCols { get; set; }

        /// <summary>
        /// Animation steps
        /// </summary>
        [JsonPropertyName("steps")]
        public List<AnimationStepData> Steps { get; set; } = new List<AnimationStepData>();

        /// <summary>
        /// File format version for future compatibility
        /// </summary>
        [JsonPropertyName("version")]
        public int Version { get; set; } = 1;
    }

    /// <summary>
    /// Serializable animation step data
    /// </summary>
    public class AnimationStepData
    {
        [JsonPropertyName("type")]
        public byte Type { get; set; }

        [JsonPropertyName("fileNo")]
        public ushort? FileNo { get; set; }

        [JsonPropertyName("recordNo")]
        public ushort? RecordNo { get; set; }

        [JsonPropertyName("delayMs")]
        public uint? DelayMs { get; set; }

        [JsonPropertyName("flashCount")]
        public ushort? FlashCount { get; set; }

        [JsonPropertyName("gotoIndex")]
        public ushort? GotoIndex { get; set; }

        /// <summary>
        /// Convert from AnimationStep to AnimationStepData
        /// </summary>
        public static AnimationStepData FromAnimationStep(AnimationStep step)
        {
            var data = new AnimationStepData { Type = step.StepType };

            switch (step.StepType)
            {
                case VmsConstants.STEP_TYPE_SHOW_IMAGE:
                    data.FileNo = step.FileNo;
                    data.RecordNo = step.RecordNo;
                    break;
                case VmsConstants.STEP_TYPE_DELAY:
                    data.DelayMs = step.DelayMs;
                    break;
                case VmsConstants.STEP_TYPE_FLASH:
                    data.FlashCount = step.FlashCount;
                    break;
                case VmsConstants.STEP_TYPE_GOTO:
                    data.GotoIndex = step.GotoIndex;
                    break;
            }

            return data;
        }

        /// <summary>
        /// Convert to AnimationStep
        /// </summary>
        public AnimationStep ToAnimationStep()
        {
            var step = new AnimationStep { StepType = Type };

            switch (Type)
            {
                case VmsConstants.STEP_TYPE_SHOW_IMAGE:
                    step.FileNo = FileNo ?? 0;
                    step.RecordNo = RecordNo ?? 0;
                    break;
                case VmsConstants.STEP_TYPE_DELAY:
                    step.DelayMs = DelayMs ?? 0;
                    break;
                case VmsConstants.STEP_TYPE_FLASH:
                    step.FlashCount = FlashCount ?? 0;
                    break;
                case VmsConstants.STEP_TYPE_GOTO:
                    step.GotoIndex = GotoIndex ?? 0;
                    break;
            }

            return step;
        }
    }
}
