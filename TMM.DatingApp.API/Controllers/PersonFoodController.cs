namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonFoodController : ControllerBase
    {
        // GET: api/<PersonFoodController>
        [HttpGet]
        public IEnumerable<PersonFood> Get()
        {
            return PersonFoodManager.Load();
        }

        //// GET api/<PersonFoodController>/5
        //[HttpGet("{id}")]
        //public PersonFood Get(int id)
        //{
        //    return PersonFoodManager.LoadById(id);
        //}

        // POST api/<PersonFoodController>
        [HttpPost]
        public void Post([FromBody] PersonFood personfood)
        {
            int result = PersonFoodManager.Insert(personfood);
        }

        //// PUT api/<PersonFoodController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] PersonFood personfood)
        //{
        //    int result = PersonFoodManager.Update(personfood);
        //}

        // DELETE api/<PersonFoodController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            int result = PersonFoodManager.Delete(id);
        }
    }
}
