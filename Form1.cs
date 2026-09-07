using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Protocol;
using System.Data.OleDb;
using System.Collections.Generic;
using System.Net.Http;
using RestSharp;
using Newtonsoft.Json.Linq;
using System.Xml.Linq;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Mady
{
    public partial class Form1 : Form
    {
        private Dictionary<DateTime, List<string>> activities = new Dictionary<DateTime, List<string>>();
        private IMqttClient mqttClient;
        private string brokerAddress = "localhost";
        private SpeechRecognitionEngine recognizer;
        private SpeechSynthesizer synthesizer = new SpeechSynthesizer();
        private bool suppressNextDateSelection = false;
        private System.Windows.Forms.Timer animationTimer;
        private int originalY;
        private int direction = 1;
        private readonly string apiKey = "";
        private readonly string city = "Athens";
        Image normalImg = Image.FromFile("fanV2.png");
        Image gifImg = Image.FromFile("mvngfan.gif");
        Image lightimg = Image.FromFile("lightpanelIMG.png");
        Image lightgif = Image.FromFile("lightpanelFinal.gif");

        public Form1()
        {
            InitializeComponent();
            ConnectToMQTT();
            LoadCalendar();
            monthCalendar1.DateSelected += monthCalendar1_DateSelected;
            CheckForTodayNotifications();
            InitializeVoice();
            InitializeVoiceCommands();
            StartRobotAnimation();
            this.DoubleBuffered = true;
            this.Load += Form1_Load;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await LoadWeatherAsync();
        }

        private async Task LoadWeatherAsync()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url =
                        $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric";
                    var response = await client.GetStringAsync(url);
                    var data = JObject.Parse(response);
                    double temp =
                        data["main"]["temp"].Value<double>();

                    lbltemp.Text =
                        $"{city}: {temp} °C";
                }
            }
            catch (Exception ex)
            {
                lbltemp.Text = "Σφάλμα φόρτωσης καιρού";
                MessageBox.Show(ex.Message);
            }
        }

        private async void ConnectToMQTT()
        {
            var factory = new MqttFactory();
            mqttClient = factory.CreateMqttClient();

            var options = new MqttClientOptionsBuilder()
                .WithTcpServer(brokerAddress)
                .WithCredentials("", "")
                .Build();

            mqttClient.ConnectedAsync += async e =>
            {
                Console.WriteLine(
                    "Connected to local MQTT broker!");

                await SubscribeToDeviceTopics();
            };

            mqttClient.DisconnectedAsync += async e =>
            {
                Console.WriteLine(
                    "Disconnected from MQTT broker!");

                await Task.Delay(
                    TimeSpan.FromSeconds(5));

                try
                {
                    await mqttClient.ConnectAsync(
                        options,
                        CancellationToken.None);

                    Console.WriteLine(
                        "Reconnecting...");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"Reconnection error: {ex.Message}");
                }
            };

            mqttClient.ApplicationMessageReceivedAsync += e =>
            {
                var topic =
                    e.ApplicationMessage.Topic;

                var payload =
                    Encoding.UTF8.GetString(
                        e.ApplicationMessage.Payload);

                Console.WriteLine(
                    $"Received message on topic '{topic}': {payload}");

                var topicParts =
                    topic.Split('/');

                if (topicParts.Length >= 3 &&
                    topicParts[0] == "devices")
                {
                    var deviceId =
                        topicParts[1];
                    var subTopic =
                        topicParts[2];

                    if (subTopic == "status")
                    {
                        Console.WriteLine(
                            $"Device {deviceId} reported status: {payload}");
                    }
                }

                return Task.CompletedTask;
            };

            try
            {
                await mqttClient.ConnectAsync(
                    options,
                    CancellationToken.None);

                Console.WriteLine(
                    "Connection successful!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Connection error: {ex.Message}");
            }
        }

        private async Task SubscribeToDeviceTopics()
        {
            var topicFilter =
                new MqttTopicFilterBuilder()
                    .WithTopic("devices/+/status")
                    .WithAtLeastOnceQoS()
                    .Build();

            await mqttClient.SubscribeAsync(
                topicFilter);

            Console.WriteLine(
                "Subscribed to device status topics.");
        }


        private async Task PublishMessage(
            string topic,
            string message)
        {
            var mqttMessage =
                new MqttApplicationMessageBuilder()
                    .WithTopic(topic)
                    .WithPayload(message)
                    .WithQualityOfServiceLevel(
                        MqttQualityOfServiceLevel.AtLeastOnce)
                    .Build();

            if (mqttClient.IsConnected)
            {
                await mqttClient.PublishAsync(
                    mqttMessage,
                    CancellationToken.None);

                Console.WriteLine(
                    $" Sent: {message}");
            }
            else
            {
                Console.WriteLine(
                    " The MQTT Client is not connected!");
            }
        }

        private void pictureBox2_MouseEnter(object sender, EventArgs e)
        {
            pictureBox2.Image = Properties.Resources.switcher;
        }

        private void pictureBox2_MouseLeave(object sender, EventArgs e)
        {
            pictureBox2.Image = Properties.Resources.switcherimg;
        }

        private Form2 newForm;

        private void pictureBox2_Click(
            object sender,
            EventArgs e)
        {
            if (newForm == null ||
                newForm.IsDisposed)
            {
                newForm = new Form2(mqttClient);
                newForm.Show();
            }
            else
            {
                newForm.Focus();
            }
        }

        string connectionString =
            "Provider=Microsoft.ACE.OLEDB.16.0;" +
            "Data Source=D:\\Mady\\MaddieDatabase.accdb;";


        private void LoadCalendar()
        {
            MarkEventDays();
        }

        private void SaveEventToDatabase(
            DateTime date,
            string description)
        {
            using (OleDbConnection conn =
                new OleDbConnection(connectionString))
            {
                conn.Open();

                string query =
                    "INSERT INTO Events " +
                    "(UserID, EventDate, Description) " +
                    "VALUES (?, ?, ?)";

                using (OleDbCommand cmd =
                    new OleDbCommand(query, conn))
                {
                    // IMPORTANT:
                    // The order must match the ? placeholders.

                    cmd.Parameters.Add(
                        "@UserID",
                        OleDbType.Integer).Value =
                        CurrentUser.ID;

                    cmd.Parameters.Add(
                        "@EventDate",
                        OleDbType.Date).Value =
                        date.Date;

                    cmd.Parameters.Add(
                        "@Description",
                        OleDbType.VarWChar).Value =
                        description;

                    cmd.ExecuteNonQuery();
                }
            }
            UpdateNotificationIcon();

            MarkEventDays();
        }


        private void monthCalendar1_DateSelected(
            object sender,
            DateRangeEventArgs e)
        {
            if (suppressNextDateSelection)
            {
                suppressNextDateSelection = false;

                return;
            }

            DateTime selectedDate = e.Start;

            string existingActivities =
                GetEventsFromDatabase(selectedDate);

            using (ActivityDialog dialog =
                new ActivityDialog(existingActivities))
            {
                dialog.ShowDialog();

                switch (dialog.SelectedAction)
                {
                    case ActivityDialog.ActivityAction.Add:

                        string userInput =
                            Microsoft.VisualBasic.Interaction.InputBox(
                                "Enter new activity:",
                                "Add Activity",
                                "");

                        if (!string.IsNullOrWhiteSpace(userInput))
                        {
                            SaveEventToDatabase(
                                selectedDate,
                                userInput);

                            MessageBox.Show(
                                "Activity saved successfully!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }

                        break;


                    case ActivityDialog.ActivityAction.Delete:

                        if (string.IsNullOrWhiteSpace(
                            existingActivities))
                        {
                            MessageBox.Show(
                                "There is no schedule for that day.",
                                "No Activities",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                        else
                        {
                            var confirmResult =
                                MessageBox.Show(
                                    "Are you sure you want to delete all activities for this date?",
                                    "Confirm Deletion",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Warning);

                            if (confirmResult ==
                                DialogResult.Yes)
                            {
                                DeleteEventsForDate(
                                    selectedDate);

                                MessageBox.Show(
                                    "All activities for the selected date have been deleted.",
                                    "Deleted",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                                MarkEventDays();
                            }
                        }

                        break;


                    case ActivityDialog.ActivityAction.Cancel:

                        suppressNextDateSelection = true;

                        break;
                }
            }
        }

        private string GetEventsFromDatabase(
            DateTime date)
        {
            using (OleDbConnection conn =
                new OleDbConnection(connectionString))
            {
                conn.Open();

                string query =
                    "SELECT Description " +
                    "FROM Events " +
                    "WHERE UserID = ? " +
                    "AND EventDate = ?";

                using (OleDbCommand cmd =
                    new OleDbCommand(query, conn))
                {
                    cmd.Parameters.Add(
                        "@UserID",
                        OleDbType.Integer).Value =
                        CurrentUser.ID;

                    cmd.Parameters.Add(
                        "@EventDate",
                        OleDbType.Date).Value =
                        date.Date;

                    using (OleDbDataReader reader =
                        cmd.ExecuteReader())
                    {
                        StringBuilder eventList =
                            new StringBuilder();

                        while (reader.Read())
                        {
                            eventList.AppendLine(
                                "- " +
                                reader["Description"].ToString());
                        }

                        return eventList.ToString();
                    }
                }
            }
        }

        private void MarkEventDays()
        {
            monthCalendar1.RemoveAllBoldedDates();

            using (OleDbConnection conn =
                new OleDbConnection(connectionString))
            {
                conn.Open();

                string query =
                    "SELECT DISTINCT EventDate " +
                    "FROM Events " +
                    "WHERE UserID = ?";

                using (OleDbCommand cmd =
                    new OleDbCommand(query, conn))
                {
                    cmd.Parameters.Add(
                        "@UserID",
                        OleDbType.Integer).Value =
                        CurrentUser.ID;

                    using (OleDbDataReader reader =
                        cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime eventDate =
                                Convert.ToDateTime(
                                    reader["EventDate"]);

                            monthCalendar1.AddBoldedDate(
                                eventDate);
                        }
                    }
                }
            }

            monthCalendar1.UpdateBoldedDates();
        }

        private void DeleteEventsForDate(
            DateTime date)
        {
            using (OleDbConnection conn =
                new OleDbConnection(connectionString))
            {
                conn.Open();

                string query =
                    "DELETE FROM Events " +
                    "WHERE UserID = ? " +
                    "AND EventDate = ?";

                using (OleDbCommand cmd =
                    new OleDbCommand(query, conn))
                {
                    cmd.Parameters.Add(
                        "@UserID",
                        OleDbType.Integer).Value =
                        CurrentUser.ID;

                    cmd.Parameters.Add(
                        "@EventDate",
                        OleDbType.Date).Value =
                        date.Date;

                    cmd.ExecuteNonQuery();
                }
            }

            UpdateNotificationIcon();
        }

        private bool HasEventsForToday()
        {
            using (OleDbConnection conn =
                new OleDbConnection(connectionString))
            {
                conn.Open();

                string query =
                    "SELECT COUNT(*) " +
                    "FROM Events " +
                    "WHERE UserID = ? " +
                    "AND EventDate = ?";

                using (OleDbCommand cmd =
                    new OleDbCommand(query, conn))
                {
                    cmd.Parameters.Add(
                        "@UserID",
                        OleDbType.Integer).Value =
                        CurrentUser.ID;

                    cmd.Parameters.Add(
                        "@EventDate",
                        OleDbType.Date).Value =
                        DateTime.Today.Date;

                    int count =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());

                    return count > 0;
                }
            }
        }

        private void CheckForTodayNotifications()
        {
            if (HasEventsForToday())
            {
                pictureBoxNotification.Visible = true;
            }
            else
            {
                pictureBoxNotification.Visible = false;
            }
        }


        private void UpdateNotificationIcon()
        {
            bool hasTodayActivities =
                HasEventsForToday();

            pictureBoxNotification.Visible =
                hasTodayActivities;
        }


        private void pictureBoxNotification_Click(
            object sender,
            EventArgs e)
        {
            ShowTodaysActivities();
        }

        private void ShowTodaysActivities()
        {
            using (OleDbConnection conn =
                new OleDbConnection(connectionString))
            {
                conn.Open();

                string query =
                    "SELECT Description " +
                    "FROM Events " +
                    "WHERE UserID = ? " +
                    "AND EventDate = ?";

                using (OleDbCommand cmd =
                    new OleDbCommand(query, conn))
                {
                    cmd.Parameters.Add(
                        "@UserID",
                        OleDbType.Integer).Value =
                        CurrentUser.ID;

                    cmd.Parameters.Add(
                        "@EventDate",
                        OleDbType.Date).Value =
                        DateTime.Today.Date;

                    using (OleDbDataReader reader =
                        cmd.ExecuteReader())
                    {
                        StringBuilder sb =
                            new StringBuilder();

                        while (reader.Read())
                        {
                            sb.AppendLine(
                                "- " +
                                reader["Description"].ToString());
                        }

                        if (sb.Length > 0)
                        {
                            MessageBox.Show(
                                "Today's activities:\n\n" +
                                sb.ToString(),
                                "Notifications",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show(
                                "No activities for today.",
                                "Notifications",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                    }
                }
            }
        }


        private void pictureBox3_MouseEnter(
            object sender,
            EventArgs e)
        {
            pictureBox3.Image = gifImg;
        }


        private void pictureBox3_MouseLeave(
            object sender,
            EventArgs e)
        {
            pictureBox3.Image = normalImg;
        }


        private void pictureBox3_Click(
            object sender,
            EventArgs e)
        {
            Form3 heatingForm =
                new Form3(mqttClient);

            heatingForm.ShowDialog();
        }

        private Form4 newForm2;

        private void ChatGptPctrbx_Click(
            object sender,
            EventArgs e)
        {
            if (newForm2 == null ||
                newForm2.IsDisposed)
            {
                newForm2 = new Form4();

                newForm2.Show();
            }
            else
            {
                newForm2.Focus();
            }
        }

        private void InitializeVoice()
        {
            synthesizer =
                new SpeechSynthesizer();

            var femaleVoice =
                synthesizer
                    .GetInstalledVoices()
                    .Select(v => v.VoiceInfo)
                    .FirstOrDefault(
                        v => v.Gender ==
                        VoiceGender.Female);

            if (femaleVoice != null)
            {
                synthesizer.SelectVoice(
                    femaleVoice.Name);
            }
            else
            {
                MessageBox.Show(
                    "No female voice found. Using the default voice.");
            }
        }

        private void InitializeVoiceCommands()
        {
            recognizer =
                new SpeechRecognitionEngine();


            GrammarBuilder gbYouTube =
                new GrammarBuilder(
                    "search YouTube for");

            gbYouTube.AppendDictation();


            GrammarBuilder gbGoogle =
                new GrammarBuilder(
                    "search Google for");

            gbGoogle.AppendDictation();


            Choices commands =
                new Choices(new string[]
                {
                    "what time is it",
                    "hello maddie",
                    "open notepad",
                    "close app",
                    "open spotify",
                    "screenshot",
                    "open heating system",
                    "open lights panel",
                    "open assistant",
                });


            GrammarBuilder gbFixed =
                new GrammarBuilder(commands);


            recognizer.LoadGrammar(
                new Grammar(gbYouTube));

            recognizer.LoadGrammar(
                new Grammar(gbGoogle));

            recognizer.LoadGrammar(
                new Grammar(gbFixed));


            recognizer.SetInputToDefaultAudioDevice();

            recognizer.SpeechRecognized +=
                Recognizer_SpeechRecognized;

            recognizer.RecognizeAsync(
                RecognizeMode.Multiple);
        }


        private void Recognizer_SpeechRecognized(
            object sender,
            SpeechRecognizedEventArgs e)
        {
            string command =
                e.Result.Text.ToLower();


            if (command.StartsWith(
                "search youtube for"))
            {
                string searchTerm =
                    command.Substring(
                        "search youtube for".Length)
                    .Trim();

                if (!string.IsNullOrEmpty(
                    searchTerm))
                {
                    string url =
                        "https://www.youtube.com/results?search_query=" +
                        Uri.EscapeDataString(
                            searchTerm);

                    System.Diagnostics.Process.Start(
                        url);

                    synthesizer.Speak(
                        "Searching YouTube for " +
                        searchTerm);
                }
            }


            else if (command.StartsWith(
                "search google for"))
            {
                string searchTerm =
                    command.Substring(
                        "search google for".Length)
                    .Trim();

                if (!string.IsNullOrEmpty(
                    searchTerm))
                {
                    string url =
                        "https://www.google.com/search?q=" +
                        Uri.EscapeDataString(
                            searchTerm);

                    System.Diagnostics.Process.Start(
                        url);

                    synthesizer.Speak(
                        "Searching Google for " +
                        searchTerm);
                }
            }


            else
            {
                switch (command)
                {
                    case "what time is it":

                        synthesizer.Speak(
                            "The time is " +
                            DateTime.Now
                                .ToShortTimeString());

                        break;


                    case "hello maddie":

                        synthesizer.Speak(
                            "Hello! How can I help you?");

                        break;


                    case "open notepad":

                        System.Diagnostics.Process.Start(
                            "notepad.exe");

                        synthesizer.Speak(
                            "Opening Notepad");

                        break;


                    case "close app":

                        synthesizer.Speak(
                            "Closing application");

                        Application.Exit();

                        break;


                    case "open spotify":

                        System.Diagnostics.Process.Start(
                            "spotify.exe");

                        synthesizer.Speak(
                            "Opening spotify");

                        break;


                    case "screenshot":

                        CaptureFullScreen();

                        synthesizer.Speak(
                            "Screenshot taken");

                        break;


                    case "open heating system":

                        Form3 heatingForm =
                            new Form3(mqttClient);

                        synthesizer.Speak(
                            "Opening heating system");

                        heatingForm.ShowDialog();

                        break;


                    case "open lights panel":

                        if (newForm == null ||
                            newForm.IsDisposed)
                        {
                            newForm =
                                new Form2(mqttClient);

                            newForm.Show();
                        }
                        else
                        {
                            newForm.Focus();
                        }

                        synthesizer.Speak(
                            "Opening light's panel");

                        break;


                    case "open assistant":

                        if (newForm2 == null ||
                            newForm2.IsDisposed)
                        {
                            newForm2 =
                                new Form4();

                            newForm2.Show();
                        }
                        else
                        {
                            newForm2.Focus();
                        }

                        synthesizer.Speak(
                            "Opening AI assistant");

                        break;
                }
            }
        }

        private void CaptureFullScreen()
        {
            Rectangle bounds =
                Screen.PrimaryScreen.Bounds;

            using (Bitmap bitmap =
                new Bitmap(
                    bounds.Width,
                    bounds.Height))
            {
                using (Graphics g =
                    Graphics.FromImage(bitmap))
                {
                    g.CopyFromScreen(
                        Point.Empty,
                        Point.Empty,
                        bounds.Size);
                }


                string timestamp =
                    DateTime.Now.ToString(
                        "yyyy-MM-dd_HH-mm-ss");

                string filename =
                    $"screenshot_{timestamp}.png";


                string folder =
                    Path.Combine(
                        Environment.GetFolderPath(
                            Environment.SpecialFolder.MyPictures),
                        "Screenshots");


                Directory.CreateDirectory(folder);


                string filePath =
                    Path.Combine(
                        folder,
                        filename);


                bitmap.Save(
                    filePath,
                    ImageFormat.Png);


                MessageBox.Show(
                    "Screenshot saved to:\n" +
                    filePath);
            }
        }

        private void StartRobotAnimation()
        {
            originalY =
                pictureBox1.Top;

            animationTimer =
                new System.Windows.Forms.Timer();

            animationTimer.Interval = 50;

            animationTimer.Tick +=
                AnimationTimer_Tick;

            animationTimer.Start();
        }


        private void AnimationTimer_Tick(
            object sender,
            EventArgs e)
        {
            int range = 5;

            pictureBox1.Top +=
                direction;

            if (pictureBox1.Top >=
                    originalY + range ||
                pictureBox1.Top <=
                    originalY - range)
            {
                direction *= -1;
            }
        }

        private void lbltemp_Click(
            object sender,
            EventArgs e)
        {
            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo
                {
                    FileName =
                        "https://www.meteo.gr/cf.cfm?city_id=12",

                    UseShellExecute = true
                });
        }

        private void logoutbtn_Click(object sender, EventArgs e)
        {
            // Αποσύνδεση του τρέχοντος χρήστη
            CurrentUser.ID = 0;
            CurrentUser.Username = null;

            // Κλείσιμο της εφαρμογής
            Application.Exit();
        }
    }
}
