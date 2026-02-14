namespace VMS_Controller.Models
{
    /// <summary>
    /// Device settings model
    /// </summary>
    public class DeviceSettings
    {
        public byte[] EthIp { get; set; } = new byte[4];
        public ushort TcpPort { get; set; }
        public ushort PixelRows { get; set; }
        public ushort PixelCols { get; set; }
        public byte WorkMode { get; set; } // 0=Offline, 1=Online

        public string GetIpString()
        {
            return $"{EthIp[0]}.{EthIp[1]}.{EthIp[2]}.{EthIp[3]}";
        }

        public void SetIpFromString(string ipString)
        {
            var parts = ipString.Split('.');
            if (parts.Length != 4)
                throw new ArgumentException("Invalid IP address format");

            for (int i = 0; i < 4; i++)
            {
                EthIp[i] = byte.Parse(parts[i]);
            }
        }

        public string GetWorkModeString()
        {
            return WorkMode == 0 ? "Offline" : "Online";
        }
    }
}
