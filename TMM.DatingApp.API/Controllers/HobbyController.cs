namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HobbyController : ControllerBase
    {
        // GET: api/<HobbyController>
        [HttpGet]
        public IEnumerable<Hobby> Get()
        {
            return HobbyManager.Load();
        }

        // GET api/<HobbyController>/5
        [HttpGet("{id}")]
        public Hobby Get(int id)
        {
            return HobbyManager.LoadById(id);
        }

        // POST api/<HobbyController>
        [HttpPost]
        public void Post([FromBody] Hobby hobby)
        {
            int result = HobbyManager.Insert(hobby);
        }

        // PUT api/<HobbyController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Hobby hobby)
        {
            int result = HobbyManager.Update(hobby);
        }

        // DELETE api/<HobbyController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            int result = HobbyManager.Delete(id);
        }
    }
}
