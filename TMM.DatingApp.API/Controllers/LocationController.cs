namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        // GET: api/<LocationController>
        [HttpGet]
        public IEnumerable<Location> Get()
        {
            return LocationManager.Load();
        }

        // GET api/<LocationController>/5
        [HttpGet("{id}")]
        public Location Get(int id)
        {
            return LocationManager.LoadById(id);
        }

        // POST api/<LocationController>
        [HttpPost]
        public void Post([FromBody] Location location)
        {
            int result = LocationManager.Insert(location);
        }

        // PUT api/<LocationController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Location location)
        {
            int result = LocationManager.Update(location);
        }

        // DELETE api/<LocationController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            int result = LocationManager.Delete(id);
        }
    }
}
