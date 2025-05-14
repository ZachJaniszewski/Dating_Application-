using TMM.DatingApp.BL.Models;
using TMM.DatingApp.UI.ViewModels;

namespace TMM.DatingApp.UI.Controllers
{
    public class PersonProfileController : Controller
    {
        private readonly IWebHostEnvironment _host;

        public PersonProfileController(IWebHostEnvironment host)
        {
            _host = host ?? throw new ArgumentNullException(nameof(host), "IWebHostEnvironment is required.");
        }

        // GET: PersonProfileController
        //public ActionResult Index()
        //{
        //    return View();
        //}

        // GET: PersonProfileController/Details/5
        public ActionResult Details(int id)
        {
            if (id < 1) return View();

            try
            {
                // Find the current profile
                var entity = PersonProfileManager.Load().FirstOrDefault(e => e.Id == id);

                //// Find the associated food, interest, and hobby ids
                //List<PersonFood> foodIds = PersonFoodManager.Load(id);
                //List<PersonInterest> interestIds = PersonInterestManager.Load(id);
                //List<PersonHobby> hobbyIds = PersonHobbyManager.Load(id);

                //// Create empty lists for foods, interests, and hobbies objects
                //List<Food> foods = new List<Food>();
                //List<Interest> interests = new List<Interest>();
                //List<Hobby> hobbies = new List<Hobby>();

                //// Load the associated food, interest, and hobby objects
                //foreach (var foodId in foodIds) { foods.Add(FoodManager.LoadById(foodId.FoodId)); }
                //foreach (var interestId in interestIds) { interests.Add(InterestManager.LoadById(interestId.InterestId)); }
                //foreach (var hobbyId in hobbyIds) { hobbies.Add(HobbyManager.LoadById(hobbyId.HobbyId)); }

                //// Set the foods, interests, and hobbies objects to the entity
                //entity.Foods = foods;
                //entity.Interests = interests;
                //entity.Hobbies = hobbies;

                return View(entity);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // GET: PersonProfileController/Create
        public ActionResult Create()
        {
            PersonProfileViewModel personProfileVM = new PersonProfileViewModel();
            personProfileVM.PersonProfile = new PersonProfile();
            personProfileVM.FoodList = FoodManager.Load();
            personProfileVM.InterestList = InterestManager.Load();
            personProfileVM.HobbyList = HobbyManager.Load();

            return View(personProfileVM);
        }
        public int CalculateAge(DateTime birthDate)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;

            // Adjust if birthday hasn't occurred yet this year
            if (birthDate.Date > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }

        // POST: PersonProfileController/Create
        [HttpPost]
        public IActionResult Create(PersonProfileViewModel personProfileViewModel, bool rollback = false)
        {
            try
            {
                User newUser = HttpContext.Session.GetObject<User>("new-user");

                personProfileViewModel.PersonProfile.UserId = newUser.Id;
                if (personProfileViewModel.File == null || personProfileViewModel.File.Length == 0)
                {
                    ModelState.AddModelError("File", "Please upload a valid image.");
                    return View(personProfileViewModel);
                }
                if (personProfileViewModel.File.FileName == null || personProfileViewModel.File.FileName == "")
                {
                    ModelState.AddModelError("File", "FileName was not set");
                    return View(personProfileViewModel);
                }
                using (var stream = new FileStream(personProfileViewModel.File.FileName, FileMode.Create))
                {
                    personProfileViewModel.File.CopyTo(stream);
                }

                personProfileViewModel.PersonProfile.ProfilePicture = personProfileViewModel.File.FileName;

                int id = PersonProfileManager.Load().Count + 1;

                if (newUser != null)
                {
                    SetUser(newUser);
                }

                if (personProfileViewModel.FoodIds != null)
                {
                    personProfileViewModel.FoodIds.ToList().ForEach(food => PersonFoodManager.Insert(new PersonFood { PersonId = id, FoodId = food }, false));
                }

                if (personProfileViewModel.InterestIds != null)
                {
                    personProfileViewModel.InterestIds.ToList().ForEach(interest => PersonInterestManager.Insert(new PersonInterest { PersonId = id, InterestId = interest }, false));
                }

                if (personProfileViewModel.HobbyIds != null)
                {
                    personProfileViewModel.HobbyIds.ToList().ForEach(hobby => PersonHobbyManager.Insert(new PersonHobby { PersonId = id, HobbyId = hobby }, false));
                }
                
                personProfileViewModel.PersonProfile.Age = CalculateAge((DateTime)personProfileViewModel.PersonProfile.Birthday!);

                int results = PersonProfileManager.Insert(personProfileViewModel.PersonProfile);

                if (results != 0)
                {
                    //TODO:Eventual Redirect to matches 
                    return RedirectToAction(nameof(Index), "Home");
                }
                else
                {
                    //TODO: return error to user
                    throw new Exception("Failed to create Profile");
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: PersonProfileController/Edit/5
        public ActionResult Edit(int id)
        {
            PersonProfileViewModel personProfileVM = new PersonProfileViewModel(id);
            //personProfileVM.PersonProfile = PersonProfileManager.LoadById(id);

            if (personProfileVM.PersonProfile == null)
            {
                throw new InvalidOperationException($"No Person found with ID {id}.");
                personProfileVM.InterestList = new List<Interest>();
                personProfileVM.FoodList = new List<Food>();
                personProfileVM.HobbyList = new List<Hobby>();
            };

            return View(personProfileVM);
        }


        // POST: PersonProfileController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, PersonProfileViewModel personProfileVM, bool rollback = false)
        {
            try
            {
                ProcessImage(personProfileVM);
                personProfileVM.PersonProfile.Age = CalculateAge((DateTime)personProfileVM.PersonProfile.Birthday!);
                PersonProfileManager.Update(personProfileVM.PersonProfile, rollback);

                if (personProfileVM.FoodIds != null)
                {
                    PersonFoodManager.DeletePersonFood(id, personProfileVM.FoodIds);
                    personProfileVM.FoodIds.ToList().ForEach(food => PersonFoodManager.Insert(new PersonFood { PersonId = id, FoodId = food }, false));
                }

                if (personProfileVM.InterestIds != null)
                {
                    PersonInterestManager.DeletePersonInterest(id, personProfileVM.InterestIds);
                    personProfileVM.InterestIds.ToList().ForEach(interest => PersonInterestManager.Insert(new PersonInterest { PersonId = id, InterestId = interest }, false));
                }

                if (personProfileVM.HobbyIds != null)
                {
                    PersonHobbyManager.DeletePersonHobby(id, personProfileVM.HobbyIds);
                    personProfileVM.HobbyIds.ToList().ForEach(hobby => PersonHobbyManager.Insert(new PersonHobby { PersonId = id, HobbyId = hobby }, false));
                }

                return RedirectToAction("Details", new { id = personProfileVM.PersonProfile.Id });
            }
            catch
            {
                return View(personProfileVM);
            }
        }

        private void ProcessImage(PersonProfileViewModel personProfileVM)
        {
            try
            {
                Console.WriteLine($"File: {personProfileVM.File?.FileName ?? "null"}");
                Console.WriteLine($"FirstName: {personProfileVM.PersonProfile.FirstName}");

                if (personProfileVM != null && personProfileVM.File?.FileName != null && personProfileVM.File.Length > 0)
                {
                    personProfileVM.PersonProfile.ProfilePicture = personProfileVM.File.FileName;
                    string path = Path.Combine(_host.WebRootPath, "ProfilePictures");

                    // Ensure the directory exists
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    using (var stream = new FileStream(Path.Combine(path, personProfileVM.File.FileName), FileMode.Create))
                    {
                        personProfileVM.File.CopyTo(stream);                    
                    }

                    ViewBag.Message = "File Uploaded Successfully.";
                }

                else if (string.IsNullOrEmpty(personProfileVM.PersonProfile.ProfilePicture))
                {
                    // No new file and no existing image path
                    throw new Exception("A picture must be uploaded.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error processing image: {ex.Message}");
            }
        }

        // GET: PersonProfileController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: PersonProfileController/Delete/5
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

        private void SetUser(User user)
        {
            /* TODO: If displaying a "Welcome _____" message in the navbar, 
                 * decide whether to display UserName or the Person's name.
                 * We can keep the UserName to have in session, but also have a similar method in PersonProfile.
                 * We probably should "Welcome" user with their name instead of their UserName.
                 */
            HttpContext.Session.SetObject("user", user);

            if (user != null)
            {
                HttpContext.Session.SetObject("username", "Welcome, " + user.UserName);
                //HttpContext.Session.SetObject("username", user.UserName);
            }
            else
            {
                HttpContext.Session.SetObject("username", string.Empty);
            }
        }
    }
}
