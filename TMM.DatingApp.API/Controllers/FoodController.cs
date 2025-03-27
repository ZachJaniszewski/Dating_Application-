namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodController : GenericController<Food, FoodManager, MatchMakerEntities>
    {
        public FoodController(DbContextOptions<MatchMakerEntities> options, ILogger<FoodController> logger) : base(options, logger)
        {
        }
    }
}
