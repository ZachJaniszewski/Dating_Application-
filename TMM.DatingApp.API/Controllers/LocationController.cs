namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : GenericController<Location, LocationController, MatchMakerEntities>
    {
        public LocationController(DbContextOptions<MatchMakerEntities> options, ILogger<LocationController> logger) : base(options, logger)
        {
        }
    }
}
