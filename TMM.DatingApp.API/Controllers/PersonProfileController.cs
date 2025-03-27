namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonProfileController : ControllerBase
    {
        // GET: api/<PersonProfileController>
        [HttpGet]
        public IEnumerable<PersonProfile> Get()
        {
            return PersonProfileManager.Load();
        }

        // GET api/<PersonProfileController>/5
        [HttpGet("{id}")]
        public PersonProfile Get(int id)
        {
            return PersonProfileManager.LoadById(id);
        }

        // POST api/<PersonProfileController>
        [HttpPost]
        public void Post([FromBody] PersonProfile personprofile)
        {
            int result = PersonProfileManager.Insert(personprofile);
        }

        // PUT api/<PersonProfileController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] PersonProfile personprofile)
        {
            int result = PersonProfileManager.Update(personprofile);
        }

        // DELETE api/<PersonProfileController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            int result = PersonProfileManager.Delete(id);
        }
    }
}
