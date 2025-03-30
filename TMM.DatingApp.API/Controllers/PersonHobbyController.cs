namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonHobbyController : ControllerBase
    {
        // GET: api/<PersonHobbyController>
        [HttpGet]
        public IEnumerable<PersonHobby> Get()
        {
            return PersonHobbyManager.Load();
        }

        // GET api/<PersonHobbyController>/5
        [HttpGet("{id}")]
        public PersonHobby Get(int id)
        {
            return PersonHobbyManager.LoadById(id);
        }

        // POST api/<PersonHobbyController>
        [HttpPost]
        public void Post([FromBody] PersonHobby personhobby)
        {
            int result = PersonHobbyManager.Insert(personhobby);
        }

        //// PUT api/<PersonHobbyController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] PersonHobby personhobby)
        //{
        //    int result = PersonHobbyManager.Update(personhobby);
        //}

        // DELETE api/<PersonHobbyController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            int result = PersonHobbyManager.Delete(id);
        }
    }
}
