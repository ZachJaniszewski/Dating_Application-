using Microsoft.AspNetCore.SignalR.Client;

namespace TMM.Utility
{
    public abstract class SignalRConnection
    {
        private string hubAddress;
        HubConnection _connection;

        public string User { get; set; }
        public string Message { get; set; }
        string owner { get; set; }

        public SignalRConnection(string hubAddress)
        {
            this.hubAddress = hubAddress;
        }

        public SignalRConnection(string hubAddress, string owner)
        {
            this.hubAddress = hubAddress;
            this.owner = owner;
        }

        public HubConnection connection
        {
            get { return _connection; }
        }

        public void Start()
        {
            _connection = new HubConnectionBuilder().WithUrl(hubAddress).Build();
            _connection.On<string, string>("NewMessageRecieved", (s1, s2) => OnSend(s1, s2));
            _connection.StartAsync();
        }

        public abstract void OnSend(string user, string message);

        public void Stop()
        {
            _connection.StopAsync();
        }

        public void ConnectToChannel(string user)
        {
            Start();
            string message = $"{user} connection...";

            try
            {
                _connection.InvokeAsync("SendMessage", "System", message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        public void SendMessageToChannel(string user, string message)
        {
            try
            {
                Start();
                _connection.InvokeAsync("SendMessage", user, message);
                Console.WriteLine($"{user}: {message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
