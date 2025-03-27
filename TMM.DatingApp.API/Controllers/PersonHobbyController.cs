namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonHobbyController : GenericController<PersonHobby, PersonHobbyController, MatchMakerEntities>
    {
        public PersonHobbyController(DbContextOptions<MatchMakerEntities> options, ILogger<PersonHobbyController> logger) : base(options, logger)
        {
        }
    }
}
