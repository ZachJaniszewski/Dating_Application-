namespace TMM.DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageController : GenericController<Message, MessageController, MatchMakerEntities>
    {
        public MessageController(DbContextOptions<MatchMakerEntities> options, ILogger<MessageController> logger) : base(options, logger)
        {
        }
    }
}
