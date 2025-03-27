namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageController : ControllerBase
    {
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
        public void Post([FromBody] Message message)
        {
            int result = MessageManager.Insert(message);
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
