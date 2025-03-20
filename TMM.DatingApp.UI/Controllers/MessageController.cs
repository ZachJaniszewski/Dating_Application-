using Microsoft.AspNetCore.SignalR;
using TMM.DatingApp.API.Hubs;

namespace TMM.DatingApp.UI.Controllers
{
    public class MessageController : Controller
    {
        private readonly IHubContext<TMMDatingAppHub> _hubContext;

        public MessageController(IHubContext<TMMDatingAppHub> hubContext)
        {
            _hubContext = hubContext;
        }

        // GET: MessageController
        public ActionResult Index()
        {
            List<Message> messages = MessageManager.Load(1);
            messages = messages.OrderBy(m => m.DateSent).ToList();
            return View(messages);
        }

        // GET: MessageController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: MessageController/Create
        public ActionResult Create()
        {
            List<Message> messages = MessageManager.Load(1);
            messages = messages.OrderBy(m => m.DateSent).ToList();
            return View(messages);
        }

        // POST: MessageController/Create
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Message message)
        {
            try
            {
                int results = MessageManager.Insert(message);

                if (results == 1)
                {
                    await _hubContext.Clients.All.SendAsync("NewMessageReceived");
                    return Json(new { success = true, message = "Message created successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Error occurred creating message" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: MessageController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: MessageController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MessageController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: MessageController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
