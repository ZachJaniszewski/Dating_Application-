using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;

namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageController : ControllerBase
    {
        private readonly IHubContext<TMMDatingAppHub> _hubContext;
        private readonly IConfiguration _configuration;

        public MessageController(IHubContext<TMMDatingAppHub> hubContext, IConfiguration configuration)
        {
            _hubContext = hubContext;
            _configuration = configuration;
        }

        // GET: api/Message
        [HttpGet]
        public IEnumerable<Message> Get()
        {
            return MessageManager.Load();
        }

        // GET: api/Message/5
        [HttpGet("{id}")]
        public Message Get(int id)
        {
            return MessageManager.LoadById(id);
        }

        // POST: api/Message
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Message message)
        {
            // Create the group name
            string groupName = $"match_{message.MatchId}";

            // Load the match
            Match match = MatchManager.LoadById(message.MatchId);

            //// Determine recipient
            //int recipientUserId = match.PersonId1 == message.SenderId
            //    ? match.PersonId2
            //    : match.PersonId1;

            //// If the recipient is not in the SignalR group
            //if (!TMMDatingAppHub.IsUserInGroup(groupName, recipientUserId))
            //{
            //    var notification = new Notification
            //    {
            //        Type = "Message",
            //        SenderId = message.SenderId,
            //        ReceiverId = recipientUserId
            //    };

            //    NotificationInsert(notification);
            //    message.IsRead = false;
            //}
            //else
            //{
            //    message.IsRead = true;
            //}

            // Insert the message into the DB
            int result = MessageManager.Insert(message);

            if (result > 0)
            {
                await _hubContext.Clients
                    .Group(groupName)
                    .SendAsync("NewMessageReceived", message);

                return Ok();
            }
            else
            {
                return StatusCode(500, "Error inserting message");
            }
        }

        // PUT: api/Message/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Message message)
        {
            int result = MessageManager.Update(message);
        }

        // DELETE: api/Message/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            int result = MessageManager.Delete(id);
        }

        // Helper to set up HttpClient
        private HttpClient InitializeClient()
        {
            HttpClient client = new HttpClient();
            var apiUrls = _configuration.GetSection("ApiUrls").Get<string[]>();
            var apiUrl = apiUrls[0];

            client.BaseAddress = new Uri($"{apiUrl}api/");
            return client;
        }

        // POST: api/Message/NotificationInsert
        [HttpPost("NotificationInsert")]
        public IActionResult NotificationInsert(Notification notification)
        {
            try
            {
                HttpClient client = InitializeClient();

                string serializedObject = JsonConvert.SerializeObject(notification);
                var content = new StringContent(serializedObject);
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

                HttpResponseMessage response = client.PostAsync("Notification", content).Result;

                return Ok(notification);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error inserting notification");
            }
        }
    }
}
