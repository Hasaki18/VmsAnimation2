using System.Net.Sockets;
using Modbus.Device;
using VMS_Controller.Models;
using System.IO;

namespace VMS_Controller.Services
{
    public class ModbusService : IDisposable
    {
        private TcpClient? tcpClient;
        private IModbusMaster? modbusMaster;
        private string ipAddress = string.Empty;
        private int port;
        private bool isConnected;
        private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);

        public event EventHandler<string>? LogMessage;
        public bool IsConnected => isConnected && tcpClient != null && tcpClient.Connected;

        // Baðlantý Kurma
        public async Task<bool> ConnectAsync(string ip, int tcpPort)
        {
            await _lock.WaitAsync();
            try
            {
                CleanUp();
                ipAddress = ip;
                port = tcpPort;

                tcpClient = new TcpClient
                {
                    SendTimeout = 8000,
                    ReceiveTimeout = 8000
                };

                await tcpClient.ConnectAsync(ip, tcpPort);

                var stream = tcpClient.GetStream();
                stream.ReadTimeout = 8000;
                stream.WriteTimeout = 8000;

                modbusMaster = ModbusIpMaster.CreateIp(tcpClient);
                isConnected = true;
                Log($"Baðlandý: {ip}:{tcpPort}");
                return true;
            }
            catch (Exception ex)
            {
                Log($"Baðlantý hatasý: {ex.Message}");
                isConnected = false;
                return false;
            }
            finally
            {
                _lock.Release();
            }
        }

        public void Disconnect()
        {
            try { _lock.Wait(500); CleanUp(); }
            catch { }
            finally { if (_lock.CurrentCount == 0) _lock.Release(); }
        }

        private void CleanUp()
        {
            try { modbusMaster?.Dispose(); tcpClient?.Close(); tcpClient?.Dispose(); } catch { }
            isConnected = false;
        }

        // Standart Modbus Okuma (FC3)
        public async Task<ushort[]> ReadHoldingRegistersAsync(ushort startAddress, ushort count)
        {
            await _lock.WaitAsync();
            try { return await modbusMaster!.ReadHoldingRegistersAsync(VmsConstants.MODBUS_SLAVE_ID, startAddress, count); }
            finally { _lock.Release(); }
        }

        public async Task WriteSingleRegisterAsync(ushort address, ushort value)
        {
            await _lock.WaitAsync();
            try { await modbusMaster!.WriteSingleRegisterAsync(VmsConstants.MODBUS_SLAVE_ID, address, value); }
            finally { _lock.Release(); }
        }

        // --- DOSYA OKUMA (FC20) - ÇOKLU DOSYA DESTEKLÝ ---
        public async Task<ushort[]> ReadFileRecordAsync(ushort fileNo, ushort recordNo, ushort recordCount)
        {
            // Cihazý yormamak için 32 register (64 byte) paketler halinde okuyalým
            const int CHUNK_SIZE = 32;
            ushort[] fullData = new ushort[recordCount];

            for (int i = 0; i < recordCount; i += CHUNK_SIZE)
            {
                // Kalan miktarý hesapla
                int currentCount = Math.Min(CHUNK_SIZE, recordCount - i);

                // Þu anki kayýt ve dosya numarasýný hesapla
                int absRecordNo = recordNo + i;
                ushort currentFile = (ushort)(fileNo + (absRecordNo / VmsConstants.RECORDS_PER_FILE));
                ushort currentRec = (ushort)(absRecordNo % VmsConstants.RECORDS_PER_FILE);

                // Log ekleyelim ki hangi dosyayý okuduðunu görün
                // (Sadece dosya deðiþtiðinde log basmak mantýklý olur ama þimdilik hepsini görelim)
                // Log($"Okunuyor: File {currentFile}, Rec {currentRec} ({currentCount} adet)");

                // Okuma iþlemini yap (Hata olursa exception fýrlatýr)
                ushort[] chunk = await ReadChunkWithRetryAsync(currentFile, currentRec, (ushort)currentCount);

                // Ana diziye kopyala
                Array.Copy(chunk, 0, fullData, i, chunk.Length);
            }

            return fullData;
        }

