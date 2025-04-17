namespace TMM.DatingApp.UI.Controllers
{
    public class NotificationController : Controller
    {
        public IActionResult AcceptMatch(int notificationId, int recieverId, int senderId)
        {
			try
			{
				//TODO: Add proper LocationId
				Match match = new Match {PersonId1 = recieverId, PersonId2 = senderId, LocationId =1, IsActive = true };
				int result = MatchManager.Insert(match);
				if (result != 0) NotificationManager.Delete(notificationId);
                return Redirect(Request.Headers["Referer"].ToString());
            }
			catch (Exception)
			{

				throw;
			}
        }

		public IActionResult DeclineMatch(int notificationId, int recieverId, int senderId)
		{
			//Reciever is a UserId & Sender is a ProfileId
			try
			{
				//Add sender to user's Rejection List
				Rejection rejection = new Rejection { RejectedProfileId = senderId, UserId = recieverId };
				int result = RejectionManager.Insert(rejection);

				//Remove from notification table
				if (result != 0) NotificationManager.Delete(notificationId);
                return Redirect(Request.Headers["Referer"].ToString());
            }
			catch (Exception)
			{

				throw;
			}
		}

		public IActionResult SendMatchRequest(int senderId, int receiverId)
		{
			try
			{
				//Add sender to user's Rejection List
				Notification notification = new Notification { Type = "Match", SenderId = senderId, ReceiverId = receiverId };
				int result = NotificationManager.Insert(notification);
				return Redirect(Request.Headers["Referer"].ToString());
			}
			catch (Exception)
			{
				throw;
			}
		}
    }
}
