namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : GenericController<User, UserController, MatchMakerEntities>
    {
        public UserController(DbContextOptions<MatchMakerEntities> options, ILogger<UserController> logger) : base(options, logger)
        {
        }
    }
}
