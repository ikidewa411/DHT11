using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Text.RegularExpressions;
using System.Globalization;

namespace ARDUINO_DHT11
{
    public partial class Form1 : Form
    {
        string sDatamasuk;
        private string sNamePort;
        private double? lastTemperature;
        private double? lastHumidity;

        public Form1()
        {
            InitializeComponent();
            // Konfigurasi (chart removed — control was removed from the Designer)
            try
            {
                string[] ports = System.IO.Ports.SerialPort.GetPortNames();
                comboBox1.Items.AddRange(ports);
                if (ports.Length > 0)
                {
                    comboBox1.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saat memuat port: " + ex.Message);
            }
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen)
            {
                MessageBox.Show("Port sudah terhubung.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            sNamePort = comboBox1.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(sNamePort))
            {
                MessageBox.Show("Silakan pilih Port COM terlebih dahulu.");
                return;
            }

            try
            {
                serialPort1.PortName = sNamePort;
                serialPort1.BaudRate = 9600;
                serialPort1.Open();
                MessageBox.Show($"Berhasil terhubung ke {sNamePort}", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                comboBox1.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal membuka port: {ex.Message}", "Error Koneksi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SerialPort1_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            // Read the full incoming line
            string line;
            try
            {
                line = serialPort1.ReadLine().Trim();
            }
            catch
            {
                return;
            }

            sDatamasuk = line;

            // Try to extract numbers from the line. Accept common formats:
            // examples: "25.4,60.1"  "Temp:25.4 Hum:60.1"  "25 60"
            var matches = Regex.Matches(line, @"-?\d+(\.\d+)?");
            if (matches.Count >= 2)
            {
                double t, h;
                double.TryParse(matches[0].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out t);
                double.TryParse(matches[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out h);
                lastTemperature = t;
                lastHumidity = h;
            }
            else if (matches.Count == 1)
            {
                double t;
                double.TryParse(matches[0].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out t);
                lastTemperature = t;
                lastHumidity = null;
            }
            else
            {
                lastTemperature = null;
                lastHumidity = null;
            }

            this.Invoke(new EventHandler(TampilkanData));
        }

        private void TampilkanData(object sender, EventArgs e)
        {
            if (lastTemperature.HasValue && lastHumidity.HasValue)
            {
                richTextBox1.AppendText($"Suhu: {lastTemperature.Value:0.0} °C, Kelembapan: {lastHumidity.Value:0.0} %{Environment.NewLine}");
            }
            else if (lastTemperature.HasValue)
            {
                richTextBox1.AppendText($"Suhu: {lastTemperature.Value:0.0} °C{Environment.NewLine}");
            }
            else
            {
                richTextBox1.AppendText("" + sDatamasuk + Environment.NewLine);
            }
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen)
                serialPort1.Close();

            comboBox1.Enabled = true;

            // chart removed
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                    sfd.FileName = "DHT11_data_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    // Save the textual display with a header timestamp
                    var sb = new StringBuilder();
                    sb.AppendLine("DHT11 Data Export");
                    sb.AppendLine("Exported: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    sb.AppendLine();
                    sb.AppendLine(richTextBox1.Text.Trim());

                    System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                }
                MessageBox.Show("Data saved successfully.", "INFO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex3)
            {
                MessageBox.Show(ex3.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}