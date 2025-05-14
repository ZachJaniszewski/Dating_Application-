using Newtonsoft.Json;

namespace TMM.DatingApp.UI.Controllers
{
    public class NotificationController : Controller
    {
        private readonly IConfiguration _configuration;

        public NotificationController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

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
				Insert(notification);
				return Redirect(Request.Headers["Referer"].ToString());
			}
			catch (Exception)
			{
				throw;
			}
		}

        public IActionResult GetUserNotificationsPartial()
        {
            var user = HttpContext.Session.GetObject<User>("user");
            var notifications = NotificationManager.Load(user.Id)
                .Where(n => n.Type == "Match")
                .OrderByDescending(n => n.DateSent)
                .ToList();

            return PartialView("_NotificationListPartial", notifications);
        }

        // API SECTION
        private HttpClient InitializeClient()
        {
            HttpClient client = new HttpClient();
            // Load API URL from appsettings
            var ApiUrls = _configuration.GetSection("ApiUrls").Get<string[]>();
            var apiUrl = ApiUrls[0];
            

            client.BaseAddress = new Uri($"{apiUrl}api/");
            return client;
        }

        [HttpPost]
        public IActionResult Insert(Notification notification)
        {
            try
            {
                HttpClient client = InitializeClient();

                string serializedObject = JsonConvert.SerializeObject(notification);
                var content = new StringContent(serializedObject);
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

                // Call the api
                HttpResponseMessage response = client.PostAsync("Notification", content).Result;
                return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return Redirect(Request.Headers["Referer"].ToString());
            }
        }
    }
}
