using System;
using System.Windows.Forms;
using EquipmentMonitor.Properties;

namespace EquipmentMonitor
{
    public partial class MainForm : Form
    {
        private EquipmentLink _link;

        public MainForm()
        {
            InitializeComponent();
            txtPort.Text = Settings.Default.PortName;
            txtBaud.Text = Settings.Default.BaudRate.ToString();
        }

        private void menuConnect_Click(object sender, EventArgs e)
        {
            int baud;
            if (!int.TryParse(txtBaud.Text, out baud))
            {
                MessageBox.Show(this, "Baud rate must be a number.");
                return;
            }

            _link = new EquipmentLink(txtPort.Text, baud);
            _link.LineReceived += (s, line) => BeginInvoke(new Action(() => lstLog.Items.Add(line.TrimEnd())));
            try
            {
                _link.Open();
                lblStatus.Text = "Connected: " + txtPort.Text;
                Settings.Default.PortName = txtPort.Text;
                Settings.Default.BaudRate = baud;
                Settings.Default.Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Connect failed");
            }
        }

        private void menuDisconnect_Click(object sender, EventArgs e)
        {
            if (_link != null) _link.Close();
            lblStatus.Text = "Disconnected";
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (_link == null || !_link.IsOpen) return;
            _link.Send(txtCommand.Text);
        }

        private void menuClearLog_Click(object sender, EventArgs e)
        {
            lstLog.Items.Clear();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_link != null) _link.Dispose();
            base.OnFormClosed(e);
        }
    }
}
