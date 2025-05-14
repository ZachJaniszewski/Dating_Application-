using System.ComponentModel;
using TMM.DatingApp.BL;
using TMM.DatingApp.BL.Models;

namespace TMM.DatingApp.UI.ViewModels
{
    public class PersonProfileViewModel
    {
        public PersonProfile PersonProfile { get; set; } = new PersonProfile();

        [DisplayName("Favorite Foods")]
        public List<Food> FoodList { get; set; } = new List<Food>();

        [DisplayName("Interests")]
        public List<Interest> InterestList { get; set; } = new List<Interest>();

        [DisplayName("Hobbies")]
        public List<Hobby> HobbyList { get; set; } = new List<Hobby>();

        public IEnumerable<int> FoodIds { get; set; }
        public IEnumerable<int> InterestIds { get; set; }
        public IEnumerable<int> HobbyIds { get; set; }

        public IFormFile File { get; set; }

        public PersonProfileViewModel()
        {
            // New model
            FoodList = FoodManager.Load();
            InterestList = InterestManager.Load();
            HobbyList = HobbyManager.Load();
        }

        public PersonProfileViewModel(int personId)
        {
            // Edit model
            PersonProfile = PersonProfileManager.Load().First(e => e.Id == personId);

            FoodIds = PersonProfile.PersonFoods.Select(f => f.FoodId);
            InterestIds = PersonProfile.PersonInterests.Select(i => i.InterestId);
            HobbyIds = PersonProfile.PersonHobbies.Select(h => h.HobbyId);
        }
    }
}