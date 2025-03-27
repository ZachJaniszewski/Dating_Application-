namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchController : GenericController<Match, MatchController, MatchMakerEntities>
    {
        public MatchController(DbContextOptions<MatchMakerEntities> options, ILogger<MatchController> logger) : base(options, logger)
        {
        }
    }
}
