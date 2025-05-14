using System.ComponentModel;

namespace TMM.DatingApp.BL.Models
{
    public class PersonProfile
    {
        public int Id { get; set; }
        public int UserId {  get; set; }

        [DisplayName("First Name")]
        public string FirstName { get; set; } = null!;

        [DisplayName("Last Name")]
        public string LastName { get; set; } = null!;

        [DisplayName("Profile Picture")]
        public string ProfilePicture { get; set; } 
        public string Email { get; set; } = null!;
        public string Bio { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public int Age { get; set; }
        public double? HomeLatitude { get; set; }
        public double? HomeLongitude { get; set; }
        public string HomeLocationName { get; set; }

        [DisplayName("Job Title")]
        public string JobTitle { get; set; } = null!;


        [DisplayName("Full Name")]
        public string FullName { get { return FirstName + " " + LastName; } }

        public DateTime? Birthday { get; set; }
        public List<PersonFood> PersonFoods { get; set; } = new List<PersonFood>();
        public List<PersonInterest> PersonInterests { get; set; } = new List<PersonInterest>();
        public List<PersonHobby> PersonHobbies { get; set; } = new List<PersonHobby>();
        public List<Rejection> RejectionList { get; set; } = new List<Rejection>();

        [DisplayName("Favorite Foods")]
        public List<Food> Foods { get; set; }

        [DisplayName("Favorite Interests")]
        public List<Interest> Interests { get; set; }

        [DisplayName("Favorite Hobbies")]
        public List<Hobby> Hobbies { get; set; }

        public User User { get; set; } = null!;
    }
}
