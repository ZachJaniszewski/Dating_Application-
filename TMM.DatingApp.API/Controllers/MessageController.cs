using Microsoft.AspNetCore.SignalR;

namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageController : ControllerBase
    {
        private readonly IHubContext<TMMDatingAppHub> _hubContext;

        public MessageController(IHubContext<TMMDatingAppHub> hubContext)
        {
            _hubContext = hubContext;
        }

        // GET: api/<MessageController>
        [HttpGet]
        public IEnumerable<Message> Get()
        {
            return MessageManager.Load();
        }

        // GET api/<MessageController>/5
        [HttpGet("{id}")]
        public Message Get(int id)
        {
            return MessageManager.LoadById(id);
        }

        // POST api/<MessageController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Message message)
        {
            int result = MessageManager.Insert(message);

            if (result > 0)
            {
                // 2) Notify only the group for this match
                await _hubContext.Clients
                    .Group($"match_{message.MatchId}")
                    .SendAsync("NewMessageReceived", message);

                Console.WriteLine($"Sending message to match group match_{message.MatchId}");

                return Ok(message);
            }
            else
            {
                return StatusCode(500, "Error inserting message");
            }
        }

        // PUT api/<MessageController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Message message)
        {
            int result = MessageManager.Update(message);
        }

        // DELETE api/<MessageController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            int result = MessageManager.Delete(id);
        }
    }
}
