using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace TMM.DatingApp.UI.Controllers
{
    public class RejectionController : Controller
    {
        public IActionResult MakeRejection(int userId, int rejectedProfileId)
        {
            Rejection rejection = new Rejection
            {
                UserId = userId,
                RejectedProfileId = rejectedProfileId
            };
            RejectionManager.Insert(rejection);
            return RedirectToAction("MeetNewPeopleIndex", "Match");
        }
    }
}
