using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.IO;

namespace TMM.DatingApp.UI.Controllers
{
    public class MessageController : Controller
    {
        private readonly IConfiguration _configuration;

        public MessageController(IConfiguration configuration)
        {
            _configuration = configuration;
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
        public ActionResult Create(int id)
        {
            int matchId = id;
            // Set the match id to sesson storage
            HttpContext.Session.SetInt32("matchId", matchId);
            List<Message> messages = MessageManager.Load(matchId);
            messages = messages.OrderBy(m => m.DateSent).ToList();

            // Load API URL from appsettings
            var ApiUrls = _configuration.GetSection("ApiUrls").Get<string[]>();
            var activeUrl = ApiUrls[0];
            ViewBag.ApiUrl = activeUrl;

            // Find any messages in the current match and the current user
            var user = HttpContext.Session.GetObject<User>("user");
            if (user != null)
            {
                // Update any messages that are unread
                var userMessages = messages.Where(m => m.SenderId != user.Id && !m.IsRead).ToList();
                foreach (var message in userMessages) {
                    message.IsRead = true;
                    MessageManager.Update(message);
                }
            }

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

        #region "Web-API"
        private static HttpClient InitializeClient()
        {
            HttpClient client = new HttpClient();
            //client.BaseAddress = new Uri("https://localhost:7136/api/");
            client.BaseAddress = new Uri("https://l37zmt41-7136.use.devtunnels.ms/api/");
            return client;
        }

        public IActionResult Get()
        {
            ViewBag.Title = "List of All Messages";
            HttpClient client = InitializeClient();

            // Call the API
            HttpResponseMessage response = client.GetAsync("Message").Result;

            // Parse the result
            string result = response.Content.ReadAsStringAsync().Result;
            dynamic items = (JArray)JsonConvert.DeserializeObject(result);
            List<Message> Messages = items.ToObject<List<Message>>();

            return View(nameof(Index), Messages);
        }

        public IActionResult GetOne(int id)
        {
            ViewBag.Title = "Message Details";
            HttpClient client = InitializeClient();

            // Call the API
            HttpResponseMessage response = client.GetAsync("Message/" + id).Result;

            // Parse the result
            string result = response.Content.ReadAsStringAsync().Result;
            dynamic item = JsonConvert.DeserializeObject(result);
            BL.Models.Message Message = item.ToObject<Message>();

            return View(nameof(Details), Message);

        }

        public IActionResult Insert()
        {
            ViewBag.Title = "Create";
            Message message = new Message();
            return View(nameof(Create), message);
        }

        [HttpPost]
        public IActionResult Insert(Message message)
        {
            try
            {
                HttpClient client = InitializeClient();

                string serializedObject = JsonConvert.SerializeObject(message);
                var content = new StringContent(serializedObject);
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

                // Call the api
                HttpResponseMessage response = client.PostAsync("Message", content).Result;
                return RedirectToAction(nameof(Get));

            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(nameof(Create), message);
            }
        }

        public IActionResult Update(int id)
        {
            ViewBag.Title = "Update";
            HttpClient client = InitializeClient();

            // Call the API
            HttpResponseMessage response = client.GetAsync("Message/" + id).Result;

            // Parse the result
            string result = response.Content.ReadAsStringAsync().Result;
            dynamic item = JsonConvert.DeserializeObject(result);
            BL.Models.Message message = item.ToObject<BL.Models.Message>();

            return View(nameof(Edit), message);
        }

        [HttpPost]
        public IActionResult Update(int id, Message message)
        {
            try
            {
                HttpClient client = InitializeClient();
                string serializedObject = JsonConvert.SerializeObject(message);

                var content = new StringContent(serializedObject);
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
                HttpResponseMessage response = client.PutAsync("Message/" + id, content).Result;
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(response.StatusCode.ToString());
                }
                return RedirectToAction(nameof(Get));

            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(nameof(Edit), message);
            }
        }

        public IActionResult Remove(int id)
        {
            HttpClient client = InitializeClient();

            // Call the API
            HttpResponseMessage response = client.GetAsync("Message/" + id).Result;

            // Parse the result
            string result = response.Content.ReadAsStringAsync().Result;
            dynamic item = JsonConvert.DeserializeObject(result);
            Message message = item.ToObject<Message>();

            return View(nameof(Delete), message);
        }

        [HttpPost]
        public IActionResult Remove(int id, Message message)
        {
            try
            {
                HttpClient client = InitializeClient();
                HttpResponseMessage response = client.DeleteAsync("Message/" + id).Result;
                return RedirectToAction(nameof(Get));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(nameof(Delete), message);
            }
        }
        #endregion
    }
}
