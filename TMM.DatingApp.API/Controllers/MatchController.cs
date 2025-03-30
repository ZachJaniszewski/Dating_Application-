namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchController : ControllerBase
    {
        // GET: api/<MatchController>
        [HttpGet]
        public IEnumerable<Match> Get()
        {
            return MatchManager.Load();
        }

        // GET api/<MatchController>/5
        [HttpGet("{id}")]
        public Match Get(int id)
        {
            return MatchManager.LoadById(id);
        }

        // POST api/<MatchController>
        [HttpPost]
        public void Post([FromBody] Match match)
        {
            int result = MatchManager.Insert(match);
        }

        // PUT api/<MatchController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Match match)
        {
            int result = MatchManager.Update(match);
        }

        // DELETE api/<MatchController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            int result = MatchManager.Delete(id);
        }
    }
}
