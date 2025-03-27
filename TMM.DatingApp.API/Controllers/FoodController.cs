namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodController : ControllerBase
    {
        // GET: api/<FoodController>
        [HttpGet]
        public IEnumerable<Food> Get()
        {
            return FoodManager.Load();
        }

        // GET api/<FoodController>/5
        [HttpGet("{id}")]
        public Food Get(int id)
        {
            return FoodManager.LoadById(id);
        }

        // POST api/<FoodController>
        [HttpPost]
        public void Post([FromBody] Food food)
        {
            int result = FoodManager.Insert(food);
        }

        // PUT api/<FoodController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Food food)
        {
            int result = FoodManager.Update(food);
        }

        // DELETE api/<FoodController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            int result = FoodManager.Delete(id);
        }
    }
}
