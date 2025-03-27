namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonInterestController : GenericController<PersonInterest, PersonInterestController, MatchMakerEntities>
    {
        public PersonInterestController(DbContextOptions<MatchMakerEntities> options, ILogger<PersonInterestController> logger) : base(options, logger)
        {
        }
    }
}
