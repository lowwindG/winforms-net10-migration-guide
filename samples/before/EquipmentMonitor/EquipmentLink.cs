using System;
using System.Configuration;
using System.IO;
using System.IO.Ports;

namespace EquipmentMonitor
{
    /// <summary>
    /// Talks to a device over a serial port and writes a simple text log.
    /// Typical of shop-floor WinForms tools: SerialPort + App.config + a log folder.
    /// </summary>
    public sealed class EquipmentLink : IDisposable
    {
        private readonly SerialPort _port;
        private readonly string _logFolder;

        public event EventHandler<string> LineReceived;

        public EquipmentLink(string portName, int baudRate)
        {
            _port = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One);
            _port.NewLine = "\r\n";
            _port.DataReceived += OnDataReceived;

            // Classic .NET Framework way to read <appSettings>.
            _logFolder = ConfigurationManager.AppSettings["LogFolder"] ?? "Logs";
        }

        public bool IsOpen
        {
            get { return _port.IsOpen; }
        }

        public void Open()
        {
            Directory.CreateDirectory(_logFolder);
            _port.Open();
        }

        public void Close()
        {
            if (_port.IsOpen) _port.Close();
        }

        public void Send(string command)
        {
            _port.WriteLine(command);
            WriteLog("TX " + command);
        }

        private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string line = _port.ReadExisting();
            WriteLog("RX " + line.TrimEnd());
            EventHandler<string> handler = LineReceived;
            if (handler != null) handler(this, line);
        }

        private void WriteLog(string text)
        {
            string file = Path.Combine(_logFolder, DateTime.Now.ToString("yyyyMMdd") + ".log");
            File.AppendAllText(file, DateTime.Now.ToString("HH:mm:ss.fff") + " " + text + Environment.NewLine);
        }

        public void Dispose()
        {
            Close();
            _port.Dispose();
        }
    }
}
