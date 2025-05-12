namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RejectionController : ControllerBase
    {
        // GET: api/<RejectionController>
        [HttpGet]
        public IEnumerable<Rejection> Get()
        {
            return RejectionManager.Load();
        }

        // GET api/<RejectionController>/5
        [HttpGet("{id}")]
        public Rejection Get(int id)
        {
            return RejectionManager.LoadById(id);
        }

        // POST api/<RejectionController>
        [HttpPost]
        public void Post([FromBody] Rejection rejection)
        {
            int result = RejectionManager.Insert(rejection);
        }

        // PUT api/<RejectionController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Rejection rejection)
        {
            int result = RejectionManager.Update(rejection);
        }

        // DELETE api/<RejectionController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            int result = RejectionManager.Delete(id);
        }
    }
}
