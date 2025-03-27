namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonFoodController : GenericController<PersonFood, PersonFoodController, MatchMakerEntities>
    {
        public PersonFoodController(DbContextOptions<MatchMakerEntities> options, ILogger<PersonFoodController> logger) : base(options, logger)
        {
        }
    }
}
