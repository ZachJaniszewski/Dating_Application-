using Microsoft.AspNetCore.SignalR;

namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly IHubContext<TMMDatingAppHub> _hubContext;

        public NotificationController(IHubContext<TMMDatingAppHub> hubContext)
        {
            _hubContext = hubContext;
        }

        // GET: api/<NotificationController>
        [HttpGet]
        public IEnumerable<Notification> Get()
        {
            return NotificationManager.Load();
        }

        // GET api/<NotificationController>/5
        [HttpGet("{id}")]
        public Notification Get(int id)
        {
            return NotificationManager.LoadById(id);
        }

        // POST api/<NotificationController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Notification notification)
        {
            int result = NotificationManager.Insert(notification);

            if (result > 0)
            {
                // 2) Notify only the recipient of the notification
                await _hubContext.Clients
                    .User(notification.ReceiverId.ToString())
                    .SendAsync("NewNotificationReceived", notification);
                //await _hubContext.Clients
                //    .All
                //    .SendAsync("NewNotificationReceived", notification);

                return Ok(notification);
            }
            else
            {
                return StatusCode(500, "Error inserting message");
            }
        }

        // PUT api/<NotificationController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Notification notification)
        {
            int result = NotificationManager.Update(notification);
        }

        // DELETE api/<NotificationController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            int result = NotificationManager.Delete(id);
        }
    }
}
