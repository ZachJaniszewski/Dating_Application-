namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonInterestController : ControllerBase
    {
        // GET: api/<PersonInterestController>
        [HttpGet]
        public IEnumerable<PersonInterest> Get()
        {
            return PersonInterestManager.Load();
        }

        //// GET api/<PersonInterestController>/5
        //[HttpGet("{id}")]
        //public PersonInterest Get(int id)
        //{
        //    return PersonInterestManager.LoadById(id);
        //}

        // POST api/<PersonInterestController>
        [HttpPost]
        public void Post([FromBody] PersonInterest personinterest)
        {
            int result = PersonInterestManager.Insert(personinterest);
        }

        //// PUT api/<PersonInterestController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] PersonInterest personinterest)
        //{
        //    int result = PersonInterestManager.Update(personinterest);
        //}

        // DELETE api/<PersonInterestController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            int result = PersonInterestManager.Delete(id);
        }
    }
}
