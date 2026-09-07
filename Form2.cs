using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Protocol;

namespace Mady
{
    public partial class Form2 : Form
    {
        private IMqttClient mqttClient;

        public Form2(IMqttClient client)
        {
            InitializeComponent();

            mqttClient = client;

            this.Load += Form2_Load;
            this.FormClosing += Form2_FormClosing;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                if (control is PictureBox lamp &&
                    lamp != Map &&
                    lamp != IotLogo)
                {
                    lamp.Click += pictureBoxLamp_Click;
                    lamp.SizeMode = PictureBoxSizeMode.StretchImage;

                    string lampName = lamp.Name;

                    string savedState =
                        Properties.Settings.Default[lampName]?.ToString()
                        ?? "off";

                    lamp.Image = Image.FromFile(
                        savedState == "on"
                        ? "light_on.jpg"
                        : "light_off.jpg");

                    lamp.Tag = savedState;
                }
            }
        }

        private async void pictureBoxLamp_Click(object sender, EventArgs e)
        {
            if (sender is PictureBox lamp)
            {
                string rawRoom =
                    lamp.Name.Replace("lamp", "");

                string roomName =
                    System.Text.RegularExpressions.Regex.Replace(
                        rawRoom,
                        "([a-z])([A-Z])",
                        "$1 $2");

                string roomTopic =
                    rawRoom.ToLower();

                if (lamp.Tag.ToString() == "off")
                {
                    lamp.Image = Image.FromFile("light_on.jpg");
                    lamp.Tag = "on";

                    await PublishMessage(
                        $"home/lights/{roomTopic}",
                        "ON");

                    MessageBox.Show(
                        $"{roomName}'s light is ON!",
                        "Light Status",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    lamp.Image = Image.FromFile("light_off.jpg");
                    lamp.Tag = "off";

                    await PublishMessage(
                        $"home/lights/{roomTopic}",
                        "OFF");

                    MessageBox.Show(
                        $"{roomName}'s light is OFF!",
                        "Light Status",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private async Task PublishMessage(
            string topic,
            string message)
        {
            try
            {
                if (mqttClient == null ||
                    !mqttClient.IsConnected)
                {
                    MessageBox.Show(
                        "MQTT Client is not connected.",
                        "MQTT",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                var mqttMessage =
                    new MqttApplicationMessageBuilder()
                    .WithTopic(topic)
                    .WithPayload(message)
                    .WithQualityOfServiceLevel(
                        MqttQualityOfServiceLevel.AtLeastOnce)
                    .Build();

                await mqttClient.PublishAsync(
                    mqttMessage,
                    CancellationToken.None);

                Console.WriteLine(
                    $"MQTT Sent -> {topic}: {message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "MQTT Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Form2_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                if (control is PictureBox lamp &&
                    lamp != Map &&
                    lamp != IotLogo)
                {
                    string lampName = lamp.Name;

                    Properties.Settings.Default[lampName]
                        = lamp.Tag.ToString();
                }
            }

            Properties.Settings.Default.Save();
        }
    }
}