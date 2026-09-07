using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Protocol;
using System.Threading;
using System.Threading.Tasks;

namespace Mady
{

    public partial class Form3 : Form
    {
        private int temperature;
        private string mode;
        private string waterStatus;
        private bool isHeatingOn;
        private string volumeLevel;
        private IMqttClient mqttClient;

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
        int nLeftRect,     // x-coordinate of upper-left corner
        int nTopRect,      // y-coordinate of upper-left corner
        int nRightRect,    // x-coordinate of lower-right corner
        int nBottomRect,   // y-coordinate of lower-right corner
        int nWidthEllipse, // width of ellipse
        int nHeightEllipse // height of ellipse
        );

        public Form3(IMqttClient client)
        {
            InitializeComponent();

            mqttClient = client;

            this.FormBorderStyle = FormBorderStyle.None;
            this.Region = Region.FromHrgn(
                CreateRoundRectRgn(0, 0, Width, Height, 30, 30));

            LoadSettings();
            UpdateDisplay();
        }


        private void UpdateDisplay()
        {
            lbltemp.Text = $"{temperature}°C\n";
            lblTemperature.Text = $"Mode: {mode}\n" +
                                  $"Water: {waterStatus}\n" +
                                  $"Volume: {volumeLevel}";
        }
        
        private void LoadSettings()
        {
            temperature = Properties.Settings.Default.Temperature;
            mode = Properties.Settings.Default.Mode;
            waterStatus = Properties.Settings.Default.WaterStatus;
            isHeatingOn = Properties.Settings.Default.HeatingOn;
            volumeLevel = Properties.Settings.Default.VolumeLevel;
        }

        private void SaveSettings()
        {
            Properties.Settings.Default.Temperature = temperature;
            Properties.Settings.Default.Mode = mode;
            Properties.Settings.Default.WaterStatus = waterStatus;
            Properties.Settings.Default.HeatingOn = isHeatingOn;
            Properties.Settings.Default.VolumeLevel = volumeLevel;
            Properties.Settings.Default.Save();
        }

        private async void pictureBox1_Click(object sender, EventArgs e)
        {
            if (temperature < 30)
            {
                temperature++;

                SaveSettings();
                UpdateDisplay();

                await PublishMessage(
                    "home/heating/temperature",
                    temperature.ToString());
            }
        }

        private async void pictureBox2_Click(object sender, EventArgs e)
        {
            if (temperature > 10)
            {
                temperature--;

                SaveSettings();
                UpdateDisplay();

                await PublishMessage(
                    "home/heating/temperature",
                    temperature.ToString());
            }
        }

        private async void pictureBox4_Click(object sender, EventArgs e)
        {
            isHeatingOn = !isHeatingOn;

            waterStatus = isHeatingOn ? "ON" : "OFF";

            SaveSettings();
            UpdateDisplay();

            await PublishMessage(
                "home/heating/power",
                isHeatingOn ? "ON" : "OFF");

            MessageBox.Show(
                $"Heat is {(isHeatingOn ? "ON" : "OFF")}\nWater is {waterStatus}");
        }

        private async void Waterbtn_Click(object sender, EventArgs e)
        {
            waterStatus =
                (waterStatus == "OFF") ? "ON" : "OFF";

            SaveSettings();
            UpdateDisplay();

            await PublishMessage(
                "home/heating/water",
                waterStatus);

            MessageBox.Show(
                $"Warm Water is {waterStatus}");
        }

        private async void Modebtn_Click(object sender, EventArgs e)
        {
            if (mode == "Cold")
                mode = "Auto";
            else if (mode == "Auto")
                mode = "Heat";
            else if (mode == "Heat")
                mode = "Dry";
            else
                mode = "Cold";

            SaveSettings();
            UpdateDisplay();

            await PublishMessage(
                "home/heating/mode",
                mode);
        }

        private async void pictureBox3_Click(object sender, EventArgs e)
        {
            if (volumeLevel == "Low")
                volumeLevel = "Medium";
            else if (volumeLevel == "Medium")
                volumeLevel = "High";
            else if (volumeLevel == "High")
                volumeLevel = "Quiet";
            else
                volumeLevel = "Low";

            SaveSettings();
            UpdateDisplay();

            await PublishMessage(
                "home/heating/fan",
                volumeLevel);
        }

        private void Exitlbl_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async Task PublishMessage(string topic, string message)
        {
            try
            {
                if (mqttClient == null || !mqttClient.IsConnected)
                    return;

                var mqttMessage = new MqttApplicationMessageBuilder()
                    .WithTopic(topic)
                    .WithPayload(message)
                    .WithQualityOfServiceLevel(
                        MqttQualityOfServiceLevel.AtLeastOnce)
                    .Build();

                await mqttClient.PublishAsync(
                    mqttMessage,
                    CancellationToken.None);

                Console.WriteLine(
                    $"MQTT -> {topic} : {message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }


}