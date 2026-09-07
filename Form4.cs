using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mady
{
    public partial class Form4 : Form
    {

        private const string apiKey = "";
        private const string apiUrl = "";

        public Form4()
        {
            InitializeComponent();
        }
            
        private void btnSend_Click(object sender, EventArgs e)
        {
            string userMessage = txtUserInput.Text.Trim();
            if (string.IsNullOrEmpty(userMessage)) return;

            txtChatHistory.AppendText($"You: {userMessage}\n");

            string botResponse = GetChatGPTResponse(userMessage);
            txtChatHistory.AppendText($"ChatGPT: {botResponse}\n\n");

            txtUserInput.Clear();
        }

        private string GetChatGPTResponse(string userInput)
        {
            var client = new RestClient(apiUrl);
            var request = new RestRequest();
            request.Method = Method.Post;
            request.AddHeader("Authorization", $"Bearer {apiKey}");
            request.AddHeader("Content-Type", "application/json");

            var body = new
            {
                model = "gpt-3.5-turbo",
                messages = new[]
                {
                    new { role = "system", content = "You are a helpful assistant." },
                    new { role = "user", content = userInput }
                }
            };

            request.AddJsonBody(body);
            var response = client.Execute(request);

            if (response.IsSuccessful)
            {
                var jsonResponse = JObject.Parse(response.Content);
                return jsonResponse["choices"][0]["message"]["content"].ToString();
            }
            else
            {
                return "Error: Unable to reach OpenAI API.";
            }
        }

    }
}
