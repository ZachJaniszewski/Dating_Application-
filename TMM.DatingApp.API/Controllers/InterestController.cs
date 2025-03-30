namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InterestController : ControllerBase
    {
        // GET: api/<InterestController>
        [HttpGet]
        public IEnumerable<Interest> Get()
        {
            return InterestManager.Load();
        }

        // GET api/<InterestController>/5
        [HttpGet("{id}")]
        public Interest Get(int id)
        {
            return InterestManager.LoadById(id);
        }

        // POST api/<InterestController>
        [HttpPost]
        public void Post([FromBody] Interest interest)
        {
            int result = InterestManager.Insert(interest);
        }

        // PUT api/<InterestController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Interest interest)
        {
            int result = InterestManager.Update(interest);
        }

        // DELETE api/<InterestController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            int result = InterestManager.Delete(id);
        }
    }
}
