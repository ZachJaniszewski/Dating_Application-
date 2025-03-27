namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InterestController : GenericController<Interest, InterestController, MatchMakerEntities>
    {
        public InterestController(DbContextOptions<MatchMakerEntities> options, ILogger<InterestController> logger) : base(options, logger)
        {
        }
    }
}