        private async Task<ushort[]> ReadChunkWithRetryAsync(ushort fileNo, ushort recordNo, ushort count)
        {
            int retry = 0;
            while (retry < 3)
            {
                await _lock.WaitAsync();
                try
                {
                    if (!IsConnected) await ReconnectInternalAsync();

                    var stream = tcpClient!.GetStream();

                    // FC20 Request
                    byte byteCount = 7;
                    List<byte> req = new List<byte>();
                    ushort tId = (ushort)DateTime.Now.Ticks;
                    req.Add((byte)(tId >> 8)); req.Add((byte)(tId & 0xFF)); // TID
                    req.Add(0); req.Add(0); // PID
                    req.Add(0); req.Add((byte)(byteCount + 2)); // Length
                    req.Add(VmsConstants.MODBUS_SLAVE_ID); // UID
                    req.Add(0x14); // FC20
                    req.Add(byteCount);
                    req.Add(0x06);
                    req.Add((byte)(fileNo >> 8)); req.Add((byte)(fileNo & 0xFF));
                    req.Add((byte)(recordNo >> 8)); req.Add((byte)(recordNo & 0xFF));
                    req.Add((byte)(count >> 8)); req.Add((byte)(count & 0xFF));

                    await stream.WriteAsync(req.ToArray(), 0, req.Count);
                    await stream.FlushAsync();

                    // Response Header
                    byte[] header = new byte[9];
                    await ReadExactAsync(stream, header, 9);

                    if (header[7] > 0x80) throw new Exception($"Modbus Error FC={header[7]:X2}");

                    int len = header[8];
                    byte[] data = new byte[len];
                    await ReadExactAsync(stream, data, len);

                    // data[0]=SubLen, data[1]=RefType, data[2]...=Data
                    int dataBytes = data[0];
                    ushort[] values = new ushort[dataBytes / 2];
                    for (int k = 0; k < values.Length; k++)
                    {
                        values[k] = (ushort)((data[2 + k * 2] << 8) | data[2 + k * 2 + 1]);
                    }
                    return values;
                }
                catch (Exception ex)
                {
                    retry++;
                    // Hata detayýný loga basalým
                    Log($"Hata (Deneme {retry}/3) - File:{fileNo} Rec:{recordNo} -> {ex.Message}");
                    CleanUp(); // Baðlantýyý sýfýrla
                    await Task.Delay(500); // Biraz bekle
                }
                finally
                {
                    _lock.Release();
                }
            }
            throw new Exception($"Okuma baþarýsýz: File {fileNo}, Rec {recordNo}");
        }

        // --- DOSYA YAZMA (FC21) ---
        public async Task WriteFileRecordAsync(ushort fileNo, ushort recordNo, ushort[] records)
        {
            const int CHUNK_SIZE = 32;
            for (int i = 0; i < records.Length; i += CHUNK_SIZE)
            {
                int currentCount = Math.Min(CHUNK_SIZE, records.Length - i);
                int absRecordNo = recordNo + i;
                ushort currentFile = (ushort)(fileNo + (absRecordNo / VmsConstants.RECORDS_PER_FILE));
                ushort currentRec = (ushort)(absRecordNo % VmsConstants.RECORDS_PER_FILE);

                ushort[] chunk = new ushort[currentCount];
                Array.Copy(records, i, chunk, 0, currentCount);

                await WriteChunkAsync(currentFile, currentRec, chunk);
            }
        }

        private async Task WriteChunkAsync(ushort fileNo, ushort recordNo, ushort[] data)
        {
            await _lock.WaitAsync();
            try
            {
                if (!IsConnected) await ReconnectInternalAsync();
                var stream = tcpClient!.GetStream();

                byte byteCount = (byte)(7 + data.Length * 2);
                List<byte> req = new List<byte>();
                req.Add(0); req.Add(0); req.Add(0); req.Add(0);
                req.Add(0); req.Add((byte)(byteCount + 2));
                req.Add(VmsConstants.MODBUS_SLAVE_ID);
                req.Add(0x15); // FC21
                req.Add(byteCount); req.Add(0x06);
                req.Add((byte)(fileNo >> 8)); req.Add((byte)(fileNo & 0xFF));
                req.Add((byte)(recordNo >> 8)); req.Add((byte)(recordNo & 0xFF));
                req.Add((byte)(data.Length >> 8)); req.Add((byte)(data.Length & 0xFF));

                foreach (var w in data) { req.Add((byte)(w >> 8)); req.Add((byte)(w & 0xFF)); }

                await stream.WriteAsync(req.ToArray(), 0, req.Count);

                byte[] header = new byte[8];
                await ReadExactAsync(stream, header, 8);
                int len = (header[4] << 8) | header[5];
                if (len > 2)
                {
                    byte[] dump = new byte[len - 2];
                    await ReadExactAsync(stream, dump, dump.Length);
                }
            }
            finally { _lock.Release(); }
        }

        private async Task ReconnectInternalAsync()
        {
            CleanUp();
            if (!string.IsNullOrEmpty(ipAddress))
            {
                tcpClient = new TcpClient { SendTimeout = 8000, ReceiveTimeout = 8000 };
                await tcpClient.ConnectAsync(ipAddress, port);
                modbusMaster = ModbusIpMaster.CreateIp(tcpClient);
                isConnected = true;
            }
        }

        private async Task ReadExactAsync(NetworkStream stream, byte[] buffer, int size)
        {
            int r = 0;
            while (r < size)
            {
                int read = await stream.ReadAsync(buffer, r, size - r);
                if (read == 0) throw new IOException("Baðlantý koptu");
                r += read;
            }
        }

        public async Task EraseFileAsync(ushort fileNo)
        {
            await WriteSingleRegisterAsync(VmsConstants.REG_ERASE_FILE_NO, fileNo);
            await WriteSingleRegisterAsync(VmsConstants.REG_ERASE_COMMAND, VmsConstants.ERASE_COMMAND_VALUE);
            await Task.Delay(500);
        }

        private void Log(string msg) => LogMessage?.Invoke(this, $"[Modbus] {msg}");
        public void Dispose() { Disconnect(); _lock.Dispose(); }
    }
}