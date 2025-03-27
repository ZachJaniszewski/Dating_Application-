namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HobbyController : GenericController<Hobby, HobbyController, MatchMakerEntities>
    {
        public HobbyController(DbContextOptions<MatchMakerEntities> options, ILogger<HobbyController> logger) : base(options, logger)
        {
        }
    }
}
