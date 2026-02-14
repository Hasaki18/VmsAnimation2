namespace VMS_Controller.Models
{
    /// <summary>
    /// VMS register addresses and constants
    /// </summary>
    public static class VmsConstants
    {
        // Device Settings Registers
        public const ushort REG_ETH_IP_0_1 = 0x39;      // HIGH=eth_ip[0], LOW=eth_ip[1]
        public const ushort REG_ETH_IP_2_3 = 0x3A;      // HIGH=eth_ip[2], LOW=eth_ip[3]
        public const ushort REG_ETH_TCP_PORT = 0x3F;    // HIGH=port_high, LOW=port_low
        public const ushort REG_PIXEL_ROWS = 0x33;      // HIGH=rows_high, LOW=rows_low
        public const ushort REG_PIXEL_COLS = 0x34;      // HIGH=cols_high, LOW=cols_low
        public const ushort REG_WORK_MODE = 0x35;       // HIGH=mode (0=Offline, 1=Online), LOW=dummy

        // File Erase Registers
        public const ushort REG_ERASE_FILE_NO = 50;     // REG50: File number to erase
        public const ushort REG_ERASE_COMMAND = 51;     // REG51: Write 0x55AA to erase
        public const ushort ERASE_COMMAND_VALUE = 0x55AA;

        // File Memory Structure
        public const int SECTOR_SIZE = 4096;            // 4096 bytes per sector
        public const int RECORDS_PER_FILE = 2048;       // 2048 records per file
        public const int TOTAL_FILES = 4096;            // Total number of files
        public const int FLASH_SIZE = 16 * 1024 * 1024; // 16MB Flash

        // File Number Ranges
        public const int FILE_DEVICE_SETTINGS_START = 0;
        public const int FILE_DEVICE_SETTINGS_END = 1;
        public const int FILE_RESERVED_1 = 2;
        public const int FILE_ANIMATION = 3;
        public const int FILE_RESERVED_START = 4;
        public const int FILE_RESERVED_END = 15;
        public const int FILE_IMAGE_START = 16;
        public const int FILE_IMAGE_END = 4015;
        public const int FILE_ERROR_LOG_START = 4016;
        public const int FILE_ERROR_LOG_END = 4031;
        public const int FILE_ONLINE_IMAGE_START = 4032;
        public const int FILE_ONLINE_IMAGE_END = 4095;

        // Convenience aliases for image file range
        public const int MIN_IMAGE_FILE_NO = FILE_IMAGE_START;
        public const int MAX_IMAGE_FILE_NO = FILE_IMAGE_END;
        public const int DEFAULT_FILE_GAP = 0;  // Default gap between consecutive images (0 = sequential packing)
        
        // Record Number Range
        public const int MIN_RECORD_NO = 0;
        public const int MAX_RECORD_NO = 2047;  // 2048 records per file (0-2047)

        // Panel Dimension Limits
        public const int MIN_ROWS = 8;
        public const int MAX_ROWS = 128;
        public const int MIN_COLS = 16;
        public const int MAX_COLS = 512;

        // Animation Constants
        public const int MAX_ANIMATION_STEPS = 512;
        public const int ANIMATION_STEP_SIZE = 8;       // 8 bytes per step
        public const int MAX_ANIMATION_SIZE = MAX_ANIMATION_STEPS * ANIMATION_STEP_SIZE; // 4096 bytes

        // Animation Step Types
        public const byte STEP_TYPE_SHOW_IMAGE = 0x01;
        public const byte STEP_TYPE_DELAY = 0x02;
        public const byte STEP_TYPE_FLASH = 0x03;
        public const byte STEP_TYPE_CLEAR_SCREEN = 0x04;
        public const byte STEP_TYPE_GOTO = 0x05;

        // Modbus Settings
        public const byte MODBUS_SLAVE_ID = 1;
        public const int MODBUS_TIMEOUT_MS = 5000;
        public const int MODBUS_READ_WRITE_TIMEOUT_MS = 3000;
        public const int MAX_RECORDS_PER_REQUEST = 120; // PDU limit

        // Image Conversion
        public const int BRIGHTNESS_THRESHOLD = 128;    // Brightness threshold for monochrome conversion

        // Image Record Status Values
        public const string IMAGE_STATUS_OK = "OK";
        public const string IMAGE_STATUS_COLLISION = "Çakışma";
        public const string IMAGE_STATUS_ERROR = "Error";
    }
}
