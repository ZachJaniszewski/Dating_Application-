namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonProfileController : GenericController<PersonProfile, PersonProfileController, MatchMakerEntities>
    {
        public PersonProfileController(DbContextOptions<MatchMakerEntities> options, ILogger<PersonProfileController> logger) : base(options, logger)
        {
        }
    }
}
